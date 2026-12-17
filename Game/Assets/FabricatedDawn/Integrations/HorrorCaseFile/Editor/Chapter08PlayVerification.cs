using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class Chapter08PlayVerification
    {
        private const string Seven = CampaignSetup.Root + "/Chapter07/Chapter07.unity";
        private const string Eight = CampaignSetup.Root + "/Chapter08/";
        private const string Running = "FabricatedDawn.Chapter08PlayVerification";
        private const string Knife = "ITEM_MEMORY_KNIFE";
        private static string directory;
        private static VerificationReport report;
        private static string transitionCheckpoint, photoAttemptCheckpoint, finaleCheckpoint, hallCheckpoint;
        private static double warningStart;
        private static bool integrated, partialProgressRetried;
        private static int phase;
        private static double deadline, next;
        private static readonly List<string> shots = new List<string>();

        private static void Shot(string name)
        {
            if (Application.isBatchMode) return;
            var path = Path.Combine(directory, name + ".png");
            ScreenCapture.CaptureScreenshot(path);
            shots.Add(path);
        }

        private static bool ShotsReady() => shots.TrueForAll(File.Exists);

        static Chapter08PlayVerification() => EditorApplication.playModeStateChanged += OnPlay;

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra Màn 8 trong Play")]
        public static void Run()
        {
            if (!OpenScene(Seven)) return;
            SessionState.SetBool(Running, true);
            EditorApplication.isPlaying = true;
        }

        internal static void ContinueIntegration(CaseFileAdventureUI ui, string checkpointDirectory, VerificationReport completedChecks)
        {
            directory = checkpointDirectory;
            report = completedChecks;
            integrated = true;
            StartTransition(ui, ui.GetComponent<UIDocument>().rootVisualElement);
            BeginTick(1);
        }

        private static bool OpenScene(string path)
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi mở cảnh thử.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(path);
            return true;
        }

        private static void OnPlay(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Running, false))
            {
                directory = Path.Combine(Path.GetTempPath(), "FabricatedDawn-Chapter08Play", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(directory);
                report = new VerificationReport { unityVersion = Application.unityVersion };
                integrated = false;
                BeginTick(0);
            }
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                SessionState.SetBool(Running, false);
                EditorApplication.update -= Tick;
            }
        }

        private static void BeginTick(int firstPhase)
        {
            phase = firstPhase;
            photoAttemptCheckpoint = null;
            hallCheckpoint = null;
            partialProgressRetried = false;
            deadline = EditorApplication.timeSinceStartup + 90;
            next = 0;
            EditorApplication.update += Tick;
        }

        private static void StartTransition(CaseFileAdventureUI ui, VisualElement root)
        {
            var expected = new AdventureSession(ui.content);
            expected.Restore(ui.Session.CaptureCheckpoint());
            Require(expected.Interact("M7_TO_M8").succeeded, "The earned checkpoint cannot cross the threshold.");
            transitionCheckpoint = expected.CaptureCheckpoint();
            Click(root, "M7_TO_M8");
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup > deadline) { Finish(new TimeoutException("Phase " + phase)); return; }
            if (EditorApplication.timeSinceStartup < next) return;
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if (ui?.Session == null) return;
            if (ui.ApparitionPlaying) { next = EditorApplication.timeSinceStartup + .15; return; }
            next = EditorApplication.timeSinceStartup + .3;

            try
            {
                var root = ui.GetComponent<UIDocument>().rootVisualElement;
                var session = ui.Session;
                switch (phase)
                {
                    case 0:
                        ui.UseVerificationCheckpointDirectory(directory);
                        var chapter = AssetDatabase.LoadAssetAtPath<AdventureChapterDefinition>(Eight + "Chapter08.asset");
                        // The fixture was earned through M7. Step back to its exit so Play exercises the real scene load.
                        var previous = CheckpointCodec.Restore(chapter.editorPreviewCheckpoint);
                        previous.roomId = "M7_MILESTONE";
                        previous.chapter = 7;
                        previous.unlockedRooms.Remove("M8_LOOP_A");
                        previous.completedEvents.Remove("interaction:M7_TO_M8");
                        session.Restore(CheckpointCodec.Capture(previous));
                        ui.Show(CaseFileScreen.Hud);
                        Chapter07PlayVerification.SilenceAndReduce(ui, root);
                        StartTransition(ui, root);
                        break;
                    case 1:
                        if (ui.chapter.number != 8) return;
                        Shot("m8-loop-a");
                        Require(session.CurrentRoom.id == "M8_LOOP_A" && !session.Completed && Has(session, Knife) &&
                            session.Story.CaptureCheckpoint() == transitionCheckpoint &&
                            Path.GetDirectoryName(ui.CheckpointPath) == directory, "M7 scene transfer lost state or checkpoint scope.");
                        var firstQuickItem = root.Query<Button>(className: "fd-quick").ToList().FirstOrDefault();
                        Require(firstQuickItem?.Q<Label>(className: "fd-quick-name")?.text == ui.content.Item(Knife).displayName,
                            "The knife is hidden behind other items in the quick tray.");
                        var entryReload = new AdventureSession(session.Content);
                        new CheckpointStore(ui.CheckpointPath, ui.content.contentId).Load(entryReload);
                        Require(entryReload.Story.CaptureCheckpoint() == transitionCheckpoint,
                            "The M8 entry was not persisted in the same checkpoint.");
                        Require(EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == ui.chapter.scenePath),
                            "Chapter08 is missing from the campaign.");
                        var errors = AdventureValidator.Errors(ui.content);
                        Require(errors.Count == 0, string.Join("; ", errors));
                        var document = ui.GetComponent<UIDocument>();
                        Require(document != null && document.panelSettings != null && ui.campaign != null &&
                            ui.mainMenu != null && ui.hud != null && ui.inventory != null && ui.journal != null &&
                            ui.pause != null && ui.overrides != null, "A Chapter08 scene or UI reference is missing.");
                        Require(ui.chapter.rooms.All(room => room.pastOnly ? room.pastBackground?.texture != null :
                            room.presentOnly && room.presentBackground?.texture != null), "A Chapter08 background is missing.");
                        Require(ui.content.items.All(item => item.icon?.texture != null), "A Chapter08 item icon is missing.");
                        foreach (var sceneRoot in ui.gameObject.scene.GetRootGameObjects())
                            foreach (var node in sceneRoot.GetComponentsInChildren<Transform>(true))
                            {
                                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject) == 0,
                                    "Missing script on " + node.name);
                                Require(PrefabUtility.GetPrefabInstanceStatus(node.gameObject) != PrefabInstanceStatus.MissingAsset,
                                    "Missing prefab on " + node.name);
                            }
                        Pass("M8 scene references, scripts, prefab links, room sprites and item icons resolve.");
                        Pass(integrated
                            ? "M7 → M8 transfers the entire earned checkpoint, with only the destination and travel event added."
                            : "M7 → M8 transfers the entire preview fixture checkpoint, with only the destination and travel event added.");
                        CampaignPlayVerification.VerifyEarlierChapterUi(ui);
                        Pass("Chapter 8 renders items and journal notes from Chapters 1–6 after the scene transfer.");
                        Chapter07PlayVerification.Examine(root, "M8_OBSERVE_A", "M8_MARK_NEAR");
                        Click(root, "M8_LOOP_FORWARD");
                        break;
                    case 2:
                        Require(session.CurrentRoom.id == "M8_LOOP_B", "The second hall was not reached.");
                        Shot("m8-loop-b");
                        Require(session.Story.State.completedEvents.Contains("interaction:M8_HUSBAND"), "Husband did not appear.");
                        Click(root, "M8_LOOP_BACK");
                        Require(session.CurrentRoom.id == "M8_LOOP_A", "The false route did not loop.");
                        Click(root, "M8_LOOP_FORWARD");
                        Require(!session.CurrentRoom.hotspots.Any(h => h.id == "M8_HUSBAND" && session.IsVisible(h)) &&
                            !session.Story.State.pendingHorrorEvents.Contains("H8_LOOP_HUSBAND"),
                            "Husband replays after taking the false route.");
                        Select(ui, Knife);
                        Click(root, "M8_UNMASK");
                        Require(!session.Story.State.solvedPuzzles.Contains("M8_LOOP_CLEARED"), "The route skipped the second mark.");
                        Chapter07PlayVerification.Examine(root, "M8_OBSERVE_B", "M8_MARK_FAR");
                        Click(root, "M8_UNMASK");
                        Require(!session.Story.State.solvedPuzzles.Contains("M8_LOOP_CLEARED"), "Two notes bypassed the map deduction.");
                        Click(root, "M8_LOOP_BOARD");
                        Chapter07PlayVerification.Cite(root, "M8_MARK_FAR", "M8_MARK_NEAR");
                        Answer(root, "fixed");
                        Require(!session.Story.State.solvedPuzzles.Contains("M8_PATH_MAPPED"), "The loop accepted swapped observations.");
                        Chapter07PlayVerification.Cite(root, "M8_MARK_NEAR", "M8_MARK_FAR");
                        Answer(root, "fixed");
                        Click(root, "M8_UNMASK");
                        Require(Has(session, Knife) && session.Story.State.solvedPuzzles.Contains("M8_LOOP_CLEARED"),
                            "The memory knife failed or was consumed.");
                        Click(root, "M8_ENTER_HALL");
                        Pass("The loop requires two inspected signs, a route deduction with correctly attributed observations, and the knife.");
                        break;
                    case 3:
                        if (hallCheckpoint == null)
                        {
                            Require(session.Encounter.Phase == EncounterPhase.Patrol && File.Exists(ui.CheckpointPath), "No entry checkpoint.");
                            var saved = new AdventureSession(session.Content);
                            new CheckpointStore(ui.CheckpointPath, ui.content.contentId).Load(saved);
                            hallCheckpoint = saved.CaptureCheckpoint();
                            Click(root, "M8_LATCH");
                            Require(!session.Story.State.solvedPuzzles.Contains("M8_ALL_ANCHORS"), "The latch opened early.");
                            StartHallWarning(root, session);
                            warningStart = EditorApplication.timeSinceStartup;
                            Require(root.Q<Label>("fd-encounter-status")?.text.Contains("dép") == true &&
                                root.Q("fd-horror-countdown") != null, "A muted warning has no visual equivalent.");
                            var warningSave = new CheckpointStore(Path.Combine(directory, "warning-state.json"), ui.content.contentId);
                            warningSave.Save(session);
                            var warningReload = new AdventureSession(session.Content);
                            warningSave.Load(warningReload);
                            Require(warningReload.Encounter.Phase == EncounterPhase.Warning &&
                                warningReload.Encounter.Remaining > 3 && warningReload.Story.State.dread == 8,
                                "The timed warning and dread did not round-trip.");
                            return;
                        }
                        if (session.Encounter.Phase == EncounterPhase.Warning) return;
                        double warningLength = EditorApplication.timeSinceStartup - warningStart;
                        Require(session.Encounter.Phase == EncounterPhase.Pursue && warningLength >= 3 && warningLength <= 5.2,
                            $"The authored warning was not played for the right duration: {warningLength:F2}s.");
                        Click(root, "M8_HALL_WAIT");
                        Require(session.Encounter.Phase == EncounterPhase.Caught && session.Story.State.ending == StoryEnding.None,
                            "Waiting in sight did not cause Game Over separately from Bad Ending.");
                        Click(root, "fd-encounter-retry");
                        Require(session.CaptureCheckpoint() == hallCheckpoint && session.Encounter.Phase == EncounterPhase.Patrol,
                            "Retry did not restore the entrance flags, dread, route, inventory and evidence.");
                        Pass($"A muted and visible warning lasted {warningLength:F2}s. Capture restores the entire checkpoint without assigning an ending.");
                        StartHallWarning(root, session);
                        Click(root, "M8_HALL_HIDE");
                        Require(session.Encounter.Hidden && session.Encounter.Phase == EncounterPhase.Staggered &&
                            session.Encounter.Remaining is >= 20 and <= 40, "Cover did not give a protected interval.");
                        Reload(ui, root);
                        StartHallWarning(root, session);
                        Click(root, "M8_HALL_NEXT");
                        Require(session.Encounter.Phase == EncounterPhase.Investigate, "Retreat did not break sight.");
                        Click(root, "M8_PHOTO_WAIT");
                        Require(session.Encounter.Phase == EncounterPhase.Search, "The mother did not search the last room.");
                        Reload(ui, root);
                        Pass("During the warning, cover gives respite and a door redirects the search.");
                        break;
                    case 4:
                        if (photoAttemptCheckpoint == null)
                        {
                            photoAttemptCheckpoint = session.CaptureCheckpoint();
                            SetPhotoAnchor(ui, root);
                            Require(session.Encounter.Phase == EncounterPhase.Warning, "An anchor raised danger without the warning.");
                            next = EditorApplication.timeSinceStartup + 4.32;
                            return;
                        }
                        if (session.Encounter.Phase == EncounterPhase.Warning) return;
                        Require(session.Encounter.Phase == EncounterPhase.Pursue && session.Horror.Has("horror:H8_PHOTO_PURSUIT"),
                            "The photo event was not staged after the warning.");
                        Chapter07PlayVerification.RequirePointerTarget(root, "M8_PHOTO_WARD");
                        Chapter07PlayVerification.RequirePointerTarget(root, "M8_PHOTO_NEXT");
                        Require(root.Q<Label>("fd-encounter-status").text.Contains("thấy Nam rồi") &&
                            root.Q(className: "fd-shadow-near")?.resolvedStyle.opacity > .45f,
                            "The pursuit warning or its advancing shadow did not render.");
                        if (!partialProgressRetried)
                        {
                            Click(root, "M8_PHOTO_WAIT");
                            Require(session.Encounter.Phase == EncounterPhase.Caught, "The mother did not catch the exposed player at the photo.");
                            Click(root, "fd-encounter-retry");
                            Require(session.CaptureCheckpoint() == photoAttemptCheckpoint && session.Encounter.Phase == EncounterPhase.Patrol &&
                                session.SelectedItemId == null, "Retry after an anchor kept later progress or lost earlier evidence.");
                            photoAttemptCheckpoint = null;
                            Pass("Failure after placing an anchor restores the full entrance checkpoint; the photo can be earned again.");
                            partialProgressRetried = true;
                            return;
                        }
                        Select(ui, Knife);
                        Click(root, "M8_PHOTO_WARD");
                        Require(session.Encounter.Phase == EncounterPhase.Staggered && Has(session, Knife) &&
                            session.Encounter.Remaining is >= 27 and <= 28, "The knife did not create a 28-second window.");
                        VerifyOptionalEncounterStates(ui, session);
                        Click(root, "M8_PHOTO_NEXT");
                        Require(session.Encounter.Phase == EncounterPhase.Staggered, "Moving discarded the protected window.");
                        Shot("m8-child-room");
                        Click(root, "M8_BOWL_MATCH");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The bowl board opened without an observation.");
                        Chapter07PlayVerification.Examine(root, "M8_LOOK_BOWL", "M8_BOWL_MARK");
                        Chapter07PlayVerification.Examine(root, "M8_CERAMICS", "M8_BOWL_EDGE");
                        Click(root, "M8_BOWL_MATCH");
                        Chapter07PlayVerification.Cite(root, "M8_BOWL_MARK", "M8_BOWL_EDGE");
                        Answer(root, "plate");
                        Require(!session.Story.State.solvedPuzzles.Contains("M8_BOWL_PREPARED"), "The larger object's matching outline was accepted.");
                        Answer(root, "rabbit");
                        Click(root, "M8_TAKE_BOWL");
                        Select(ui, "M8_BOWL");
                        Click(root, "M8_PLACE_BOWL");
                        Click(root, "M8_CHILD_NEXT");
                        Click(root, "M8_RECORD_CHECK");
                        Chapter07PlayVerification.Cite(root, "M7_HOSPITAL_ACCOUNT", "M7_TIMELINE_CONCLUSION", "M7_TAPE_EVIDENCE");
                        Answer(root, "sources");
                        Require(!session.Story.State.clues.Contains("M8_CHECKABLE_RECORD"), "A recollection substituted for the visit record.");
                        Chapter07PlayVerification.Cite(root, "M7_HOSPITAL_ACCOUNT", "M7_VISIT_RECORD", "M7_TAPE_EVIDENCE");
                        Answer(root, "sources");
                        Click(root, "M8_TAKE_RECORD");
                        Select(ui, "M8_RECORD");
                        Click(root, "M8_PLACE_RECORD");
                        Require(new[] { "M8_ANCHOR_PHOTO", "M8_ANCHOR_CHILD", "M8_ANCHOR_RECORD" }
                            .All(session.Story.State.solvedPuzzles.Contains), "Not all anchors resolved through gameplay.");
                        Click(root, "M8_STUDY_BACK");
                        Click(root, "M8_CHILD_BACK");
                        Click(root, "M8_PHOTO_BACK");
                        Click(root, "M8_LATCH");
                        Click(root, "M8_RELEASE_PATH");
                        Require(session.CurrentRoom.id == "M8_RELEASE" && !session.Encounter.Active, "No safe finale checkpoint.");
                        Pass("The three anchors use evidence and valid objects during respite; the knife remains in inventory.");
                        break;
                    case 5:
                        Shot("m8-release-dawn");
                        VerifyGoodEnding(ui, root);
                        next = EditorApplication.timeSinceStartup + 1.35;
                        break;
                    case 6:
                        Require(root.Q(className: "fd-good-recede") != null, "The mother and child artwork did not start receding.");
                        break;
                    case 7:
                        if (!root.Q<Label>("fd-good-beat").text.Contains("sụp xuống")) return;
                        Require(root.Q(className: "fd-good-pair") == null &&
                            root.Q(className: "fd-good-haze") == null && root.Q(className: "fd-good-dim") != null,
                            "The timed collapse beat did not clear the figures and darken the past room.");
                        break;
                    case 8:
                        Click(root, "fd-good-next");
                        Require(root.Q<Label>("fd-good-beat").text.Contains("tỉnh dậy") &&
                            root.Q(className: "fd-good-art").style.backgroundImage.value.sprite == session.CurrentRoom.presentBackground,
                            "The waking beat does not show the real house.");
                        Shot("m8-present-waking");
                        break;
                    case 9:
                        Click(root, "fd-good-next");
                        Require(root.Q<Label>("fd-good-beat").text.Contains("cơ quan có thẩm quyền"), "The epilogue did not appear.");
                        break;
                    case 10:
                        if (!ShotsReady()) return;
                        Click(root, "fd-good-retry");
                        Require(session.Story.CaptureCheckpoint() == finaleCheckpoint && Has(session, Knife), "Finale retry lost the pre-choice save.");
                        Pass("Good plays the smoke and figures, collapse, waking and epilogue in order; Retry restores the pre-choice save.");
                        VerifyDeliberateBad(ui, root);
                        Finish(null);
                        return;
                }
                phase++;
            }
            catch (Exception exception) { Finish(exception); }
        }

        private static void StartHallWarning(VisualElement root, AdventureSession session)
        {
            var stool = root.Q("wooden-stool");
            Require(stool?.style.backgroundImage.value.sprite != null, "The sound distraction has no visible stool.");
            Click(root, "M8_NOISE_HALL");
            var shifted = root.Q("wooden-stool");
            Require(session.Encounter.Phase == EncounterPhase.Investigate &&
                shifted != null && shifted.style.left.value.value < stool.style.left.value.value,
                "Moving the visible stool did not redirect the mother.");
            for (int step = 0; step < 3; step++) Click(root, "M8_HALL_WAIT");
            Require(session.Encounter.Phase == EncounterPhase.Warning && session.Encounter.Remaining >= 3,
                "Detection did not open the warning.");
        }

        private static void VerifyOptionalEncounterStates(CaseFileAdventureUI ui, AdventureSession real)
        {
            string snapshot = real.CaptureCheckpoint();
            var simulation = new AdventureSession(ui.content);
            simulation.Restore(snapshot);
            Require(simulation.Encounter.Phase == EncounterPhase.Staggered &&
                Math.Abs(simulation.Encounter.Remaining - real.Encounter.Remaining) < .01,
                "An in-encounter restore lost the protected seconds.");
            Require(!simulation.AdvanceEncounterClock(19) && simulation.AdvanceEncounterClock(10) &&
                simulation.Encounter.Phase == EncounterPhase.Search, "Respite did not expire into search.");

            var warning = CheckpointCodec.Restore(snapshot);
            warning.encounterCheckpoint.phase = EncounterPhase.Pursue;
            warning.encounterCheckpoint.remaining = 0;
            warning.childHarmed = true;
            warning.encounterCheckpoint.knifeUses = 0;
            simulation.Restore(CheckpointCodec.Capture(warning));
            Require(simulation.SelectItem(Knife) && simulation.Interact("M8_PHOTO_WARD").succeeded &&
                simulation.Encounter.Remaining == 20 && !simulation.Encounter.CanUseKnife, "Hostile pursuit did not shorten and cap the knife response.");

            var charm = ui.content.Item(ui.content.encounter.protectionItem);
            warning.protectionCharges = 1;
            warning.husbandAttitude = -2;
            warning.childTrust = 1;
            simulation.Restore(CheckpointCodec.Capture(warning));
            Require((Has(simulation, charm.id) || simulation.Story.Collect(charm)) && simulation.Interact("M8_PHOTO_WAIT").succeeded &&
                simulation.Encounter.Phase == EncounterPhase.Staggered && !Has(simulation, charm.id) &&
                simulation.Story.State.protectionCharges == 0, "Protection was not spent on the single rescue.");
            var protectedSave = new CheckpointStore(Path.Combine(directory, "protection-verification.json"), ui.content.contentId);
            protectedSave.Save(simulation);
            protectedSave.Load(simulation);
            Require(simulation.Story.State.husbandAttitude == -2 && simulation.Story.State.childTrust == 1 &&
                simulation.Story.State.dread == 7 && !simulation.Encounter.HasProtection, "Trust, attitude, dread or the spent item did not persist.");

            var aid = CheckpointCodec.Restore(snapshot);
            aid.roomId = "M8_BEDROOM_1_PAST";
            if (!aid.unlockedRooms.Contains(aid.roomId)) aid.unlockedRooms.Add(aid.roomId);
            if (!aid.clues.Contains("M8_BOWL_MARK")) aid.clues.Add("M8_BOWL_MARK");
            aid.childTrust = ui.content.encounter.helpfulTrust;
            aid.encounterCheckpoint.room = aid.roomId;
            aid.encounterCheckpoint.phase = EncounterPhase.Patrol;
            aid.encounterCheckpoint.remaining = 0;
            aid.encounterCheckpoint.mother = 3;
            aid.encounterCheckpoint.direction = -1;
            simulation.Restore(CheckpointCodec.Capture(aid));
            Require(simulation.Interact("M8_CHILD_WAIT").succeeded && simulation.Encounter.Phase == EncounterPhase.Staggered &&
                simulation.Story.State.completedEvents.Contains("encounter:child-decoy") &&
                simulation.Story.State.pendingHorrorEvents.Contains("H8_CHILD_DECOY"), "High trust did not redirect the mother.");
            Pass("Isolated fixtures verify 28/20-second respite, one rescue, persisted trust and attitude, and high-trust child footsteps.");
        }

        private static void VerifyDeliberateBad(CaseFileAdventureUI ui, VisualElement root)
        {
            Click(root, "M8_BAD_CHOICE");
            Require(ui.Session.Story.State.ending == StoryEnding.None, "Merely inspecting the sacrifice committed Bad.");
            Click(root, "fd-horror-confirm-bad");
            Require(ui.Session.Story.State.ending == StoryEnding.Bad && ui.Session.Story.State.world == WorldPhase.PastEnclosed &&
                ui.CurrentScreen == CaseFileScreen.Ending, "The deliberate sacrifice was not separate from Game Over.");
            Pass("A confirmed sacrifice branches to Bad. Merely reading the choice changes no ending.");
        }

        private static void SetPhotoAnchor(CaseFileAdventureUI ui, VisualElement root)
        {
            var session = ui.Session;
            Click(root, "M8_HALL_NEXT");
            Click(root, "M8_PHOTO_MATCH");
            Require(root.Q<Button>("fd-evidence-submit") == null, "The frame opened without inspecting the mark.");
            Chapter07PlayVerification.Examine(root, "M8_LOOK_FRAME", "M8_FRAME_MARK");
            Click(root, "M8_PHOTO_MATCH");
            Require(root.Q<Button>("fd-evidence-submit") == null, "The frame alone gave away the missing edge.");
            Chapter07PlayVerification.Examine(root, "M8_PHOTO_FOLD_OPEN", "M8_PHOTO_FOLD");
            Click(root, "M8_PHOTO_MATCH");
            Chapter07PlayVerification.Cite(root, "M8_FRAME_MARK", "M8_PHOTO_FOLD");
            Answer(root, "A");
            Require(!session.Story.State.solvedPuzzles.Contains("M8_PHOTO_PREPARED"), "Wrong corner accepted.");
            Answer(root, "B");
            Click(root, "M8_TAKE_PHOTO");
            Select(ui, Knife);
            Click(root, "M8_PLACE_PHOTO");
            Require(!session.Story.State.solvedPuzzles.Contains("M8_ANCHOR_PHOTO") && Has(session, Knife), "Wrong item counted.");
            Select(ui, "M8_PHOTO");
            Click(root, "M8_PLACE_PHOTO");
            Require(session.Story.State.solvedPuzzles.Contains("M8_ANCHOR_PHOTO"), "The photo did not complete its anchor.");
        }

        private static void VerifyGoodEnding(CaseFileAdventureUI ui, VisualElement root)
        {
            const string choiceId = "M8_GOOD_CHOICE";
            var session = ui.Session;
            var choice = session.CurrentRoom.hotspots.Single(h => h.id == choiceId);
            Chapter07PlayVerification.RequirePointerTarget(root, choiceId);
            finaleCheckpoint = session.Story.CaptureCheckpoint();
            var candidate = CheckpointCodec.Restore(finaleCheckpoint);
            Require(candidate.ending == StoryEnding.None && candidate.world == WorldPhase.PastEnclosed,
                "Arriving with the requirements triggered Good before confirmation.");
            if (FullGamePlayTour.Active) FullGamePlayTour.CheckHistory(candidate);
            else Require(candidate.choices.SequenceEqual(CheckpointCodec.Restore(transitionCheckpoint).choices),
                "The Chapter 8 route changed an earlier choice.");
            Require(choice.requiredPuzzles.ToHashSet().SetEquals(new[] { "M8_ANCHOR_PHOTO", "M8_ANCHOR_CHILD", "M8_ANCHOR_RECORD" }) &&
                choice.requiredClues.ToHashSet().SetEquals(new[] { "M7_FEVER_CONCLUSION", "M7_COMPLICITY_CONCLUSION",
                    "M7_TIMELINE_CONCLUSION", "M8_CHECKABLE_RECORD" }), "The preview's Good conditions changed.");
            var incomplete = new AdventureSession(session.Content);
            foreach (string id in choice.requiredPuzzles.Concat(choice.requiredClues))
            {
                var missing = CheckpointCodec.Restore(finaleCheckpoint);
                Require(missing.solvedPuzzles.Remove(id) || missing.clues.Remove(id), "Test prerequisite was not earned: " + id);
                string before = CheckpointCodec.Capture(missing);
                incomplete.Restore(before);
                Require(!incomplete.Interact(choiceId).succeeded && incomplete.Story.CaptureCheckpoint() == before,
                    "Good accepted a missing requirement or changed progress: " + id);
            }
            var harmed = CheckpointCodec.Restore(finaleCheckpoint);
            harmed.childHarmed = true;
            incomplete.Restore(CheckpointCodec.Capture(harmed));
            Require(!incomplete.IsVisible(choice) && !incomplete.Interact(choiceId).succeeded, "Serious harm did not lock Good.");
            Pass("Good waits for the player's choice. Missing anchors, missing evidence and serious harm to the child independently lock it.");

            var realInventory = candidate.inventory.Where(e => !e.pastOnly).Select(JsonUtility.ToJson).ToArray();
            Click(root, choiceId);
            var ending = session.Story.State;
            Require(ending.ending == StoryEnding.Good && session.CurrentRoom.id == "M8_PRESENT" &&
                ending.world == WorldPhase.Present && !session.Encounter.Active &&
                ending.inventory.Select(JsonUtility.ToJson).SequenceEqual(realInventory) && Has(session, "M8_RECORD") &&
                ending.clues.SequenceEqual(candidate.clues) && ending.solvedPuzzles.SequenceEqual(candidate.solvedPuzzles),
                "Good did not restore Present with the real inventory and evidence preserved.");
            Require(root.Q<Label>("fd-good-beat").text.Contains("nắm tay con gái") &&
                root.Q<Label>("fd-good-beat").text.Contains("bước vào làn khói hương") &&
                root.Q(className: "fd-good-pair")?.style.backgroundImage.value.sprite != null &&
                root.Q(className: "fd-good-haze")?.style.backgroundImage.value.sprite != null &&
                session.CurrentRoom.endingBeats[0].cue != null,
                "The smoke and figures did not appear on the first beat.");
            var endingStore = new CheckpointStore(Path.Combine(directory, "ending-verification.json"), ui.content.contentId);
            endingStore.Save(session);
            var endingReload = new AdventureSession(session.Content);
            endingStore.Load(endingReload);
            Require(endingReload.Story.CaptureCheckpoint() == session.Story.CaptureCheckpoint(),
                "The completed ending does not round-trip as consistent Present state.");
            Pass("Good confirmation reaches Present, preserves notes and puzzle history, and round-trips in an isolated save.");
        }

        private static bool Has(AdventureSession session, string item) => session.Story.State.inventory.Exists(e => e.id == item);
        private static void Reload(CaseFileAdventureUI ui, VisualElement root) { ui.Show(CaseFileScreen.Pause); Click(root, "menu-item-03"); }
        private static void Select(CaseFileAdventureUI ui, string id)
        {
            var root = ui.GetComponent<UIDocument>().rootVisualElement;
            string name = ui.content.Item(id).displayName;
            Submit(root.Query<Button>(className: "fd-quick").ToList().Find(button =>
                button.text == name || button.Q<Label>(className: "fd-quick-name")?.text == name), name);
            Require(ui.Session.SelectedItemId == id, "The quick tray did not select " + id);
        }
        private static void Answer(VisualElement root, string id)
        { Click(root, "fd-evidence-option-" + id); Click(root, "fd-evidence-submit"); }
        private static void Click(VisualElement root, string id) => Submit(root.Q<Button>(id), id);
        private static void Submit(Button button, string name)
        {
            Require(button != null && button.enabledInHierarchy, "Button unavailable: " + name);
            using var evt = NavigationSubmitEvent.GetPooled();
            evt.target = button;
            button.SendEvent(evt);
        }
        private static void Require(bool condition, string error) { if (!condition) throw new InvalidOperationException(error); }
        private static void Pass(string check) => report.passed.Add(check);

        private static void Finish(Exception error)
        {
            EditorApplication.update -= Tick;
            SessionState.SetBool(Running, false);
            if (error != null) report.failed.Add($"Phase {phase}: {error}");
            var output = Path.Combine(directory, integrated ? "chapter07-08-integration.json" : "chapter08-play-checks.json");
            File.WriteAllText(output, JsonUtility.ToJson(report, true));
            Debug.Log($"CHAPTER08_PLAY_CHECKS: {report.passed.Count} passed, {report.failed.Count} failed. {output}");
            if (Application.isBatchMode) EditorApplication.Exit(report.failed.Count == 0 ? 0 : 1);
            else EditorApplication.isPlaying = false;
        }
    }
}
