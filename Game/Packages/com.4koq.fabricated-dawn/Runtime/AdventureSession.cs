using System;
using System.Linq;
using UnityEngine;

namespace FabricatedDawn
{
    public sealed class InteractionResult
    {
        public bool succeeded;
        public bool checkpoint;
        public string message;
        public string clueId;
        public Sprite examinedArtwork;
        public AdventureEvidencePuzzle evidencePuzzle;
        public AdventureExamination examination;
        public MinigameBase minigame;
        public AudioClip cue;
        public AudioClip encounterCue;
        public bool confirmSacrifice;
    }

    // UI, automated checks and future scene controllers share this interaction path.
    public sealed partial class AdventureSession
    {
        public AdventureDefinition Content { get; }
        public StorySession Story { get; }
        public AdventureEncounter Encounter { get; private set; }
        public AdventureHorror Horror { get; }
        public string SelectedItemId { get; private set; }
        public DialogueDefinition ActiveDialogue { get; private set; }
        public int DialogueLine { get; private set; }
        public AdventureRoom CurrentRoom => Content.Room(Story.State.roomId);
        public bool IsRoomLightOff => !string.IsNullOrEmpty(CurrentRoom.lightsOffEvent) &&
            Story.State.completedEvents.Contains(CurrentRoom.lightsOffEvent);

        public Sprite BackgroundForView(bool reverse = false)
        {
            var room = CurrentRoom;
            if (reverse && room.reverseBackground != null) return room.reverseBackground;
            if (Story.State.world != WorldPhase.Present)
                return room.changedPastBackground != null && !string.IsNullOrEmpty(room.pastBackgroundAfterPuzzle) &&
                    Story.State.solvedPuzzles.Contains(room.pastBackgroundAfterPuzzle) ? room.changedPastBackground : room.pastBackground;
            var background = room.presentBackground;
            if (room.changedBackground != null && !string.IsNullOrEmpty(room.backgroundAfterPuzzle) &&
                Story.State.solvedPuzzles.Contains(room.backgroundAfterPuzzle)) background = room.changedBackground;
            foreach (var state in room.backgroundStates ?? Array.Empty<AdventureBackgroundState>())
                if (state != null && state.background != null && !string.IsNullOrEmpty(state.afterPuzzle) &&
                    Story.State.solvedPuzzles.Contains(state.afterPuzzle)) background = state.background;
            return background;
        }

        private bool FinaleComplete => Content.finale != null && CurrentRoom.chapter == Content.finale.completionChapter &&
            Story.State.solvedPuzzles.Contains(Content.finale.completionPuzzleId);
        public bool Completed => Story.State.ending == StoryEnding.Good || FinaleComplete ||
            (!string.IsNullOrEmpty(Content.completionPuzzleId) && Story.State.solvedPuzzles.Contains(Content.completionPuzzleId) &&
             (Content.completionChapter == 0 || CurrentRoom.chapter == Content.completionChapter));
        public string Objective
        {
            get
            {
                if (FinaleComplete || (Content.finale != null && Story.State.ending == StoryEnding.Good)) return Content.finale.completedObjective;
                if (Completed) return Content.completedObjective;
                string text = Content.initialObjective;
                foreach (var update in Content.objectiveUpdates)
                {
                    if (update == null) continue;
                    bool needsPuzzle = !string.IsNullOrEmpty(update.afterPuzzle);
                    bool needsEvent = !string.IsNullOrEmpty(update.afterEvent);
                    bool needsClue = !string.IsNullOrEmpty(update.afterClue);
                    bool needsRoom = !string.IsNullOrEmpty(update.roomId);
                    if ((needsPuzzle || needsEvent || needsClue || needsRoom) &&
                        (!needsPuzzle || Story.State.solvedPuzzles.Contains(update.afterPuzzle)) &&
                        (!needsEvent || Story.State.completedEvents.Contains(update.afterEvent)) &&
                        (!needsClue || Story.State.clues.Contains(update.afterClue)) &&
                        (!needsRoom || CurrentRoom.id == update.roomId)) text = update.text;
                }
                return text;
            }
        }

        public AdventureSession(AdventureDefinition content)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            if (content.Room(content.startRoomId) == null) throw new ArgumentException("Unknown starting room.");
            var initial = new StoryState { roomId = content.startRoomId, chapter = Mathf.Max(1,content.Room(content.startRoomId).chapter), world = content.Room(content.startRoomId).pastOnly ? WorldPhase.PastEnclosed : WorldPhase.Present };
            initial.unlockedRooms.Clear(); initial.unlockedRooms.Add(content.startRoomId);
            foreach (var id in content.initiallyUnlockedRooms ?? Array.Empty<string>())
            {
                if (content.Room(id) == null) throw new ArgumentException("Unknown unlocked room: " + id);
                if (!initial.unlockedRooms.Contains(id)) initial.unlockedRooms.Add(id);
            }
            Story = new StorySession(initial);
            Horror = new AdventureHorror(content.horror, Story, () => CurrentRoom);
            Encounter = new AdventureEncounter(content.encounter, initial.roomId, Story);
            foreach (var item in content.initialItems ?? Array.Empty<ItemDefinition>())
                if (item != null) Story.Collect(item);
        }

        public bool SelectItem(string id)
        {
            if (Story.State.ending != StoryEnding.None || ActiveDialogue != null || !Story.State.inventory.Exists(x => x.id == id)) return false;
            SelectedItemId = SelectedItemId == id ? null : id;
            return true;
        }

        public bool IsVisible(AdventureHotspot h)
        {
            if (h == null) return false;
            if (!Encounter.ShowAction(h.encounterAction)) return false;
            var state = Story.State;
            if (h.visibleWhenReady && CheckRequirements(h) != null) return false;
            return (string.IsNullOrEmpty(h.visibleAfterPuzzle) || state.solvedPuzzles.Contains(h.visibleAfterPuzzle)) &&
                (string.IsNullOrEmpty(h.visibleAfterEvent) || state.completedEvents.Contains(h.visibleAfterEvent)) &&
                (string.IsNullOrEmpty(h.visibleAfterClue) || state.clues.Contains(h.visibleAfterClue)) &&
                Array.TrueForAll(h.visibleAfterPuzzles ?? Array.Empty<string>(), state.solvedPuzzles.Contains) &&
                (string.IsNullOrEmpty(h.hiddenAfterPuzzle) || !state.solvedPuzzles.Contains(h.hiddenAfterPuzzle)) &&
                (string.IsNullOrEmpty(h.hiddenAfterEvent) || !state.completedEvents.Contains(h.hiddenAfterEvent)) &&
                !(h.kind == InteractionKind.Pickup && h.item != null && state.completedEvents.Contains("pickup:" + h.item.id));
        }

        public InteractionResult Interact(string id) => Interact(id, null, null, false);
        public InteractionResult ConfirmSacrifice(string id) => Interact(id, null, null, true);

        public InteractionResult SubmitEvidence(string id, string[] answer, string[] sources = null) =>
            Interact(id, answer ?? Array.Empty<string>(), sources ?? Array.Empty<string>(), false);

        public InteractionResult RecordObservation(string id, string clueId)
        {
            var blocked = GetAvailableHotspot(id, out var hotspot);
            if (blocked != null) return Fail(blocked);
            var observation = hotspot.examination?.surfaces.SelectMany(surface => surface.observations)
                .FirstOrDefault(entry => entry.clueId == clueId);
            if (hotspot.kind != InteractionKind.Examine || observation == null || Content.Clue(clueId) == null)
                return Fail("Chi tiết này không thuộc vật đang kiểm tra.");
            bool first = !Story.State.clues.Contains(clueId);
            Story.RecordClue(clueId);
            if (first) Horror.Signal(HorrorTrigger.Observation, clueId);
            return new InteractionResult
            {
                succeeded = true,
                checkpoint = first && hotspot.checkpointAfter && !Encounter.Active,
                cue = first ? observation.cue : null,
                message = "Đã ghi nguyên văn chi tiết vào sổ."
            };
        }

        private InteractionResult Interact(string id, string[] answer, string[] sources, bool confirmSacrifice)
        {
            var blocked = GetAvailableHotspot(id, out var h);
            if (blocked != null) return Fail(blocked);
            if (answer != null && h.kind != InteractionKind.EvidencePuzzle)
                return Fail("Vị trí này không nhận câu trả lời.");
            if (confirmSacrifice && h.kind != InteractionKind.BadEnding)
                return Fail("Đây không phải lựa chọn ở ngưỡng cửa.");
            if(h.breaksSanctuary&&!Story.BreakSanctuary())return Fail("Bảo hộ chưa thể bị phá ở đây.");
            string previousRoom = CurrentRoom.id;
            string detourFeedback = null;
            switch (h.kind)
            {
                case InteractionKind.WoodBox:
                    return OpenMinigame(h, Content.woodBox);
                case InteractionKind.Minigame:
                    return OpenMinigame(h, h.minigame);
                case InteractionKind.Examine:
                    if ((h.examination?.surfaces?.Length ?? 0) == 0) return Fail("Không còn đọc được chi tiết trên vật này.");
                    return new InteractionResult { succeeded = true, message = h.label, examination = h.examination, cue = h.cue };
                case InteractionKind.EvidencePuzzle:
                    var puzzle = h.evidencePuzzle;
                    if (puzzle?.answer == null || puzzle.answer.Length == 0)
                        return Fail("Thiếu dữ liệu đối chiếu.");
                    if (answer == null)
                        return new InteractionResult { succeeded = true, message = h.label, evidencePuzzle = puzzle };
                    var incorrect = CheckEvidence(puzzle, answer, sources);
                    if (incorrect != null)
                    {
                        Horror.Signal(HorrorTrigger.DeductionWrong, id);
                        return Fail(incorrect);
                    }
                    if (!string.IsNullOrEmpty(h.clueId))
                    {
                        if (Content.Clue(h.clueId) == null) return Fail("Thiếu dữ liệu manh mối.");
                        Story.RecordClue(h.clueId);
                    }
                    Horror.Signal(HorrorTrigger.DeductionRight, id);
                    break;
                case InteractionKind.Pickup:
                    if (!Story.Collect(h.item)) return Fail("Vật phẩm không còn ở đây.");
                    break;
                case InteractionKind.UseItem:
                    if (h.item == null || SelectedItemId != h.item.id ||
                        !(h.encounterAction == EncounterAction.WardOff
                            ? h.item.id == Content.encounter?.knifeItem && Story.TryKnife(Spirit.Wife)
                            : Story.TryUseItem(h.item.id, true, h.consumeItem)))
                        return Fail(string.IsNullOrEmpty(SelectedItemId) ? "Chọn vật phẩm trong túi rồi nhấn vào đồ vật."
                            : "Vật phẩm này không phù hợp. Bạn vẫn giữ nguyên vật phẩm.");
                    SelectedItemId = null;
                    break;
                case InteractionKind.ReadClue:
                    if (Content.Clue(h.clueId) == null) return Fail("Thiếu dữ liệu manh mối.");
                    Story.RecordClue(h.clueId);
                    break;
                case InteractionKind.Talk:
                    var dialogue = Content.Dialogue(h.dialogueId);
                    if (dialogue == null || dialogue.lines == null || dialogue.lines.Length == 0) return Fail("Thiếu hội thoại.");
                    ActiveDialogue = dialogue; DialogueLine = 0;
                    break;
                case InteractionKind.Travel:
                    var detour = Horror.DetourFor(id);
                    string destinationId = detour?.redirectedTo ?? h.destinationRoom;
                    var destination = Content.Room(destinationId);
                    if (destination == null) return Fail("Lối đi chưa mở.");
                    if (h.protectionItem != null && destination.ending == StoryEnding.Bad &&
                        Story.State.inventory.Exists(i => i.id == h.protectionItem.id) && Story.TryProtection())
                    {
                        Story.RecordChoice("rescue:" + h.id); SelectedItemId = null;
                        return new InteractionResult { succeeded = true, checkpoint = true,
                            message = "Vật hộ thân bỗng nóng rực. Nam lùi lại kịp. Ánh sáng trên vật đã tắt — phải chọn lại đường." };
                    }
                    if (h.opensPastDoor)
                    {
                        if (!destination.pastOnly || !Story.OpenPastDoor(h.destinationRoom)) return Fail("Cửa còn bị giữ. Phải tìm đúng lối và mở khóa trước.");
                    }
                    else if ((destination.pastOnly && Story.State.world != WorldPhase.PastEnclosed) ||
                        (destination.presentOnly && Story.State.world != WorldPhase.Present) ||
                        !Story.TryTravel(destinationId, h.leadsOutside, (h.opensDestination || h.unlocksRoom==destinationId)))
                        return Fail(string.IsNullOrEmpty(h.lockedResponse) ? "Không thể ra ngoài theo lối này." : h.lockedResponse);
                    SelectedItemId = null;
                    if (CurrentRoom.chapter > 0) Story.State.chapter = CurrentRoom.chapter;
                    Story.State.ending = CurrentRoom.ending;
                    if (detour != null)
                    {
                        Horror.Flag(detour.spentFlag);
                        detourFeedback = detour.response;
                    }
                    break;
                case InteractionKind.GoodEnding:
                    // This route is gated by authored evidence and anchor requirements above.
                    if (!Story.FinishGoodEnding(Content.Room(h.destinationRoom)))
                        return Fail("Chưa thể khép lại ký ức.");
                    SelectedItemId = null;
                    break;
                case InteractionKind.BadEnding:
                    if (!confirmSacrifice) return new InteractionResult { succeeded = true, confirmSacrifice = true };
                    if (!Story.FinishBadEnding(Content.Room(h.destinationRoom))) return Fail("Lối đánh đổi vẫn đóng.");
                    Story.RecordChoice("ending:" + id);
                    SelectedItemId = null;
                    break;
            }
            if(h.childDisposition!=ChildDisposition.None&&!Story.State.completedEvents.Contains("interaction:"+h.id)){
                Story.RecordChoice(h.id);
                if(h.childDisposition==ChildDisposition.Return)Story.State.childTrust++;
                else if(h.childDisposition==ChildDisposition.Harm){Story.State.childHarmed=true;Story.State.childTrust--;}
            }
            if (!string.IsNullOrEmpty(h.solvesPuzzle)) Story.SolvePuzzle(h.solvesPuzzle);
            if (!string.IsNullOrEmpty(h.unlocksRoom) && !Story.State.unlockedRooms.Contains(h.unlocksRoom))
                Story.State.unlockedRooms.Add(h.unlocksRoom);
            string message = detourFeedback ?? h.response;
            if (!string.IsNullOrEmpty(h.toggleEvent))
            {
                if (Story.State.completedEvents.Contains(h.toggleEvent))
                {
                    Story.State.completedEvents.Remove(h.toggleEvent);
                    message = h.alternateResponse;
                }
                else Story.CompleteEvent(h.toggleEvent);
            }
            if (Content.finale != null)
            {
                if (id == "M4_TO_M5")
                    foreach (var item in Content.chapterFiveItems)
                        if(item.id!="M5_WARD_CHARM"||!Story.State.inventory.Exists(i=>i.id=="RUSH_WARD"))Story.Collect(item);
                if (id is "M5_CHOICE_RETURN" or "M5_CHOICE_LEAVE" or "M5_CHOICE_HARM")
                {
                    Story.RecordChoice(id);
                    if (id == "M5_CHOICE_HARM") Story.State.childHarmed = true;
                }
                if (id == "M6_SHRINE_BREACH")
                {
                    Story.State.sanctuary = SanctuaryPhase.Broken;
                    Story.CompleteEvent("M6_SANCTUARY_BROKEN");
                }
            }
            Story.CompleteEvent("interaction:" + h.id);
            Horror.Initialize();
            Horror.Enter(previousRoom);
            Horror.Signal(HorrorTrigger.Interaction, id);
            if (!string.IsNullOrEmpty(h.solvesPuzzle)) Horror.Signal(HorrorTrigger.Puzzle, h.solvesPuzzle);
            var previousPhase = Encounter.Phase;
            string encounterFeedback = Encounter.Advance(CurrentRoom.id, h.encounterAction);
            PublishEncounter();
            if (!string.IsNullOrEmpty(encounterFeedback)) message = (message + " " + encounterFeedback).Trim();
            return new InteractionResult { succeeded = true, checkpoint = h.checkpointAfter,
                cue = h.cue, encounterCue = Content.horror != null || Encounter.Phase == previousPhase ? null : Content.encounter?.CueFor(Encounter.Phase),
                message = message, examinedArtwork = h.kind == InteractionKind.ReadClue ? h.artwork : null, clueId = h.kind == InteractionKind.ReadClue ? h.clueId : null };
        }

        private string CheckEvidence(AdventureEvidencePuzzle puzzle, string[] answer, string[] sources)
        {
            if (!puzzle.answer.SequenceEqual(answer, StringComparer.Ordinal))
            {
                if (puzzle.answer.Length == 1 && answer.Length == 1)
                {
                    var option = Array.Find(puzzle.options, item => item.id == answer[0]);
                    if (!string.IsNullOrEmpty(option?.incorrectResponse)) return option.incorrectResponse;
                }
                return puzzle.incorrectResponse;
            }
            var links = puzzle.links ?? Array.Empty<AdventureEvidenceLink>();
            if (sources.Length != links.Length || sources.Distinct(StringComparer.Ordinal).Count() != sources.Length)
                return "Mỗi câu hỏi cần một chi tiết riêng đã ghi trong sổ.";
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i];
                if (!Story.State.clues.Contains(sources[i]) || link.answerClue != sources[i])
                    return link.incorrectResponse;
            }
            return null;
        }

        private InteractionResult OpenMinigame(AdventureHotspot hotspot, MinigameDefinition definition)
        {
            if (hotspot.item != null &&
                ((!string.IsNullOrEmpty(SelectedItemId) && SelectedItemId != hotspot.item.id) ||
                 !Story.TryUseItem(hotspot.item.id, true, false)))
                return Fail(Locked(hotspot, "Cần dụng cụ phù hợp để mở khóa."));
            var minigame = definition?.Create(this);
            return minigame != null && minigame.Open(hotspot)
                ? new InteractionResult { succeeded = true, message = hotspot.label, minigame = minigame }
                : Fail("Không xem được cơ cấu ở đây.");
        }

        internal void CompleteMinigame(MinigameDefinition definition)
        {
            if (!Story.SolvePuzzle(definition.puzzleId)) return;
            var hotspot = Array.Find(CurrentRoom.hotspots, entry => entry.id == definition.hotspotId);
            if (hotspot?.kind == InteractionKind.Minigame)
            {
                SelectedItemId = null;
                Story.CompleteEvent("interaction:" + hotspot.id);
                Horror.Signal(HorrorTrigger.Interaction, hotspot.id);
            }
            Horror.Signal(HorrorTrigger.Puzzle, definition.puzzleId);
        }

        private string GetAvailableHotspot(string id, out AdventureHotspot hotspot)
        {
            hotspot = null;
            if (Story.State.ending != StoryEnding.None) return "Bản demo đã kết thúc.";
            if (ActiveDialogue != null) return "Hãy kết thúc hội thoại trước.";
            hotspot = Array.Find(CurrentRoom.hotspots, x => x != null && x.id == id);
            if (hotspot == null || !IsVisible(hotspot)) return "Không thể tương tác ở đây.";
            var encounterBlock = Encounter.Blocked(hotspot);
            if (encounterBlock != null) return encounterBlock;
            return CheckRequirements(hotspot);
        }

        private string CheckRequirements(AdventureHotspot hotspot)
        {
            if (hotspot.requiresUnharmedChild && Story.State.childHarmed)
                return Locked(hotspot, "Ký ức của bé đã bị làm tổn hại.");
            if (!string.IsNullOrEmpty(hotspot.requiredPuzzle) && !Story.State.solvedPuzzles.Contains(hotspot.requiredPuzzle))
                return Locked(hotspot, "Chưa đủ điều kiện.");
            foreach (var required in hotspot.requiredEvents ?? Array.Empty<string>())
                if (!Story.State.completedEvents.Contains(required)) return Locked(hotspot, "Hãy nói chuyện với các bạn trước.");
            foreach (var required in hotspot.requiredPuzzles ?? Array.Empty<string>())
                if (!Story.State.solvedPuzzles.Contains(required)) return Locked(hotspot, "Hãy hoàn thành việc đang làm trước.");
            if (!string.IsNullOrEmpty(hotspot.requiredEvent) && !Story.State.completedEvents.Contains(hotspot.requiredEvent))
                return Locked(hotspot, "Hãy nghe hết cuộc trò chuyện trước.");
            foreach (var clue in hotspot.requiredClues ?? Array.Empty<string>())
                if (!Story.State.clues.Contains(clue)) return Locked(hotspot, "Cần đối chiếu thêm lời kể và giấy tờ.");
            return null;
        }

        private static string Locked(AdventureHotspot hotspot, string fallback) =>
            string.IsNullOrEmpty(hotspot.lockedResponse) ? fallback : hotspot.lockedResponse;

        public bool AdvanceDialogue()
        {
            if (ActiveDialogue == null) return false;
            DialogueLine++;
            if (DialogueLine >= ActiveDialogue.lines.Length)
            {
                Story.CompleteEvent("dialogue:" + ActiveDialogue.id);
                if (!string.IsNullOrEmpty(ActiveDialogue.clueOnComplete)) Story.RecordClue(ActiveDialogue.clueOnComplete);
                if (!string.IsNullOrEmpty(ActiveDialogue.puzzleOnComplete)) Story.SolvePuzzle(ActiveDialogue.puzzleOnComplete);
                Horror.Signal(HorrorTrigger.Dialogue, ActiveDialogue.id);
                ActiveDialogue = null; DialogueLine = 0;
            }
            return true;
        }

        public void Restore(string json)
        {
            var candidate = CheckpointCodec.Restore(json);
            if (RemapRoomIds(candidate, Content.ResolveCheckpointRoomId)) json = CheckpointCodec.Capture(candidate);
            ValidateContentState(candidate);
            _ = new AdventureEncounter(Content.encounter, candidate.roomId, new StorySession(candidate));
            Story.RestoreCheckpoint(json);
            RestoreLegacyWoodBox();
            Horror.Initialize();
            Encounter = new AdventureEncounter(Content.encounter, candidate.roomId, Story);
            SelectedItemId = null; ActiveDialogue = null; DialogueLine = 0;
        }

        public string CaptureCheckpoint()
        {
            Story.State.encounterCheckpoint = Encounter.Capture();
            return Story.CaptureCheckpoint();
        }

        internal string CapturePersistentCheckpoint()
        {
            string json = CaptureCheckpoint();
            var snapshot = CheckpointCodec.Restore(json);
            return RemapRoomIds(snapshot, AdventureDefinition.PersistentRoomId) ? CheckpointCodec.Capture(snapshot) : json;
        }

        private static bool RemapRoomIds(StoryState snapshot, Func<string, string> resolve)
        {
            bool changed = Remap(ref snapshot.roomId);
            for (int i = 0; i < snapshot.unlockedRooms.Count; i++)
            {
                var id = snapshot.unlockedRooms[i];
                if (Remap(ref id))
                {
                    snapshot.unlockedRooms[i] = id;
                    changed = true;
                }
            }
            if (snapshot.encounterCheckpoint != null)
                changed = Remap(ref snapshot.encounterCheckpoint.room) || changed;
            return changed;

            bool Remap(ref string id)
            {
                string resolved = resolve(id);
                if (resolved == id) return false;
                id = resolved;
                return true;
            }
        }

        public bool AdvanceEncounterClock(float elapsed)
        {
            if (!Encounter.Tick(elapsed)) return false;
            PublishEncounter();
            return true;
        }

        private void PublishEncounter()
        {
            Story.State.encounterCheckpoint = Encounter.Capture();
            if (Horror.Active && !string.IsNullOrEmpty(Encounter.Signal))
            {
                Story.State.dread = Encounter.Phase switch
                {
                    EncounterPhase.Warning => 8,
                    EncounterPhase.Pursue => 9,
                    EncounterPhase.Caught => 10,
                    EncounterPhase.Staggered => 7,
                    _ => Story.State.dread
                };
                Horror.Signal(HorrorTrigger.Encounter, Encounter.Signal);
            }
        }

        public void ValidateContentState(StoryState state)
        {
            if (Content.Room(state.roomId) == null || !state.unlockedRooms.Contains(state.roomId))
                throw new ArgumentException("Save refers to an unknown or locked current room.");
            if ((Content.Room(state.roomId).pastOnly && state.world != WorldPhase.PastEnclosed) ||
                (Content.Room(state.roomId).presentOnly && state.world != WorldPhase.Present))
                throw new ArgumentException("Save world does not match the saved room.");
            if (Content.isStoryDemo && state.ending != Content.Room(state.roomId).ending)
                throw new ArgumentException("Ending does not match the saved room.");
            foreach (var room in state.unlockedRooms)
                if (Content.Room(room) == null) throw new ArgumentException("Unknown room in save: " + room);
            foreach (var entry in state.inventory)
                if (Content.Item(entry.id) == null) throw new ArgumentException("Unknown item in save: " + entry.id);
            foreach (var clue in state.clues)
                if (Content.Clue(clue) == null) throw new ArgumentException("Unknown clue in save: " + clue);
            ValidateWoodBox(state);
            if (state.lockPicks == null) return;
            var savedIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            foreach (var saved in state.lockPicks)
            {
                if (string.IsNullOrWhiteSpace(saved?.puzzleId) || !savedIds.Add(saved.puzzleId))
                    throw new ArgumentException("Mã khóa trong điểm lưu bị thiếu hoặc trùng.");
                var definition = Content.rooms.SelectMany(room => room.hotspots)
                    .Select(hotspot => hotspot.minigame).OfType<LockPickDefinition>()
                    .FirstOrDefault(puzzle => puzzle.puzzleId == saved.puzzleId);
                LockPickMinigame.ValidateCheckpoint(definition, saved, state.solvedPuzzles.Contains(saved.puzzleId));
            }
        }

        private static InteractionResult Fail(string message) => new InteractionResult { message = message };
    }
}
