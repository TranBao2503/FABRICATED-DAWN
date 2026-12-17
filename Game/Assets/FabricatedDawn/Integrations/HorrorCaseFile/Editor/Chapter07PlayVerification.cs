using System;
using System.Collections;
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
    public static class Chapter07PlayVerification
    {
        private const string ScenePath = CampaignSetup.Root + "/Chapter07/Chapter07.unity";
        private const string Running = "FabricatedDawn.Chapter07PlayVerification";
        private const string Integrated = Running + ".Integrated";
        private const string WoodBoxOnly = Running + ".WoodBoxOnly";
        private const string LockPickOnly = Running + ".LockPickOnly";
        private const int ChasePhase = 8;
        private static string directory;
        private static VerificationReport report;
        private static int phase;
        private static double deadline, next;
        private static bool interruptedWarning;
        private static IEnumerator woodBoxTour;
        private static IEnumerator lockPickTour;
        private static bool careShot;
        private static readonly List<string> shots = new List<string>();

        private static void Shot(string name)
        {
            if (Application.isBatchMode || SessionState.GetBool(WoodBoxOnly, false) ||
                SessionState.GetBool(LockPickOnly, false)) return;
            var path = Path.Combine(directory, name + ".png");
            ScreenCapture.CaptureScreenshot(path);
            shots.Add(path);
        }

        private static bool ShotsReady() => shots.TrueForAll(File.Exists);

        static Chapter07PlayVerification() => EditorApplication.playModeStateChanged += OnPlay;

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra Màn 7 trong Play")]
        public static void Run() => Start(false);

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra tích hợp Màn 7–8 và Good Ending")]
        public static void RunIntegration() => Start(true);

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra hộp gỗ P7.1 trong Play")]
        public static void RunWoodBox() => Start(false, true);

        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra ổ khóa P7.2 trong Play")]
        public static void RunLockPick() => Start(false, lockPickOnly: true);

        private static void Start(bool integrated, bool woodBoxOnly = false, bool lockPickOnly = false)
        {
            if (!OpenPreview()) return;
            SessionState.SetBool(Integrated, integrated);
            SessionState.SetBool(WoodBoxOnly, woodBoxOnly);
            SessionState.SetBool(LockPickOnly, lockPickOnly);
            SessionState.SetBool(Running, true);
            EditorApplication.isPlaying = true;
        }

        private static bool OpenPreview()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi mở Màn 7.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(ScenePath);
            return true;
        }

        private static void OnPlay(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Running, false))
            {
                string suite = SessionState.GetBool(LockPickOnly, false) ? "FabricatedDawn-LockPickPlay" :
                    SessionState.GetBool(WoodBoxOnly, false) ? "FabricatedDawn-WoodBoxPlay" :
                    SessionState.GetBool(Integrated, false) ? "FabricatedDawn-Chapter07-08Integration" : "FabricatedDawn-Chapter07Play";
                directory = Path.Combine(Path.GetTempPath(), suite, Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(directory);
                report = new VerificationReport { unityVersion = Application.unityVersion };
                phase = FullGamePlayTour.Begin() ? -1 : 0;
                woodBoxTour = null;
                lockPickTour = null;
                interruptedWarning = false;
                deadline = EditorApplication.timeSinceStartup + 90;
                next = 0;
                EditorApplication.update += Tick;
            }
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                SessionState.SetBool(Running, false);
                SessionState.SetBool(Integrated, false);
                SessionState.SetBool(WoodBoxOnly, false);
                SessionState.SetBool(LockPickOnly, false);
                EditorApplication.update -= Tick;
            }
        }

        internal static void StartFullGame()
        {
            SessionState.SetBool(Running, true);
            SessionState.SetBool(Integrated, true);
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            if (EditorApplication.timeSinceStartup > deadline)
            {
                Finish(new TimeoutException("Phase " + phase));
                return;
            }
            if (EditorApplication.timeSinceStartup < next) return;
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if (ui?.Session == null) return;
            if (ui.ApparitionPlaying)
            {
                try
                {
                    if (phase == ChasePhase && !interruptedWarning) InterruptWarning(ui);
                    next = EditorApplication.timeSinceStartup + .13;
                }
                catch (Exception exception) { Finish(exception); }
                return;
            }
            next = EditorApplication.timeSinceStartup + .25;

            try
            {
                var root = ui.GetComponent<UIDocument>().rootVisualElement;
                var session = ui.Session;
                var story = session.Story.State;
                switch (phase)
                {
                    case -1:
                        if (!FullGamePlayTour.Advance(ui, directory, Pass)) return;
                        VerifySceneReferences(ui);
                        SilenceAndReduce(ui, root);
                        woodBoxTour = WoodBoxPlayVerification.Tour(ui, root, Pass);
                        phase = 0;
                        break;
                    case 0:
                        Require(ui.standaloneChapterPreview && ui.CurrentScreen == CaseFileScreen.MainMenu,
                            "Standalone preview did not open its main menu.");
                        Require(Path.GetFileName(Path.GetDirectoryName(ui.CheckpointPath)) == "Chapter07",
                            "Preview did not isolate its default save path.");
                        Require(Array.Exists(EditorBuildSettings.scenes, scene => scene.enabled && scene.path == ScenePath),
                            "Chapter07 must be in the campaign build.");
                        var errors = AdventureValidator.Errors(ui.content);
                        Require(errors.Count == 0, string.Join("\n", errors));
                        VerifySceneReferences(ui);
                        Pass("The Unity scene, controllers, UI templates, room sprites and item icons resolve.");
                        ui.UseVerificationCheckpointDirectory(directory);
                        Click(root, "menu-item-02");
                        Require(ui.Session.CurrentRoom.id == "M7_BEDROOM_1_PAST" &&
                            ui.Session.Story.State.world == WorldPhase.PastEnclosed &&
                            ui.Session.Story.State.sanctuary == SanctuaryPhase.Broken && ui.Session.Story.State.dread == 5 &&
                            ui.Session.Story.State.choices.Contains("M5_CHOICE_LEAVE") &&
                            !ui.Session.Story.State.inventory.Exists(item => item.id == "ITEM_PENCIL") &&
                            !ui.Session.Story.State.clues.Contains("M7_FEVER_LOG"), "The preview did not start before Chapter 7 investigation.");
                        CampaignPlayVerification.VerifyEarlierChapterUi(ui);
                        if (!SessionState.GetBool(WoodBoxOnly, false) && !SessionState.GetBool(LockPickOnly, false))
                            SilenceAndReduce(ui, root);
                        Pass("Standalone Chapter 7 opens with earlier items and notes, before any Chapter 7 investigation.");
                        woodBoxTour = WoodBoxPlayVerification.Tour(ui, root, Pass);
                        break;
                    case 1:
                        if (woodBoxTour != null)
                        {
                            if (!careShot) { careShot = true; Shot("m7-care-initial"); }
                            if (woodBoxTour.MoveNext()) return;
                            woodBoxTour = null;
                            if (SessionState.GetBool(WoodBoxOnly, false))
                            {
                                Finish(null);
                                return;
                            }
                            story = session.Story.State;
                        }
                        Shot("m7-care-after-box");
                        RequirePointerTarget(root, "M7_LOG");
                        RequirePointerTarget(root, "M7_CARE_EXIT");
                        string beforeReading = session.Story.CaptureCheckpoint();
                        Click(root, "M7_LOG");
                        Require(root.Q<Label>("fd-observation-copy") == null && session.Story.CaptureCheckpoint() == beforeReading,
                            "Opening the notebook revealed or collected a clue.");
                        Require(root.Q("fd-observation-artwork")?.style.backgroundImage.value.sprite != null,
                            "The initial close-up did not bind the original notebook artwork.");
                        var fullPage = root.Q<Label>("fd-document-copy");
                        Require(fullPage?.text.Contains("40°C") == true && fullPage.text.Contains("05 giờ 45"),
                            "Opening the notebook did not show the full page.");
                        float originalTypeSize = fullPage.style.fontSize.value.value;
                        Click(root, "fd-document-text-size");
                        Require(fullPage.style.fontSize.value.value > originalTypeSize &&
                            session.Story.CaptureCheckpoint() == beforeReading, "Larger print changed the evidence or did not increase the type size.");
                        Click(root, "fd-observation-zoom");
                        Require(root.Q<Button>("fd-observation-zoom").text == "Thu nhỏ", "Zoom did not switch.");
                        Click(root, "fd-observe-M7_FEVER_LOG");
                        Require(root.Q<Label>("fd-observation-copy").text.Contains("40°C") &&
                            !story.clues.Contains("M7_FEVER_LOG") && !session.Horror.Has("horror:H7_FEVER_CHILD") &&
                            root.Q("fd-horror-caption") == null, "The cue ran while reading or reading alone recorded the clue.");
                        Click(root, "fd-observation-note");
                        Require(story.clues.Contains("M7_FEVER_LOG"), "Explicit observation did not write to the journal.");
                        Observe(root, "M7_FILING_TAG", 1);
                        Click(root, "fd-observation-close");
                        Require(session.Horror.Has("horror:H7_FEVER_CHILD") &&
                            root.Q<Label>("fd-horror-caption").text.Contains("vẽ"), "The child's cue was not activated after closing.");
                        ClickText(root, "Sổ manh mối");
                        Require(root.Q<Button>("fd-clue-M7_FILING_TAG") != null &&
                            root.Q<Button>("fd-clue-M7_FEVER_CONCLUSION") == null &&
                            root.Q(className: "fd-journal-owner-image")?.style.backgroundImage.value.sprite == ui.content.journalPortrait &&
                            ui.content.journalPortrait != null, "The journal lost the raw note or showed a conclusion early.");
                        Require(root.Q<Label>("fd-horror-margin")?.text == "Đừng gập trang.", "The one-time marginal note is missing.");
                        Click(root, "fd-journal-tasks");
                        var taskPage = root.Q<ScrollView>("page-scroll");
                        Require(taskPage.Query<Label>().ToList().Exists(label => label.text == session.Objective) &&
                            taskPage.Query<Label>().ToList().Exists(label => label.text == "Chưa biết"), "The journal lost the current task.");
                        Click(root, "fd-horror-marginalia");
                        if (FullGamePlayTour.Active) FullGamePlayTour.CheckHistory(story);
                        else Require(story.choices.SequenceEqual(CheckpointCodec.Restore(ui.chapter.editorPreviewCheckpoint).choices),
                            "The optional journal page changed a story choice.");
                        ui.Show(CaseFileScreen.Hud);
                        ui.Show(CaseFileScreen.Journal);
                        Require(root.Q("fd-horror-margin") == null, "The journal horror repeated.");
                        ui.Show(CaseFileScreen.Hud);
                        Click(root, "M7_PENCIL");
                        Click(root, "M7_CARE_EXIT");
                        Click(root, "M7_LANDING_DOWN");
                        Click(root, "M7_FEVER_BOARD");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The case board opened before there were sources.");
                        Examine(root, "M7_ACCOUNT", "M7_HOSPITAL_ACCOUNT");
                        Click(root, "M7_LIVING_KITCHEN");
                        Require(session.CurrentRoom.id == "M7_KITCHEN" && root.Q<Button>("M7_TAKE_KEY") == null,
                            "The hairpin was exposed before looking under the liner.");
                        Click(root, "M7_WRAPPER");
                        Observe(root, "M7_MEDICINE");
                        Require(!story.clues.Contains("M7_MED_KEY_SPOT"), "The visible blister awarded the hidden detail.");
                        Observe(root, "M7_MED_KEY_SPOT", 1);
                        Click(root, "fd-observation-close");
                        Click(root, "M7_TAKE_KEY");
                        Click(root, "M7_KITCHEN_EXIT");
                        Shot("m7-living");
                        Pass("Looking, reading and recording are separate; the hairpin requires inspecting the tin liner across three rooms.");
                        break;
                    case 2:
                        bool lockPickOnly = SessionState.GetBool(LockPickOnly, false);
                        if (lockPickTour == null)
                        {
                            Click(root, "M7_LIVING_STAIRS");
                            Click(root, "M7_TO_STUDY");
                            if (lockPickOnly) report.passed.Clear();
                            Require(root.Q<Button>("M7_RECORD") == null, "The record is exposed while the cabinet is locked.");
                            ClickInQuickTray(root, session.Content.Item("ITEM_PENCIL").displayName);
                            Click(root, "M7_ARCHIVE_LOCK");
                            Require(Has(story, "ITEM_PENCIL") && root.Q("fd-lock-pick") == null &&
                                !story.solvedPuzzles.Contains("M7_ARCHIVE_UNLOCKED"), "A wrong tool opened the cabinet or was consumed.");
                            ClickInQuickTray(root, "Kẹp tóc thép");
                            Click(root, "M7_ARCHIVE_LOCK");
                            lockPickTour = LockPickPlayVerification.Tour(ui, root, lockPickOnly ? Pass : _ => { }, lockPickOnly);
                            return;
                        }
                        if (lockPickTour.MoveNext()) return;
                        lockPickTour = null;
                        story = session.Story.State;
                        Shot("m7-study-after-archive");
                        Require(story.solvedPuzzles.Contains("M7_ARCHIVE_UNLOCKED") && Has(story, "M7_STUDY_KEY"),
                            "Picking the four pins did not open the cabinet or consumed the hairpin.");
                        Require(session.Horror.Has("horror:H7_ARCHIVE_DRAWER") &&
                            root.Q("fd-horror-light")?.ClassListContains("fd-horror-smooth") == true,
                            "The archive cue did not use the reduced-effects fade.");
                        Click(root, "M7_ARCHIVE_INDEX");
                        Answer(root, "file42");
                        Require(!story.solvedPuzzles.Contains("M7_ARCHIVE_INDEXED") && root.Q<Label>("fd-evidence-status").text.Length > 0,
                            "An unrelated folio produced the visit record.");
                        Answer(root, "file24");
                        Click(root, "M7_RECORD");
                        Observe(root, "M7_RECORD_STAMP");
                        Observe(root, "M7_VISIT_RECORD", 1);
                        Click(root, "fd-observation-close");
                        if (lockPickOnly)
                        {
                            Require(story.clues.Contains("M7_VISIT_RECORD"), "The original visit evidence is unavailable.");
                            Pass("The original folder index rejects the wrong file and yields the existing clinic record.");
                            Finish(null);
                            return;
                        }
                        Click(root, "M7_STUDY_EXIT");
                        Click(root, "M7_LANDING_DOWN");
                        Click(root, "M7_FEVER_BOARD");
                        Require(root.Query<Button>().ToList().Count(button => button.name.StartsWith("fd-evidence-option-")) == 3,
                            "The board does not present three hypotheses.");
                        Click(root, "fd-evidence-option-conflict");
                        Require(!root.Q<Button>("fd-evidence-submit").enabledInHierarchy,
                            "A hypothesis alone can submit.");
                        Cite(root, "M7_FEVER_LOG", "M7_VISIT_RECORD", "M7_MEDICINE");
                        var beforeDeduction = story.clues.ToArray();
                        Click(root, "fd-evidence-submit");
                        Require(story.clues.SequenceEqual(beforeDeduction) &&
                            root.Q<Label>("fd-evidence-status").text.Contains("lời"), "The right conclusion worked with the wrong evidence.");
                        Cite(root, "M7_HOSPITAL_ACCOUNT", "M7_VISIT_RECORD", "M7_MEDICINE");
                        Answer(root, "elsewhere");
                        Require(story.clues.SequenceEqual(beforeDeduction) && root.Q("fd-horror-caption") == null,
                            "Sources alone unlocked the conclusion.");
                        Require(root.Q<Label>("fd-evidence-quote-1").text.Contains("vắng mặt", StringComparison.OrdinalIgnoreCase),
                            "The matched excerpts cannot be read side by side.");
                        Answer(root, "conflict");
                        Require(story.clues.Contains("M7_FEVER_CONCLUSION") && ui.GetComponents<AudioSource>().All(source => source.volume == 0) &&
                            File.Exists(ui.CheckpointPath), "A verified deduction, sound route or checkpoint is missing.");
                        Pass("The cabinet opens after the lock pick, the index rejects the wrong folder, and the fever board checks the claim and each citation.");
                        break;
                    case 3:
                        Require(story.completedEvents.Contains("interaction:M7_CARE_SHADOW"), "The contradiction did not trigger the investigation cue.");
                        Click(root, "M7_LIVING_STAIRS");
                        Click(root, "M7_TO_STUDY");
                        Shot("m7-study-revisit");
                        Click(root, "M7_TAPE_BOARD");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The complicity board opened without the transcript.");
                        Require(root.Q<Button>("M7_CASSETTE") == null, "The cassette was visible before its box was checked.");
                        Click(root, "M7_SECOND_DRAWER");
                        Examine(root, "M7_CASSETTE_CASE", "M7_TAPE_SLACK");
                        Click(root, "M7_CASSETTE");
                        Click(root, "M7_LETTER_OPEN");
                        Observe(root, "M7_LETTER");
                        Observe(root, "M7_CACHE_ORDER", 1);
                        Require(!session.Horror.Has("horror:H7_LETTER_WARP"), "The letter started a scare inside the reader.");
                        Click(root, "fd-observation-close");
                        Click(root, "M7_STUDY_EXIT");
                        Require(session.CurrentRoom.id == "M7_BEDROOM_2_PAST" && session.Horror.Has("horror:H7_WRONG_DOOR_USED"),
                            "The letter did not alter the next doorway.");
                        Click(root, "M7_STUDY_EXIT");
                        Click(root, "M7_LANDING_DOWN");
                        Examine(root, "M7_DIVORCE_OPEN", "M7_DIVORCE_NOTE");
                        Require(root.Q<Button>("M7_TAPE_PLAY") == null, "Cassette can play without installation.");
                        ClickInQuickTray(root, "Băng cassette (ký ức)");
                        Click(root, "M7_TAPE_REPAIR");
                        Require(!story.solvedPuzzles.Contains("M7_TAPE_REPAIRED") && Has(story, "ITEM_CASSETTE"),
                            "Using the raw cassette repaired it or consumed it.");
                        ClickInQuickTray(root, session.Content.Item("ITEM_PENCIL").displayName);
                        Click(root, "M7_TAPE_REPAIR");
                        Require(Has(story, "ITEM_PENCIL") && story.solvedPuzzles.Contains("M7_TAPE_REPAIRED"),
                            "The pencil did not repair the tape.");
                        Click(root, "M7_TAPE_LOAD");
                        Require(!story.solvedPuzzles.Contains("M7_TAPE_LOADED"), "The player accepted an empty selection.");
                        ClickInQuickTray(root, "Băng cassette (ký ức)");
                        Click(root, "M7_TAPE_LOAD");
                        Click(root, "M7_TAPE_PLAY");
                        Require(root.Q<Label>("fd-document-copy")?.text.Contains("00:28") == true,
                            "Playing the cassette did not open the full transcript.");
                        ClickText(root, "Nói tiếp ›");
                        Require(!story.clues.Contains("M7_TAPE_EVIDENCE") && root.Q("fd-horror-caption") == null,
                            "A partial transcript awarded the evidence or triggered the room.");
                        Require(root.Q<Label>("fd-document-copy")?.text.Contains("01:40") == true,
                            "The second transcript page did not reach the end of the recording.");
                        ClickText(root, "Khép lại câu chuyện");
                        Require(story.clues.Contains("M7_TAPE_EVIDENCE"), "The completed transcript did not enter the journal.");
                        Pass("Cassette clues require checking the case, winding with the pencil, loading the tape and finishing the transcript.");
                        break;
                    case 4:
                        Require(story.completedEvents.Contains("interaction:M7_CHAIR_SHADOW"), "The post-transcript apparition did not happen.");
                        Click(root, "M7_LIVING_STAIRS");
                        Click(root, "M7_TO_STUDY");
                        Click(root, "M7_TAPE_BOARD");
                        Cite(root, "M7_DIVORCE_NOTE", "M7_LETTER");
                        Answer(root, "complicity");
                        Shot("m7-memory");
                        Require(!story.solvedPuzzles.Contains("M7_COMPLICITY_RECONCILED"), "Divorce notes substituted for the recorded admission.");
                        Cite(root, "M7_TAPE_EVIDENCE", "M7_LETTER");
                        Answer(root, "ignorance");
                        Require(!story.solvedPuzzles.Contains("M7_COMPLICITY_RECONCILED"), "Wrong conclusion opened the memory room.");
                        Answer(root, "complicity");
                        Click(root, "M7_STUDY_EXIT");
                        Require(root.Q("M7_TO_STUDY") == null, "The same door still exposes the pre-memory version.");
                        Require(root.Q("M7_TO_MEMORY") != null, "The wooden door near the bathroom lost its memory entry.");
                        Click(root, "fd-turn-view");
                        Require(root.Q("M7_TO_MEMORY") == null, "The green door still leads to the memory version.");
                        Require(root.Q("M7_LANDING_CARE") != null, "The green door no longer leads to the child room after reconciliation.");
                        Click(root, "fd-turn-view");
                        Click(root, "M7_TO_MEMORY");
                        Require(session.CurrentRoom.id == "M7_BEDROOM_2_MEMORY_PAST", "The revealed memory room did not open.");
                        Click(root, "M7_TIMELINE_BOARD");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The timeline opened without inspecting the fragments.");
                        Click(root, "M7_TIMELINE_CLUE");
                        Observe(root, "M7_DISCOVERY_TRACE");
                        Observe(root, "M7_TIMELINE_EVIDENCE", 1);
                        Click(root, "fd-observation-close");
                        Click(root, "M7_TIMELINE_BOARD");
                        Cite(root, "M7_DISCOVERY_TRACE", "M7_TIMELINE_EVIDENCE");
                        Answer(root, "confrontation", "discovery", "husband_death", "wife_death");
                        Require(!story.solvedPuzzles.Contains("M7_THREE_DEATHS"), "Wrong timeline was accepted.");
                        Click(root, "fd-evidence-reset");
                        Cite(root, "M7_DISCOVERY_TRACE", "M7_TIMELINE_EVIDENCE");
                        Answer(root, "discovery", "confrontation", "husband_death", "wife_death");
                        Require(ui.ApparitionPlaying && !story.completedEvents.Contains("horror:H7_TIMELINE_MEMORY"),
                            "The distorted recollection was skipped before its sequence.");
                        break;
                    case 5:
                        Require(story.completedEvents.Contains("horror:H7_TIMELINE_MEMORY"), "The distorted recollection did not finish.");
                        Click(root, "M7_CACHE_BOARD");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The cache opened before the memory and physical mark.");
                        Dialogue(root, "M7_SEQUENCE");
                        Click(root, "M7_CACHE_BOARD");
                        Require(root.Q<Button>("fd-evidence-submit") == null, "The cache opened before the rail was inspected.");
                        Examine(root, "M7_RIM", "M7_CACHE_MARK");
                        Click(root, "M7_CACHE_BOARD");
                        Answer(root, "lift", "slide_left");
                        Require(!story.solvedPuzzles.Contains("M7_CACHE_OPEN"), "The latch accepted the reverse order.");
                        Click(root, "fd-evidence-reset");
                        Answer(root, "slide_left", "lift");
                        Click(root, "M7_KNIFE");
                        Require(Has(story, "ITEM_MEMORY_KNIFE") && root.Q<Button>("M7_KNIFE") == null,
                            "The knife did not enter the inventory or its scene pickup remained visible.");
                        Pass("Cassette and letter corroborate the cover-up; ordered fragments and earlier latch instructions unlock the knife.");
                        break;
                    case 6:
                        Require(story.completedEvents.Contains("interaction:M7_FATHER"), "Knife pickup did not trigger the father's reaction.");
                        RequirePointerTarget(root, "M7_PRACTICE");
                        Click(root, "M7_PRACTICE");
                        Require(!story.solvedPuzzles.Contains("M7_KNIFE_LEARNED"), "Practice succeeded without selecting the knife.");
                        ClickInQuickTray(root, "Con dao gây án (ký ức)");
                        Click(root, "M7_PRACTICE");
                        Require(story.solvedPuzzles.Contains("M7_KNIFE_LEARNED"), "Knife practice did not complete.");
                        Click(root, "M7_LEAVE_MEMORY");
                        Require(session.CurrentRoom.id == "M7_BEDROOM_2_MEMORY_PAST", "Leaving skipped the knife memory.");
                        Dialogue(root, "M7_KNIFE_MEMORY");
                        Require(ui.ApparitionPlaying, "The wife's recollection lacked its staged shadow and sound.");
                        Shot("m7-memory-knife");
                        break;
                    case 7:
                        Require(story.completedEvents.Contains("horror:H7_WIFE_MEMORY"), "The wife's recollection did not finish.");
                        Click(root, "M7_LEAVE_MEMORY");
                        Require(session.CurrentRoom.id == "M7_CHASE", "Chase transition failed.");
                        Shot("m7-chase-hall");
                        break;
                    case ChasePhase:
                        Require(interruptedWarning, "Warning was not observed while its input blocker was active.");
                        Require(story.completedEvents.Contains("interaction:M7_MOTHER"), "Pursuit warning did not trigger.");
                        Require(session.Objective.Contains("cửa nâu"), "The objective still asks the player to click a vanished silhouette.");
                        RequirePointerTarget(root, "M7_HOLD_MOTHER");
                        RequirePointerTarget(root, "M7_RUSH_PAST");
                        var checkpoint = session.Story.CaptureCheckpoint();
                        ClickInQuickTray(root, "Con dao gây án (ký ức)");
                        Click(root, "M7_RUSH_PAST");
                        Require(session.CurrentRoom.id == "M7_RETREAT" && story.ending == StoryEnding.None,
                            "Wrong route did not retreat or assigned an ending.");
                        Click(root, "M7_PRACTICE_HIDE");
                        ClickText(root, "Tạm dừng");
                        Click(root, "menu-item-03");
                        Require(ui.CurrentScreen == CaseFileScreen.Hud && session.SelectedItemId == null &&
                            session.Story.CaptureCheckpoint() == checkpoint,
                            "Retry did not restore the exact known checkpoint or left a stale item selection.");
                        story = session.Story.State;
                        Pass("Pause and checkpoint recovery after the wrong chase route restore every saved field and clear the item selection.");
                        Click(root, "M7_RUSH_PAST");
                        Click(root, "M7_TRY_AGAIN");
                        Require(!session.IsVisible(Array.Find(session.CurrentRoom.hotspots, h => h.id == "M7_MOTHER")),
                            "Warning can replay on return.");
                        ClickInQuickTray(root, "Băng cassette (ký ức)");
                        Click(root, "M7_HOLD_MOTHER");
                        Require(Has(story, "ITEM_CASSETTE") && Has(story, "ITEM_MEMORY_KNIFE") &&
                            !story.solvedPuzzles.Contains("M7_MOTHER_HELD"), "A wrong item altered the chase or inventory.");
                        ClickInQuickTray(root, "Con dao gây án (ký ức)");
                        Click(root, "M7_HOLD_MOTHER");
                        Click(root, "M7_CROSS_THRESHOLD");
                        Require(session.Completed && session.CurrentRoom.id == "M7_MILESTONE" &&
                            Has(story, "ITEM_MEMORY_KNIFE") && story.ending == StoryEnding.None,
                            "Chapter did not finish with the knife and a neutral ending.");
                        Pass("Pursuit warns once, wrong route can retry and the knife opens the exit without being consumed.");
                        Pass("UI Toolkit pointer picking reaches key clues, puzzle, travel, practice and pursuit buttons.");
                        var store = new CheckpointStore(ui.CheckpointPath, ui.content.contentId);
                        var backup = new AdventureSession(ui.content);
                        store.LoadBackup(backup);
                        Require(backup.CurrentRoom.id == "M7_CHASE" && Has(backup.Story.State, "ITEM_MEMORY_KNIFE") &&
                            backup.Story.State.completedEvents.Contains("interaction:M7_MOTHER"), "Backup did not restore pre-chase state.");
                        ui.Show(CaseFileScreen.MainMenu);
                        Click(root, "menu-item-01");
                        Require(ui.Session.Completed && ui.Session.CurrentRoom.id == "M7_MILESTONE" &&
                            ui.Session.Story.State.clues.Contains("M7_TIMELINE_CONCLUSION"),
                            "Continue lost the final checkpoint.");
                        Pass("Continue and backup restore the expected room, inventory, evidence and apparition state.");
                        if (FullGamePlayTour.Active)
                        {
                            FullGamePlayTour.CheckHistory(ui.Session.Story.State);
                            Chapter08PlayVerification.ContinueIntegration(ui, directory, report);
                            EditorApplication.update -= Tick;
                            SessionState.SetBool(Running, false);
                            return;
                        }
                        EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new UnityEngine.SceneManagement.LoadSceneParameters());
                        break;
                    case 9:
                        if (!ShotsReady()) return;
                        if (ui.CurrentScreen != CaseFileScreen.MainMenu) return;
                        ui.UseVerificationCheckpointDirectory(directory);
                        ui.Show(CaseFileScreen.MainMenu);
                        Click(root, "menu-item-01");
                        Require(ui.Session.CurrentRoom.id == "M7_MILESTONE" && ui.Session.Completed,
                            "Reopening the scene lost the preview checkpoint.");
                        Shot("m7-milestone-hall");
                        if (SessionState.GetBool(Integrated, false))
                        {
                            SilenceAndReduce(ui, root);
                            Pass("Unity scene reload can Continue from the Chapter07 checkpoint earned in this run.");
                            Chapter08PlayVerification.ContinueIntegration(ui, directory, report);
                            EditorApplication.update -= Tick;
                            SessionState.SetBool(Running, false);
                            return;
                        }
                        ui.Show(CaseFileScreen.MainMenu);
                        Click(root, "menu-item-02");
                        Require(ui.Session.CurrentRoom.id == "M7_BEDROOM_1_PAST" &&
                            ui.Session.Story.State.world == WorldPhase.PastEnclosed &&
                            !ui.Session.Story.State.inventory.Exists(item => item.id == "ITEM_PENCIL") &&
                            !ui.Session.Story.State.clues.Contains("M7_FEVER_LOG"), "New game after Continue did not reset correctly.");
                        CampaignPlayVerification.VerifyEarlierChapterUi(ui);
                        Pass("Unity scene reload can Continue; New Game resets to the standalone Chapter07 entry.");
                        Finish(null);
                        return;
                }
                phase++;
            }
            catch (Exception exception) { Finish(exception); }
        }

        private static bool Has(StoryState story, string id) => story.inventory.Exists(item => item.id == id);

        internal static void SilenceAndReduce(CaseFileAdventureUI ui, VisualElement root)
        {
            ui.Show(CaseFileScreen.Pause);
            Click(root, "fd-horror-settings");
            root.Q<Slider>("fd-horror-volume-Master").value = 0;
            root.Q<Toggle>("fd-horror-reduced").value = true;
            ClickText(root, "Đóng");
            ui.Show(CaseFileScreen.Hud);
        }

        private static void InterruptWarning(CaseFileAdventureUI ui)
        {
            var session = ui.Session;
            var root = ui.GetComponent<UIDocument>().rootVisualElement;
            string before = session.Story.CaptureCheckpoint();
            Require(root.Q("fd-apparition-blocker") != null &&
                !session.Story.State.completedEvents.Contains("interaction:M7_MOTHER") &&
                root.Q<Label>("fd-gameplay-feedback").text.Contains("cửa nâu"),
                "Warning did not lead the apparition or consumed the event early.");
            ui.Interact("M7_RUSH_PAST");
            Require(session.Story.CaptureCheckpoint() == before, "Player could move during the warning.");
            ui.Show(CaseFileScreen.Pause);
            Click(root, "menu-item-03");
            Require(ui.CurrentScreen == CaseFileScreen.Hud && session.Story.CaptureCheckpoint() == before,
                "Loading during a warning skipped or altered the pending event.");
            interruptedWarning = true;
            Pass("The lead-in blocks input and remains pending when the checkpoint is loaded before the cue completes.");
        }

        private static void VerifySceneReferences(CaseFileAdventureUI ui)
        {
            var document = ui.GetComponent<UIDocument>();
            Require(document != null && document.panelSettings != null && ui.campaign != null && ui.chapter != null &&
                ui.mainMenu != null && ui.hud != null && ui.inventory != null && ui.journal != null &&
                ui.pause != null && ui.overrides != null, "A scene or UI reference is missing.");
            foreach (var root in ui.gameObject.scene.GetRootGameObjects())
            {
                foreach (var child in root.GetComponentsInChildren<Transform>(true))
                {
                    Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) == 0,
                        "Missing script on " + child.name);
                    Require(PrefabUtility.GetPrefabInstanceStatus(child.gameObject) != PrefabInstanceStatus.MissingAsset,
                        "Missing prefab on " + child.name);
                }
            }
            foreach (var room in ui.content.rooms)
                if (room.chapter == 7)
                    Require(room.pastBackground != null && room.pastBackground.texture != null, "Missing background for " + room.id);
            foreach (var item in ui.content.items)
                Require(item.icon != null && item.icon.texture != null, "Missing icon for " + item.id);
        }

        internal static void Examine(VisualElement root, string hotspot, string clue, int surface = 0)
        {
            Click(root, hotspot);
            Observe(root, clue, surface);
            Click(root, "fd-observation-close");
        }

        internal static void Observe(VisualElement root, string clue, int surface = 0)
        {
            Click(root, "fd-observation-surface-" + surface);
            Click(root, "fd-observe-" + clue);
            Click(root, "fd-observation-note");
        }

        internal static void Cite(VisualElement root, params string[] clueIds)
        {
            for (int index = 0; index < clueIds.Length; index++)
                Click(root, "fd-evidence-source-" + index + "-" + clueIds[index]);
        }

        private static void Dialogue(VisualElement root, string id)
        {
            Click(root, id);
            ClickText(root, "Nói tiếp ›");
            ClickText(root, "Khép lại câu chuyện");
        }

        private static void Answer(VisualElement root, params string[] ids)
        {
            foreach (var id in ids) Click(root, "fd-evidence-option-" + id);
            Click(root, "fd-evidence-submit");
        }

        private static void ClickInQuickTray(VisualElement root, string name) =>
            Submit(root.Query<Button>(className: "fd-quick").ToList().Find(button =>
                button.text == name || button.Q<Label>(className: "fd-quick-name")?.text == name), name);

        private static void Click(VisualElement root, string id) => Submit(root.Q<Button>(id), id);
        private static void ClickText(VisualElement root, string text) =>
            Submit(root.Query<Button>().ToList().Find(button => button.text == text), text);

        private static void Submit(Button button, string name)
        {
            Require(button != null && button.enabledInHierarchy, "Button is unavailable: " + name);
            using var evt = NavigationSubmitEvent.GetPooled();
            evt.target = button;
            button.SendEvent(evt);
        }

        internal static void RequirePointerTarget(VisualElement root, string id)
        {
            var button = root.Q<Button>(id);
            Require(button != null && button.worldBound.width > 0 && button.worldBound.height > 0,
                "Button has no visible bounds: " + id);
            var target = root.panel.Pick(button.worldBound.center);
            while (target != null && target != button) target = target.parent;
            Require(target == button, "Another visual element covers button: " + id);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void Pass(string value) => report.passed.Add(value);

        private static void Finish(Exception error)
        {
            EditorApplication.update -= Tick;
            SessionState.SetBool(Running, false);
            if (error != null) report.failed.Add($"Phase {phase}: {error}");
            bool integrated = SessionState.GetBool(Integrated, false);
            bool woodBoxOnly = SessionState.GetBool(WoodBoxOnly, false);
            bool lockPickOnly = SessionState.GetBool(LockPickOnly, false);
            SessionState.SetBool(Integrated, false);
            SessionState.SetBool(WoodBoxOnly, false);
            SessionState.SetBool(LockPickOnly, false);
            string file = lockPickOnly ? "lock-pick-play-checks.json" : woodBoxOnly ? "wood-box-play-checks.json" :
                integrated ? "chapter07-08-integration.json" : "chapter07-play-checks.json";
            string output = Path.Combine(directory, file);
            File.WriteAllText(output, JsonUtility.ToJson(report, true));
            Debug.Log($"CHAPTER07_PLAY_CHECKS: {report.passed.Count} passed, {report.failed.Count} failed. {output}");
            if (Application.isBatchMode) EditorApplication.Exit(report.failed.Count == 0 ? 0 : 1);
            else EditorApplication.isPlaying = false;
        }
    }
}
