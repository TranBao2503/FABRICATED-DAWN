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
    public static class LegacySceneEntryVerification
    {
        const string Flag="FabricatedDawn.LegacyEntryVerification";
        static double deadline,next;
        static string output;
        static LegacySceneEntryVerification() { EditorApplication.playModeStateChanged+=OnPlay; }
        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra đường vào scene cũ")]
        public static void Run()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi kiểm tra.");
            SessionState.SetString(Flag+".PreviousStart",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            EditorSceneManager.OpenScene(CampaignSetup.LegacyScenes+"/ChapterOne.unity");
            SessionState.SetBool(Flag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)) {
                output=Path.Combine(Path.GetTempPath(),"FabricatedDawn-LegacyEntry",Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(output);deadline=EditorApplication.timeSinceStartup+60;next=EditorApplication.timeSinceStartup+1;
                EditorApplication.update+=Tick;
            }
            if(state==PlayModeStateChange.ExitingPlayMode) {EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);}
        }
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup<next)return;
            var report=new VerificationReport{unityVersion=Application.unityVersion};
            try {
                var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                if(ui==null||ui.Session==null) {
                    if(EditorApplication.timeSinceStartup<deadline)return;
                    throw new InvalidOperationException("No game UI after legacy Play entry.");
                }
                Require(SceneManager.GetActiveScene().path==CampaignSetup.Root+"/Chapter01/Chapter01.unity","Old scene still starts in Play");
                Require(ui.campaign!=null&&ui.chapter.number==1,"Old controller or dataset still running");
                report.passed.Add("Play from legacy ChapterOne opens current Chapter01 with campaign data");
                Require(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)==SessionState.GetString(Flag+".PreviousStart",""),"Temporary scene override was not restored");
                report.passed.Add("Existing Play start-scene preference is restored");
                ui.UseVerificationCheckpointDirectory(output);ui.BeginCurrentChapter();
                var session=RushFourVerification.OrdinaryDay(ui.content);
                var travel=session.Interact("M1_DAY_BED_OUT");Require(travel.succeeded,"Could not reach the ordinary-day hall");
                ui.Session.Restore(session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                var stage=ui.GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("gameplay-view");
                Require(AssetDatabase.GetAssetPath(stage.style.backgroundImage.value.sprite)==RushFourSetup.ArtRoot+"/hall.png","HUD still displays old hall art");
                report.passed.Add("Live hallway HUD uses the approved rear view without the old window/stairwell");
                ui.TurnView();
                stage=ui.GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("gameplay-view");
                Require(AssetDatabase.GetAssetPath(stage.style.backgroundImage.value.sprite)==RushFourSetup.ArtRoot+"/hall-reverse.png","Reverse view uses old art");
                report.passed.Add("Turning uses the matching approved front view");
                foreach(var room in ui.content.rooms) {
                    var sprites=new[]{room.presentBackground,room.pastBackground,room.reverseBackground,room.changedBackground}
                        .Concat(room.backgroundStates.Select(s=>s.background));
                    Require(sprites.Where(s=>s!=null).All(s=>!AssetDatabase.GetAssetPath(s).StartsWith("Assets/FabricatedDawn/Art/ChapterOne/hall",StringComparison.Ordinal)),"An active background still refers to legacy hall art");
                }
                report.passed.Add("No active room, phase or camera view references either legacy hall image");
            } catch(Exception e) {report.failed.Add(e.Message);}
            EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);
            string path=Path.Combine(output,"legacy-entry-checks.json");File.WriteAllText(path,JsonUtility.ToJson(report,true));
            Debug.Log("LEGACY_ENTRY_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed. "+path);
            if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);else EditorApplication.isPlaying=false;
        }
        static void Require(bool condition,string message) {if(!condition)throw new InvalidOperationException(message);}
    }
}
