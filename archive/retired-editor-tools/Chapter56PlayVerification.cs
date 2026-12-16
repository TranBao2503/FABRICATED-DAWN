using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class Chapter56PlayVerification
    {
        const string Key = "FabricatedDawn.M56.Play";
        static Chapter56PlayVerification() => EditorApplication.playModeStateChanged += OnPlay;
        public static void Five() => StartTour(5, ChapterFiveSetup.ScenePath);
        public static void Six() => StartTour(6, ChapterSixSetup.ScenePath);

        static void StartTour(int chapter, string scene)
        {
            if (!Application.isBatchMode || EditorApplication.isPlaying)
                throw new InvalidOperationException("Batchmode only");
            EditorSceneManager.OpenScene(scene);
            SessionState.SetInt(Key, chapter);
            EditorApplication.isPlaying = true;
        }

        static void OnPlay(PlayModeStateChange state)
        {
            int chapter = SessionState.GetInt(Key, 0);
            if (state != PlayModeStateChange.EnteredPlayMode || chapter == 0) return;
            SessionState.EraseInt(Key);
            var tour = Run(chapter);
            int last = -1;
            EditorApplication.update += Tick;
            void Tick()
            {
                if (Time.frameCount == last) return;
                last = Time.frameCount;
                try
                {
                    if (tour.MoveNext()) return;
                    EditorApplication.update -= Tick;
                    EditorApplication.Exit(0);
                }
                catch (Exception e)
                {
                    EditorApplication.update -= Tick;
                    Debug.LogException(e);
                    EditorApplication.Exit(1);
                }
            }
        }

        static System.Collections.IEnumerator Run(int chapter)
        {
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            var directory = Path.Combine(Path.GetTempPath(), "FabricatedDawn-M56", Guid.NewGuid().ToString("N"));
            ui.UseVerificationCheckpointDirectory(directory);
            var root = ui.GetComponent<UIDocument>().rootVisualElement;
            void Click(string id)
            {
                var button = root.Q<Button>(id);
                if (button == null || !button.enabledInHierarchy) throw new Exception("Unavailable " + id);
                using var evt = NavigationSubmitEvent.GetPooled();
                evt.target = button;
                button.SendEvent(evt);
            }

            int saves = 0;
            void Step(string id, bool checkpoint = false)
            {
                var before = ui.Session.Story.CaptureCheckpoint();
                Click(id);
                string after = ui.Session.Story.CaptureCheckpoint();
                if (before == after) throw new Exception("No progress at " + id);
                ui.Show(CaseFileScreen.Hud); // dismiss evidence cards
                if (!checkpoint) return;
                if (Path.GetDirectoryName(ui.CheckpointPath) != directory || !File.Exists(ui.CheckpointPath))
                    throw new Exception("Missing isolated save at " + id);
                ui.BeginCurrentChapter();
                ui.Show(CaseFileScreen.MainMenu);
                Click("menu-item-01");
                if (ui.CurrentScreen != CaseFileScreen.Hud || ui.Session.Story.CaptureCheckpoint() != after)
                    throw new Exception("Continue mismatch at " + id);
                saves++;
                Debug.Log("M56_CONTINUE " + id + " " + ui.Session.CurrentRoom.id);
            }

            ui.Show(CaseFileScreen.MainMenu);
            Click("menu-item-02");
            var captures = Path.GetFullPath("../Reports/M56/Unity");
            Directory.CreateDirectory(captures);
            var panel = ui.GetComponent<UIDocument>().panelSettings;
            var original = panel.targetTexture;
            RenderTexture target = null;
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                target = new RenderTexture(1280, 720, 24);
                target.Create();
                panel.targetTexture = target;
            }
            yield return null;
            yield return null;
            void Capture(string tag)
            {
                var bg = ui.Session.BackgroundForView();
                if (bg == null || bg != ui.Session.CurrentRoom.pastBackground)
                    throw new Exception("Invalid preview background " + tag);
                Debug.Log("M56_ART " + tag + " " + AssetDatabase.GetAssetPath(bg));
                if (!target) return;
                var prev = RenderTexture.active;
                var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                try
                {
                    RenderTexture.active = target;
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0, false);
                    File.WriteAllBytes(Path.Combine(captures, tag + ".png"), image.EncodeToPNG());
                }
                finally
                {
                    RenderTexture.active = prev;
                    UnityEngine.Object.Destroy(image);
                }
            }
            if (chapter == 5)
            {
                yield return null;
                yield return null;
                Capture("M5_PICK_SHARD_1");
                yield return null;
                Step("M5_PICK_SHARD_1");
                Step("M5_PICK_SHARD_2");
                Step("M5_PICK_SHARD_3");
                Step("M5_MERGE_SHARDS");
                Step("M5_TO_CHILD_ROOM");
                yield return null;
                yield return null;
                Capture("M5_PICK_TOY_KEY");
                yield return null;
                Step("M5_PICK_TOY_KEY");
                if (!ui.Session.SelectItem("M5_TOY_KEY")) throw new Exception("Missing key");
                Step("M5_OPEN_TOY_BOX");
                yield return null;
                yield return null;
                Capture("M5_CHOICE_LEAVE");
                yield return null;
                Step("M5_CHOICE_LEAVE", true);
                Step("M5_CHILD_BACK");
                Step("M5_TO_STUDY");
                yield return null;
                yield return null;
                Capture("M5_CHECK_CALENDAR");
                yield return null;
                Step("M5_CHECK_CALENDAR");
                Step("M5_CHECK_OLD_PHOTO");
                Step("M5_UNLOCK_DRAWER", true);
                yield return null;
                yield return null;
                Capture("M5_TAKE_LETTER");
                yield return null;
                Step("M5_TAKE_LETTER");
                Step("M5_TAKE_CASSETTE");
                Step("M5_READ_HUSBAND_SECRET", true);
                Step("M5_HIDE_AND_FLEE", true);
                Step("M5_CHASE_TO_SHRINE");
                yield return null;
                yield return null;
                Capture("M5_EXAMINE_CLUES_IN_SHRINE");
                yield return null;
                Step("M5_EXAMINE_CLUES_IN_SHRINE");
                Step("M5_TO_M6_DREAM", true);
            }
            if (ui.Session.CurrentRoom.id != "M6_DREAM_SHRINE") throw new Exception("Dream missing");
            yield return null;
            yield return null;
            Capture("M6_MAP_WALL");
            yield return null;
            Step("M6_MAP_WALL", true);
            Step("M6_SHRINE_BREACH", true);
            Step("M6_DODGE_FIRST_STRIKE", true);
            yield return null;
            yield return null;
            Capture("M6_LEAVE_SHRINE_TO_M7_TARGET");
            yield return null;
            Step("M6_LEAVE_SHRINE_TO_M7_TARGET");
            if (ui.Session.CurrentRoom.id != "M6_HALL_TO_M7") throw new Exception("Hall missing");
            yield return null;
            yield return null;
            Capture("M6_HALL");
            yield return null;
            yield return null;
            if (target)
            {
                panel.targetTexture = original;
                target.Release();
                UnityEngine.Object.Destroy(target);
            }
            var backup = new AdventureSession(ui.content);
            new CheckpointStore(ui.CheckpointPath, ui.content.contentId).LoadBackup(backup);
            var puzzles = backup.Story.State.solvedPuzzles;
            if (!puzzles.Contains("M6_BREACH_OCCURRED") || puzzles.Contains("M6_BREACH_ESCAPED"))
                throw new Exception("Wrong backup state");
            Debug.Log($"M56_PASS chapter={chapter} continue={saves} backup=OK {ui.CheckpointPath}");
        }
    }
}