using System;
using UnityEngine;

namespace FabricatedDawn
{
    public enum EncounterAction { None, Noise, Hide, LeaveCover, Wait, WardOff, Anchor, Talisman }
    public enum EncounterPhase { Patrol, Investigate, Pursue, Search, Staggered, Caught, Warning }

    [Serializable]
    public sealed class AdventureEncounterDefinition
    {
        public string[] route = Array.Empty<string>();
        public string knifeItem;
        public string protectionItem;
        public string childRoom;
        public string childHelpClue;
        public int helpfulTrust = 2;
        public float warningSeconds;
        public float respiteSeconds = 28;
        public float hostileRespiteSeconds = 20;
        public int hostileKnifeUses = 1;
        public AudioClip warningLullaby;
        public AudioClip warningFootsteps;
        public float warningFootstepDelay = 1.4f;
        public Sprite artwork;
        public AudioClip investigateCue;
        public AudioClip pursuitCue;
        public AudioClip searchCue;
        public AudioClip caughtCue;
        public AudioClip knifeCue;

        public AudioClip CueFor(EncounterPhase phase) => phase switch
        {
            EncounterPhase.Investigate => investigateCue,
            EncounterPhase.Pursue => pursuitCue,
            EncounterPhase.Search => searchCue,
            EncounterPhase.Caught => caughtCue,
            EncounterPhase.Staggered => knifeCue,
            _ => null
        };
    }

    [Serializable]
    public sealed class EncounterCheckpoint
    {
        public string room;
        public int mother;
        public int direction;
        public int target;
        public EncounterPhase phase;
        public bool hidden;
        public float remaining;
        public int knifeUses;
    }

    public sealed class AdventureEncounter
    {
        private readonly AdventureEncounterDefinition definition;
        private readonly StorySession story;
        private int mother, player, direction, target, knifeUses;
        public EncounterPhase Phase { get; private set; }
        public bool Active => player >= 0;
        public bool Hidden { get; private set; }
        public bool MotherHere => Active && mother == player;
        public string MotherRoom => Active ? definition.route[mother] : null;
        public float Remaining { get; private set; }
        public string Signal { get; private set; }
        public bool Timed => definition?.warningSeconds > 0;
        private bool Hostile => story?.State.childHarmed == true;
        public bool CanUseKnife => !Hostile || knifeUses < definition.hostileKnifeUses;
        public bool HasProtection => !string.IsNullOrEmpty(definition?.protectionItem) && story != null &&
            story.State.protectionCharges > 0 && story.State.inventory.Exists(item => item.id == definition.protectionItem);

        public AdventureEncounter(AdventureEncounterDefinition definition, string room, StorySession story = null)
        {
            this.definition = definition;
            this.story = story;
            player = Index(room);
            ResetPatrol();
            var saved = story?.State.encounterCheckpoint;
            if (!Active || string.IsNullOrEmpty(saved?.room)) return;
            if (saved.room != room || saved.mother < 0 || saved.mother >= definition.route.Length ||
                saved.target < -1 || saved.target >= definition.route.Length || Math.Abs(saved.direction) != 1 ||
                !Enum.IsDefined(typeof(EncounterPhase), saved.phase) || float.IsNaN(saved.remaining) || float.IsInfinity(saved.remaining) ||
                saved.remaining < 0 || saved.remaining > 40 || saved.knifeUses < 0)
                throw new ArgumentException("Checkpoint truy đuổi không khớp với khu vực.");
            mother = saved.mother;
            direction = saved.direction;
            target = saved.target;
            Phase = saved.phase;
            Hidden = saved.hidden;
            knifeUses = saved.knifeUses;
            Remaining = saved.remaining;
        }

        public EncounterCheckpoint Capture() => !Active || !Timed ? null : new EncounterCheckpoint
        {
            room = definition.route[player], mother = mother, direction = direction, target = target,
            phase = Phase, hidden = Hidden, remaining = Remaining, knifeUses = knifeUses
        };

        public bool ShowAction(EncounterAction action)
        {
            if (!Active) return true;
            return action switch
            {
                EncounterAction.Hide => !Hidden && Phase != EncounterPhase.Pursue,
                EncounterAction.LeaveCover => Hidden,
                EncounterAction.Wait => Phase != EncounterPhase.Warning,
                EncounterAction.WardOff => (Phase == EncounterPhase.Warning || Phase == EncounterPhase.Pursue) && CanUseKnife,
                EncounterAction.Talisman => HasProtection && (Phase == EncounterPhase.Warning || Phase == EncounterPhase.Pursue),
                _ => true
            };
        }

        public string Blocked(AdventureHotspot hotspot)
        {
            if (!Active) return null;
            var action = hotspot.encounterAction;
            if (Phase == EncounterPhase.Caught) return "Nam đã bị phát hiện. Tải lại checkpoint.";
            if (Phase == EncounterPhase.Warning &&
                (action == EncounterAction.Wait || hotspot.kind != InteractionKind.Travel &&
                 action is not (EncounterAction.Hide or EncounterAction.WardOff or EncounterAction.Talisman)))
                return "Tiếng dép đã sát ngưỡng. Nấp, lùi qua cửa hoặc giơ dao.";
            if (Phase == EncounterPhase.Pursue && hotspot.kind != InteractionKind.Travel &&
                action is not (EncounterAction.WardOff or EncounterAction.Talisman or EncounterAction.Wait))
                return "Bà đã thấy Nam. Lùi qua cửa hoặc giơ dao.";
            if (Hidden && (action is EncounterAction.Hide or EncounterAction.Anchor or EncounterAction.Noise ||
                hotspot.kind == InteractionKind.Travel))
                return "Ra khỏi chỗ nấp để thực hiện thao tác này.";
            if (!ShowAction(action)) return "Chưa thể dùng cách này ở vị trí hiện tại.";
            return null;
        }

        public string Advance(string room, EncounterAction action)
        {
            Signal = null;
            int previous = player;
            player = Index(room);
            if (!Active) return null;
            if (previous < 0) { ResetPatrol(); return null; }
            if (previous != player) Hidden = false;
            else if (action == EncounterAction.None) return null;

            if (action == EncounterAction.WardOff)
            {
                knifeUses++;
                return Rest("Dao", "Lệ quỷ khựng lại. Nam có khoảng lặng để hoàn thành điểm neo hoặc đổi phòng.");
            }
            if (action == EncounterAction.Talisman && SpendProtection())
                return Rest("Protection", "Vật hộ thân đã tắt sau một lần dùng. Nam kịp lùi vào chỗ tối.");
            if (action == EncounterAction.Hide) Hidden = true;
            if (action == EncounterAction.LeaveCover) Hidden = false;
            if (Phase == EncounterPhase.Warning && Hidden)
                return Rest("Cover", "Bà kéo dép qua cửa mà không thấy Nam. Có một khoảng lặng.");
            if (Phase == EncounterPhase.Staggered && Timed) return null;
            if (Phase == EncounterPhase.Staggered)
            {
                Phase = EncounterPhase.Search;
                return "Bà bắt đầu dò lại lối vừa mất dấu.";
            }

            if (Phase == EncounterPhase.Warning || Phase == EncounterPhase.Pursue)
            {
                if (previous != player)
                {
                    target = previous;
                    Phase = EncounterPhase.Investigate;
                    Remaining = 0;
                    Signal = "Retreat";
                    return "Nam đã cắt tầm nhìn. Tiếng dép dừng ở cửa phòng vừa rời.";
                }
                if (SpendProtection())
                    return Rest("Protection", "Vật hộ thân nóng lên rồi tắt. Nó đã cứu Nam một lần.");
                Phase = EncounterPhase.Caught;
                Signal = "Caught";
                return "Bóng đã áp sát. Nam mất đường lùi.";
            }

            if (action == EncounterAction.Noise && (Phase != EncounterPhase.Investigate || target != player))
            {
                target = player;
                Phase = EncounterPhase.Investigate;
                Signal = "Noise";
                return "Tiếng động vang lên. Bóng quay về phía nguồn tiếng.";
            }
            if (Phase == EncounterPhase.Search) Phase = EncounterPhase.Patrol;
            if (Phase == EncounterPhase.Investigate) mother += Math.Sign(target - mother);
            else
            {
                if (mother + direction < 0 || mother + direction >= definition.route.Length) direction *= -1;
                mother += direction;
            }
            if (MotherHere && !Hidden)
            {
                if (Timed && room == definition.childRoom && !Hostile && story.State.clues.Contains(definition.childHelpClue) &&
                    story.State.childTrust >= definition.helpfulTrust && story.CompleteEvent("encounter:child-decoy"))
                {
                    mother = player == 0 ? 1 : player - 1;
                    return Rest("ChildHelp", "Dấu chân nhỏ chạy sang phòng trước. Đôi dép đổi hướng theo.");
                }
                Phase = Timed ? EncounterPhase.Warning : EncounterPhase.Pursue;
                Remaining = Timed ? definition.warningSeconds : 0;
                Signal = Timed ? "Warning" : "Pursue";
                return Timed ? "Ánh đèn xuống dần. Có tiếng ru và dép kéo gần cửa." : "Bà đã thấy Nam. Giơ dao hoặc lùi ngay.";
            }
            if (MotherHere || (Phase == EncounterPhase.Investigate && mother == target))
            {
                Phase = EncounterPhase.Search;
                Signal = "Search";
                return Hidden ? "Bóng rà qua. Nam vẫn khuất trong chỗ nấp." : "Bà chưa tìm thấy người ở nguồn tiếng động.";
            }
            return null;
        }

        public bool Tick(float elapsed)
        {
            Signal = null;
            if (!Active || Remaining <= 0 || elapsed <= 0) return false;
            Remaining = Math.Max(0, Remaining - elapsed);
            if (Remaining > 0) return false;
            if (Phase == EncounterPhase.Warning)
            {
                Phase = EncounterPhase.Pursue;
                Signal = "Pursue";
            }
            else
            {
                Phase = EncounterPhase.Search;
                Signal = "SearchAgain";
            }
            return true;
        }

        private string Rest(string signal, string message)
        {
            Phase = EncounterPhase.Staggered;
            Remaining = Timed ? Hostile ? definition.hostileRespiteSeconds : definition.respiteSeconds : 0;
            Signal = signal;
            return message;
        }

        private bool SpendProtection() => HasProtection && story.TryUseItem(definition.protectionItem, true, true) && story.TryProtection();

        private void ResetPatrol()
        {
            mother = (definition?.route?.Length ?? 0) - 1;
            direction = -1;
            target = -1;
            Phase = EncounterPhase.Patrol;
            Hidden = false;
            Remaining = 0;
        }

        private int Index(string room) => definition?.route?.Length > 1 ? Array.IndexOf(definition.route, room) : -1;
    }
}
