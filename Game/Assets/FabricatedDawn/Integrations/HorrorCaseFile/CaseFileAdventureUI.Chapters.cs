using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FabricatedDawn.CaseFile
{
    public sealed partial class CaseFileAdventureUI
    {
        public AdventureCampaignDefinition campaign;
        public AdventureChapterDefinition chapter;
#if UNITY_EDITOR
        [Tooltip("Direct chapter play in the Editor uses its own checkpoint directory.")]
        public bool standaloneChapterPreview;
#endif
        private AdventureDefinition runtimeContent;
        private bool chapterLoading;
        private bool chapterPreview;
        private AudioClip chapterArrivalCue;
        private static ChapterTransfer pendingChapter;
        public string CheckpointPath => saves?.FilePath;

        private sealed class ChapterTransfer
        {
            public string contentId, roomId, checkpoint, selectedItem, feedback, checkpointPath;
            public AudioClip arrivalCue;
#if UNITY_EDITOR
            public bool standalone;
            public System.Collections.Generic.Dictionary<string, float> isolatedHorrorSettings;
#endif
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetChapterTransfer() => pendingChapter = null;

        private void InitializeChapterContent()
        {
            if (campaign == null) return;
            if (chapter == null || Array.IndexOf(campaign.chapters, chapter) < 0)
                throw new InvalidOperationException("Scene has no chapter belonging to its game campaign.");
#if UNITY_EDITOR
            chapterPreview = chapter.number > 0 && pendingChapter == null;
            standaloneChapterPreview = pendingChapter?.standalone ?? chapterPreview;
#endif
            runtimeContent = campaign.CreateContent();
            content = runtimeContent;
        }

        private bool ResumeChapterTransfer()
        {
            if (campaign == null || pendingChapter == null) return false;
            var transfer = pendingChapter;
            pendingChapter = null;
            if (transfer.contentId != content.contentId || campaign.ChapterForRoom(transfer.roomId) != chapter)
                throw new InvalidOperationException("Chapter transition does not match the destination scene.");
            session.Restore(transfer.checkpoint);
            saves = new CheckpointStore(transfer.checkpointPath, content.contentId);
            if (!string.IsNullOrEmpty(transfer.selectedItem)) session.SelectItem(transfer.selectedItem);
            feedback = transfer.feedback;
#if UNITY_EDITOR
            isolatedHorrorSettings = transfer.isolatedHorrorSettings;
#endif
            PlayChapterCue(transfer.arrivalCue);
            return true;
        }

        public void BeginCurrentChapter()
        {
            session = new AdventureSession(content);
#if UNITY_EDITOR
            // Opening a chapter directly in the Editor is a preview, not a chapter-select feature in the game.
            if (chapterPreview || standaloneChapterPreview)
                session.Restore(chapter.editorPreviewCheckpoint);
#endif
            session.Horror.Enter(null);
            feedback = session.CurrentRoom.chapter is 7 or 8 && !string.IsNullOrWhiteSpace(session.CurrentRoom.description)
                ? session.CurrentRoom.description : "Bắt đầu hành trình của Nam.";
            Show(CaseFileScreen.Hud);
        }

#if UNITY_EDITOR
        private void RestoreEarlierPreviewNotesAndItems()
        {
            var state = session.Story.State;
            if (!standaloneChapterPreview || campaign == null || state.chapter is not (7 or 8) ||
                state.completedEvents.Contains("interaction:M6_TO_M7") ||
                state.completedEvents.Contains("pickup:M1_AMULET")) return;

            // Older standalone saves started with the investigation and had no history from M1–6.
            var chapterSeven = Array.Find(campaign.chapters, entry => entry.number == 7);
            var earlier = CheckpointCodec.Restore(chapterSeven.editorPreviewCheckpoint);
            var items = earlier.inventory.FindAll(item =>
                (state.world == WorldPhase.PastEnclosed || !item.pastOnly) &&
                !state.inventory.Exists(current => current.id == item.id) &&
                !state.completedEvents.Contains("pickup:" + item.id));
            state.inventory.InsertRange(0, items);
            foreach (var item in items) session.Story.CompleteEvent("pickup:" + item.id);
            state.clues.InsertRange(0, earlier.clues.FindAll(id => !state.clues.Contains(id)));
        }
#endif

        private void RestartGame()
        {
#if UNITY_EDITOR
            if (standaloneChapterPreview)
            {
                BeginCurrentChapter();
                return;
            }
#endif
            chapterPreview = false;
            session = new AdventureSession(content);
            feedback = "Bắt đầu hành trình của Nam.";
            Show(CaseFileScreen.Hud);
        }

        private void LateUpdate()
        {
            if (campaign == null || session == null || chapterLoading ||
                (CurrentScreen != CaseFileScreen.Hud && CurrentScreen != CaseFileScreen.Ending)) return;
            var destination = campaign.ChapterForRoom(session.CurrentRoom.id);
            if (destination == null) throw new InvalidOperationException("Current room has no chapter scene.");
            if (destination == chapter) return;
            pendingChapter = new ChapterTransfer {
                contentId = content.contentId, roomId = session.CurrentRoom.id,
                checkpoint = session.CaptureCheckpoint(), selectedItem = session.SelectedItemId,
                feedback = feedback, checkpointPath = saves.FilePath, arrivalCue = chapterArrivalCue
            };
#if UNITY_EDITOR
            pendingChapter.standalone = standaloneChapterPreview;
            pendingChapter.isolatedHorrorSettings = isolatedHorrorSettings;
#endif
            chapterLoading = true;
            try
            {
#if UNITY_EDITOR
                if (standaloneChapterPreview)
                    UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(destination.scenePath,
                        new LoadSceneParameters(LoadSceneMode.Single));
                else
#endif
                    SceneManager.LoadSceneAsync(destination.scenePath, LoadSceneMode.Single);
            }
            catch { chapterLoading = false; pendingChapter = null; throw; }
        }

        private void OnDestroy()
        {
            if (runtimeContent != null) Destroy(runtimeContent);
        }
    }
}
