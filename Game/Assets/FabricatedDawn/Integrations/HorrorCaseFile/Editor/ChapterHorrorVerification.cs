using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class ChapterHorrorVerification
    {
        private const long Now = 100_000;

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra hồ sơ kinh dị Màn 7–8")]
        public static void Run()
        {
            var campaign = AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(
                CampaignSetup.CampaignPath);
            var content = campaign.CreateContent();
            var report = new VerificationReport { unityVersion = Application.unityVersion };
            Check(report, "The profile and asset references are valid", () =>
                Require(AdventureValidator.Errors(content).Count == 0, string.Join("\n", AdventureValidator.Errors(content))));
            Check(report, "The three ghost auras render behind their sprites and ignore input", () =>
            {
                const string folder = "Assets/FabricatedDawn/Art/Characters/Ghosts/";
                foreach (string name in new[] { "uncanny-child-door", "uncanny-father-gap", "uncanny-mother-door" })
                {
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(folder + name + ".png");
                    Require(sprite != null, name + " sprite is missing");
                    var stage = new VisualElement();
                    var figure = new VisualElement();
                    stage.Add(figure);
                    var ghost = GhostPresentation.Attach(figure, stage, sprite, new GhostPresentationOptions { reducedMotion = true });
                    var aura = stage.Q<VisualElement>("fd-ghost-aura");
                    Require(aura != null && stage.IndexOf(aura) < stage.IndexOf(figure) &&
                        aura.pickingMode == PickingMode.Ignore && aura.style.backgroundImage.value.texture != null,
                        name + " aura is missing, in front of its sprite or intercepting input");
                    ghost.Dispose();
                    Require(aura.parent == null, name + " aura outlives its presentation");
                }
            });
            foreach (var entry in content.horror.events)
                Check(report, entry.eventId, () => VerifyEvent(content, entry));
            Check(report, "Exploration cooldown and story signals", () => VerifyCooldown(content));
            Check(report, "Earlier chapters do not activate the finale horror director", () =>
            {
                var session = new AdventureSession(content);
                foreach (var chapter in campaign.chapters.Where(chapter => chapter.number < 7))
                {
                    session.Restore(chapter.editorPreviewCheckpoint);
                    Require(!session.Horror.Active, "Finale horror active in " + chapter.name);
                }
            });

            string directory = Path.Combine(Path.GetTempPath(), "FabricatedDawn-HorrorRules", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "horror-rules.json");
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log($"HORROR_RULE_CHECKS: {report.passed.Count} passed, {report.failed.Count} failed. {path}");
            if (report.failed.Count > 0) throw new InvalidOperationException(string.Join("\n", report.failed));
        }

        private static void VerifyEvent(AdventureDefinition content, HorrorEvent entry)
        {
            var session = Fixture(content, entry);
            Require(session.Horror.Next(Now) == null, "Started without a signal.");
            session.Horror.Signal(entry.trigger, "no-matching-key");
            Require(session.Horror.Next(Now) == null, "Accepted the wrong signal.");
            foreach (string required in entry.requires)
            {
                var state = Fixture(content, entry, skip: required);
                state.Horror.Signal(entry.trigger, entry.key);
                Require(state.Horror.Next(Now) != entry, "Started before " + required);
            }
            foreach (string forbidden in entry.forbids)
            {
                var state = Fixture(content, entry, forbidden: forbidden);
                state.Horror.Signal(entry.trigger, entry.key);
                Require(state.Horror.Next(Now) != entry, "Started with " + forbidden);
            }
            session.Horror.Signal(entry.trigger, entry.key);
            session.Horror.Signal(entry.trigger, entry.key);
            Require(session.Horror.Next(Now) == entry && session.Story.State.pendingHorrorEvents.Count == 1,
                "Did not queue once for the configured trigger.");
            session.Restore(session.CaptureCheckpoint());
            Require(session.Horror.Next(Now) == entry, "The pending signal did not survive a checkpoint.");
            session.Horror.Commit(entry, Now);
            session.Restore(session.CaptureCheckpoint());
            session.Horror.Signal(entry.trigger, entry.key);
            Require(session.Horror.Has("horror:" + entry.eventId) && session.Horror.Next(Now) != entry,
                "The cue replayed after restoring its completion flag.");
            Require(entry.dread == 0 || session.Story.State.dread == entry.dread, "The cue's dread did not persist.");
        }

        private static void VerifyCooldown(AdventureDefinition content)
        {
            var optional = content.horror.events.First(entry => !entry.storyCue);
            var story = content.horror.events.First(entry => entry.storyCue && entry.trigger == HorrorTrigger.Encounter);
            long elapsed = (long)(content.horror.cooldownSeconds * 1000);
            var scene = Fixture(content, optional);
            scene.Story.State.lastExplorationHorror = Now;
            scene.Horror.Signal(optional.trigger, optional.key);
            Require(scene.Horror.Next(Now + elapsed - 1) == null && scene.Horror.Next(Now + elapsed) == optional,
                "Exploration cue ignored the global cooldown or the trigger was discarded.");
            var chase = Fixture(content, story);
            chase.Story.State.lastExplorationHorror = Now;
            chase.Horror.Signal(story.trigger, story.key);
            Require(chase.Horror.Next(Now) == story, "The cooldown masked the pursuit signal.");
        }

        private static AdventureSession Fixture(AdventureDefinition content, HorrorEvent entry,
            string skip = null, string forbidden = null)
        {
            string room = entry.sceneId.EndsWith("*", StringComparison.Ordinal)
                ? content.rooms.First(scene => scene.id.StartsWith(entry.sceneId.TrimEnd('*'), StringComparison.Ordinal)).id
                : entry.sceneId;
            var session = new AdventureSession(content);
            var state = CheckpointCodec.Restore(session.CaptureCheckpoint());
            state.roomId = room;
            state.chapter = content.Room(room).chapter;
            state.world = WorldPhase.PastEnclosed;
            state.sanctuary = SanctuaryPhase.Broken;
            if (!state.unlockedRooms.Contains(room)) state.unlockedRooms.Add(room);
            state.pendingHorrorEvents.Clear();
            foreach (string condition in entry.requires)
                if (condition != skip) AddCondition(state, condition);
            if (forbidden != null) AddCondition(state, forbidden);
            session.Restore(CheckpointCodec.Capture(state));
            return session;
        }

        private static void AddCondition(StoryState state, string condition)
        {
            if (condition.StartsWith("clue:", StringComparison.Ordinal)) state.clues.Add(condition.Substring(5));
            else if (condition.StartsWith("puzzle:", StringComparison.Ordinal)) state.solvedPuzzles.Add(condition.Substring(7));
            else state.completedEvents.Add(condition);
        }

        private static void Check(VerificationReport report, string label, Action check)
        {
            try { check(); report.passed.Add(label); }
            catch (Exception exception) { report.failed.Add(label + " • " + exception.Message); }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
