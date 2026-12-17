using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class CampaignPlayVerification
    {
        const string Flag="FabricatedDawn.CampaignPlayChecks";
        static int phase,lastFrame;
        static double deadline,next;
        static string directory,pastCheckpoint;
        static VerificationReport report;
        static CampaignPlayVerification() { EditorApplication.playModeStateChanged+=OnPlay; }
        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra chuyển chapter trong Play")]
        public static void Run() {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi kiểm tra.");
            EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);
            SessionState.SetBool(Flag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange state) {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)) {
                report=new VerificationReport{unityVersion=Application.unityVersion};phase=0;lastFrame=-1;
                directory=Path.Combine(Path.GetTempPath(),"FabricatedDawn-ChapterPlay",Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(directory);SessionState.SetString(Flag+".Output",directory);
                deadline=EditorApplication.timeSinceStartup+180;next=0;
                Application.runInBackground=true;EditorApplication.update+=Tick;
            }
            if(state==PlayModeStateChange.ExitingPlayMode) { EditorApplication.update-=Tick;SessionState.SetBool(Flag,false); }
        }
        static void Tick() {
            if(EditorApplication.timeSinceStartup>deadline) { Finish(new Exception("Timed out at phase "+phase));return; }
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<next)return;
            lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+.35;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if(ui==null||ui.Session==null)return;
            try {
                switch(phase) {
                    case 0:
                        if(ui.chapter.number!=0)return;
                        Require(ui.CurrentScreen==CaseFileScreen.MainMenu,"Opening menu missing");
                        ui.UseVerificationCheckpointDirectory(directory);
                        if(!ui.GetComponents<AudioSource>().Any(source=>source.clip==ui.content.menuMusic && source.isPlaying && source.volume>0))return;
                        Passed("Main Menu plays the campaign soundtrack with isolated default audio settings");
                        Click(ui,"menu-item-02");
                        Require(ui.Session.CurrentRoom.id=="RUSH_INTRO","Game did not begin with existing opening");
                        Passed("Opening scene starts with the unchanged introduction");ui.Interact("RUSH_INTRO_NEXT");break;
                    case 1:
                        if(ui.chapter.number!=1)return;
                        Entry(ui,1);Require(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("M1_DAY_KEY_PICK")!=null,"Chapter 1 hotspot missing");
                        Require(ui.GetComponents<AudioSource>().Any(source=>!source.loop && source.isPlaying && source.volume>0),
                            "The Opening transition sound did not reach Chapter 1.");
                        Passed("Opening transition cue plays in Chapter 1 after the scene switch");
                        Passed("Opening → Chapter 1 preserves state and renders the existing interaction");
                        var second=RushFourVerification.AtEvening(ui.content);Act(second,"M1_NEXT_EVENING");Talk(second,"M1_END_GROUP");
                        ui.Session.Restore(second.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("M1_TO_M2");break;
                    case 2:
                        if(ui.chapter.number!=2)return;
                        Entry(ui,2);Passed("Chapter 1 → Chapter 2 preserves inventory, clues, events and checkpoint directory");
                        ui.Session.Restore(RushFourVerification.Morning(ui.content,false).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("RUSH_TO_M3");break;
                    case 3:
                        if(ui.chapter.number!=3)return;
                        Entry(ui,3);Passed("Chapter 2 → Chapter 3 preserves full story progress");
                        ui.Session.Restore(RushFourVerification.Loop(ui.content,false).Story.CaptureCheckpoint());ui.Session.SelectItem("RUSH_SIDEKEY");
                        ui.Show(CaseFileScreen.Hud);ui.Interact("M3_LEAVE");break;
                    case 4:
                        if(ui.chapter.number!=4)return;
                        Entry(ui,4);Require(ui.Session.SelectedItemId==null,"Chapter transition changed the existing travel selection rule");
                        Passed("Chapter 3 → Chapter 4 preserves progress and the existing travel selection rule");
                        ui.Session.Restore(RushFourVerification.Side(ui.content).Story.CaptureCheckpoint());ui.Session.SelectItem("RUSH_SIDEKEY");
                        ui.Show(CaseFileScreen.Hud);ui.Interact("M4_UNLOCK");ui.Interact("M4_OPEN_DOOR");break;
                    case 5:
                        Require(ui.chapter.number==4&&ui.Session.Story.State.world==WorldPhase.PastEnclosed,"Enclosed world lost or wrong scene");
                        pastCheckpoint=ui.Session.Story.CaptureCheckpoint();Passed("Existing Chapter 4 door transition retains the enclosed world");
                        var store=new CheckpointStore(ui.CheckpointPath,ui.content.contentId);
                        store.Save(CampaignSetup.EntryStates(ui.content)[2]);ui.Show(CaseFileScreen.MainMenu);Click(ui,"menu-item-01");break;
                    case 6:
                        if(ui.chapter.number!=2)return;
                        Entry(ui,2);Passed("Continue from another chapter loads its correct scene and full checkpoint");
                        ui.Show(CaseFileScreen.Pause);
                        var backup=ui.GetComponent<UIDocument>().rootVisualElement.Query<Button>().ToList().Find(b=>b.text=="Tải bản dự phòng");
                        Require(backup!=null,"Backup action missing");Submit(backup);break;
                    case 7:
                        if(ui.chapter.number!=4)return;
                        Require(ui.Session.Story.CaptureCheckpoint()==pastCheckpoint,"Backup checkpoint changed");
                        Require(Time.timeScale==1,"Pause leaked across scenes");Passed("Backup restore returns to Chapter 4 with its previous world and progress");
                        ui.Show(CaseFileScreen.MainMenu);Click(ui,"menu-item-02");break;
                    case 8:
                        if(ui.chapter.number!=0||ui.CurrentScreen!=CaseFileScreen.Hud)return;
                        Require(ui.Session.CurrentRoom.id=="RUSH_INTRO"&&ui.Session.Story.State.world==WorldPhase.Present,"New game from a later chapter did not reset to Opening");
                        Passed("New game after cross-chapter Continue resets to Opening, not an Editor preview");
                        SceneManager.LoadSceneAsync(ui.campaign.chapters[3].scenePath);break;
                    case 9:
                        if(ui.chapter.number!=3||ui.CurrentScreen!=CaseFileScreen.MainMenu)return;
                        ui.UseVerificationCheckpointDirectory(directory);Click(ui,"menu-item-02");Entry(ui,3);
                        Passed("Opening Chapter 3 directly in the Editor previews its earned entry state");
                        SceneManager.LoadSceneAsync(ui.campaign.chapters[0].scenePath);break;
                    case 10:
                        if(ui.chapter.number!=0||ui.CurrentScreen!=CaseFileScreen.MainMenu)return;
                        ui.UseVerificationCheckpointDirectory(directory);Click(ui,"menu-item-02");
                        Require(ui.Session.CurrentRoom.id=="RUSH_INTRO"&&ui.Session.Story.State.world==WorldPhase.Present,"New game retained previous progress");
                        Passed("New game returns to Opening without leaking the previous chapter state");
                        SceneManager.LoadSceneAsync(ui.campaign.chapters[1].scenePath);break;
                    default:
                        int chapterNumber=phase-10;
                        if(ui.chapter.number!=chapterNumber||ui.CurrentScreen!=CaseFileScreen.MainMenu)return;
                        VerifyIndependentChapter(ui, chapterNumber);
                        if(chapterNumber==8){Finish(null);return;}
                        SceneManager.LoadSceneAsync(ui.campaign.chapters[chapterNumber+1].scenePath);break;
                }
                phase++;
            } catch(Exception ex) { Finish(ex); }
        }
        static void VerifyIndependentChapter(CaseFileAdventureUI ui, int chapterNumber) {
            var previewDirectory=Path.Combine(Application.persistentDataPath,"ChapterPreviews","Chapter"+chapterNumber.ToString("00"));
            Require(ui.standaloneChapterPreview && string.Equals(Path.GetFullPath(Path.GetDirectoryName(ui.CheckpointPath)),
                Path.GetFullPath(previewDirectory), StringComparison.OrdinalIgnoreCase),
                "Direct Play would use the campaign checkpoint: " + ui.CheckpointPath);
            ui.UseVerificationCheckpointDirectory(Path.Combine(directory,"Chapter"+chapterNumber.ToString("00")));
            Click(ui,"menu-item-02");
            Require(ui.CurrentScreen==CaseFileScreen.Hud && ui.Session.CurrentRoom.id==ui.chapter.entryRoomId,"Preview failed to start at its chapter entry");
            var expected=new AdventureSession(ui.content);
            expected.Restore(ui.chapter.editorPreviewCheckpoint);
            expected.Horror.Enter(null);
            Require(expected.Story.CaptureCheckpoint()==ui.Session.Story.CaptureCheckpoint(),"Preview state changed");
            Require(ui.Session.BackgroundForView()!=null && ui.Session.CurrentRoom.hotspots.Length>0,"Preview room is missing art or interactions");
            foreach(var root in ui.gameObject.scene.GetRootGameObjects())
                foreach(var component in root.GetComponentsInChildren<Transform>(true))
                    Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(component.gameObject)==0,"Missing script: "+component.name);
            if (chapterNumber is 7 or 8) VerifyEarlierChapterUi(ui);
            Passed("Direct Play Chapter "+chapterNumber+": correct checkpoint, scene art, controls and isolated save");
            if (chapterNumber == 8) VerifyOlderFinalePreview(ui);
        }
        static void VerifyOlderFinalePreview(CaseFileAdventureUI ui) {
            var earlier = CheckpointCodec.Restore(ui.campaign.chapters[7].editorPreviewCheckpoint);
            var older = CheckpointCodec.Restore(ui.chapter.editorPreviewCheckpoint);
            older.inventory.RemoveAll(item => earlier.inventory.Exists(oldItem => oldItem.id == item.id));
            older.clues.RemoveAll(earlier.clues.Contains);
            older.solvedPuzzles.RemoveAll(earlier.solvedPuzzles.Contains);
            older.completedEvents.RemoveAll(earlier.completedEvents.Contains);
            older.choices.Clear();
            var oldSession = new AdventureSession(ui.content);
            oldSession.Restore(CheckpointCodec.Capture(older));
            new CheckpointStore(ui.CheckpointPath, ui.content.contentId).Save(oldSession);

            ui.Show(CaseFileScreen.MainMenu);
            Click(ui, "menu-item-01");
            VerifyEarlierChapterUi(ui);
            var loaded = ui.Session.Story.State;
            var saved = oldSession.Story.State;
            Require(loaded.roomId == saved.roomId && loaded.choices.SequenceEqual(saved.choices) &&
                loaded.solvedPuzzles.SequenceEqual(saved.solvedPuzzles) &&
                loaded.inventory.Exists(item => item.id == "ITEM_MEMORY_KNIFE") &&
                loaded.clues.Contains("M7_TIMELINE_CONCLUSION"),
                "Loading an older preview changed its investigation or choices.");
            Passed("Continue from an older Chapter 8 preview restores earlier notes and items while retaining the investigation.");
        }
        internal static void VerifyEarlierChapterUi(CaseFileAdventureUI ui) {
            var root = ui.GetComponent<UIDocument>().rootVisualElement;
            ui.Show(CaseFileScreen.Inventory);
            Require(root.Q<Button>("fd-item-M1_KEY") != null && root.Q<Button>("fd-item-M5_CASSETTE") != null,
                "The inventory omits items acquired in earlier chapters.");
            ui.Show(CaseFileScreen.Journal);
            const string clueId = "M6_BREACH_CLUE";
            Require(root.Q<Button>("fd-clue-M1_ROUTE_CLUE") != null && root.Q<Button>("fd-clue-" + clueId) != null,
                "The journal omits notes from earlier chapters.");
            Click(ui, "fd-clue-" + clueId);
            Require(root.Q<Label>("page-title-1")?.text == ui.content.Clue(clueId).title,
                "The earlier note cannot be opened.");
            ui.Show(CaseFileScreen.Hud);
        }
        static void Entry(CaseFileAdventureUI ui,int chapter) {
            Require(ui.CurrentScreen==CaseFileScreen.Hud,"Scene did not resume its HUD");
            Require(ui.Session.Story.CaptureCheckpoint()==CampaignSetup.EntryStates(ui.content)[chapter].Story.CaptureCheckpoint(),"State differs after chapter "+chapter);
            Require(Path.GetDirectoryName(ui.CheckpointPath)==directory,"Scene transition escaped verification save directory");
        }
        static void Click(CaseFileAdventureUI ui,string id) {
            var button=ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>(id);Require(button!=null,"Missing button: "+id);Submit(button);
        }
        static void Submit(Button button) { using(var evt=NavigationSubmitEvent.GetPooled()) {evt.target=button;button.SendEvent(evt);} }
        static void Act(AdventureSession s,string id) { var r=s.Interact(id);Require(r.succeeded,id+": "+r.message); }
        static void Talk(AdventureSession s,string id) {Act(s,id);while(s.ActiveDialogue!=null)s.AdvanceDialogue();}
        static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
        static void Passed(string text) {report.passed.Add(text);}
        static void Finish(Exception error) {
            EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);
            if(error!=null)report.failed.Add("Phase "+phase+": "+error.Message);
            string path=Path.Combine(directory,"chapter-play-checks.json");File.WriteAllText(path,JsonUtility.ToJson(report,true));
            Debug.Log("GAME_CHAPTER_PLAY_CHECKS: "+report.passed.Count+" passed, "+report.failed.Count+" failed. "+path);
            if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);
            else EditorApplication.isPlaying=false;
        }
    }
}
