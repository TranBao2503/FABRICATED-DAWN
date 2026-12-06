using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class ProductionFixPlayVerification
    {
        const string Flag="FabricatedDawn.ProductionFixPlay";
        static int phase,lastFrame;static double next,deadline;
        static string output,heardCheckpoint;static bool oldRunInBackground;
        static PlayReport report;
        [Serializable] public sealed class PlayReport {
            public string output;public List<string> passed=new List<string>(),failed=new List<string>(),screenshots=new List<string>();
        }
        static ProductionFixPlayVerification(){EditorApplication.playModeStateChanged+=OnPlay;}
        [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra sửa lỗi trong Play")]
        public static void Run(){
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi kiểm tra.");
            EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);SessionState.SetBool(Flag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange mode){
            if(mode==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)){
                output=Path.Combine(Path.GetTempPath(),"FabricatedDawn-FiveFixesPlay",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(output);
                report=new PlayReport{output=output};phase=0;lastFrame=-1;deadline=EditorApplication.timeSinceStartup+180;next=EditorApplication.timeSinceStartup+2;
                oldRunInBackground=Application.runInBackground;Application.runInBackground=true;
                EditorApplication.ExecuteMenuItem("Window/General/Game");var view=EditorWindow.focusedWindow;
                if(view!=null&&view.GetType().Name=="GameView"){view.position=new Rect(30,30,1456,900);view.Repaint();}
                EditorApplication.update+=Tick;
            }
            if(mode==PlayModeStateChange.ExitingPlayMode&&SessionState.GetBool(Flag,false)){
                Application.runInBackground=oldRunInBackground;EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);
            }
        }
        static void Tick(){
            if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Timed out at phase "+phase));return;}
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<next)return;
            lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+.65;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();if(ui==null||ui.Session==null)return;
            var root=ui.GetComponent<UIDocument>().rootVisualElement;
            try{
                switch(phase){
                    case 0:
                        ui.UseVerificationCheckpointDirectory(Path.Combine(output,"checkpoints"));Click(root,"menu-item-02");Click(root,"RUSH_INTRO_NEXT");break;
                    case 1:
                        if(ui.chapter.number!=1)return;
                        ui.Session.Restore(ProductionFixes.Ready(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        Require(root.Q<Button>("M1_TO_M2")==null,"Next action appears before the story is heard");Shot("01-before-evening-conversation");break;
                    case 2:
                        Click(root,"M1_END_GROUP");Require(ui.Session.ActiveDialogue!=null,"Conversation did not open");Shot("02-evening-dialogue");break;
                    case 3:
                        if(ui.Session.ActiveDialogue!=null){LastCard(root);return;}
                        break;
                    case 4:
                        Require(ui.Session.Story.State.completedEvents.Contains(ProductionFixes.EveningEvent),"Dialogue completion event missing");
                        Require(root.Q<Button>("M1_TO_M2")?.text=="Chơi Vỗ Vai Ma ›","Visible next-step button is missing");Pick(root,"M1_TO_M2");
                        Require(root.Q<Label>("objective-title").text.Contains("Chọn Chơi"),"Objective still tells player to listen after completion");
                        Require(!root.Q<Label>(className:"fd-feedback").text.Contains("vẫn tiếp tục"),"Feedback still claims conversation continues");
                        heardCheckpoint=ui.Session.Story.CaptureCheckpoint();Passed("Finishing all dialogue lines reveals a visible, clickable next action and updates guidance");Shot("03-evening-conversation-finished");break;
                    case 5:
                        ui.Session.Restore(heardCheckpoint);ui.Show(CaseFileScreen.Hud);Shot("04-next-action-after-restore");break;
                    case 6:
                        Pick(root,"M1_TO_M2");Click(root,"M1_TO_M2");Passed("Already-heard checkpoint keeps the next action accessible");break;
                    case 7:
                        if(ui.chapter.number!=2)return;
                        Require(ui.Session.CurrentRoom.id=="DEMO_LIVING","Evening action did not enter Chapter 2");
                        Require(ui.CheckpointPath.StartsWith(output,StringComparison.OrdinalIgnoreCase),"Chapter transition escaped the isolated save directory");
                        Passed("The visible action changes to the actual Chapter 2 scene");
                        ui.Session.Restore(RushFourVerification.Morning(ui.content,false).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 8:
                        var stage=root.Q("gameplay-view");var actor=stage.Query<StickFigureElement>().ToList().Single();
                        float feet=actor.worldBound.yMin+actor.worldBound.height*.9f;
                        Require(feet>=stage.worldBound.yMin+stage.worldBound.height*.82f&&feet<=stage.worldBound.yMin+stage.worldBound.height*.88f,"Manager still floats above the floor");
                        Pick(root,"RUSH_MANAGER");ReadableNarration(root);Passed("Manager feet/click target lie on the floor and shrine narration has contrast");Shot("05-manager-on-floor");break;
                    case 9:
                        ui.Session.Restore(RushFourVerification.Loop(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 10:
                        if(ui.chapter.number!=4)return;
                        Require(root.Q<Label>(className:"fd-door-plaque")?.text=="203","Rear door number is missing");Pick(root,"fd-turn-view");Shot("06-loop-203-front");break;
                    case 11:
                        Click(root,"fd-turn-view");Require(root.Q(className:"fd-door-plaque")==null,"203 plaque floats in the reverse view");
                        Require(root.Q<Button>("fd-turn-view")!=null,"Turn button disappeared");Passed("203 belongs only to the rear-door camera");Shot("07-loop-203-reverse");break;
                    case 12:
                        var b=RushFourVerification.Loop(ui.content);b.Story.State.roomId="M4_LOOP_B";
                        foreach(var h in b.CurrentRoom.hotspots.Where(h=>h.apparitionSeconds>0))b.Story.CompleteEvent("interaction:"+h.id);
                        ui.Session.Restore(b.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 13:
                        Require(root.Q<Label>(className:"fd-door-plaque")?.text=="302","302 rear-door number missing");Click(root,"fd-turn-view");
                        Require(root.Q(className:"fd-door-plaque")==null,"302 plaque floats in reverse view");Passed("302 also disappears when looking away from its door");Shot("08-loop-302-reverse");break;
                    case 14:
                        ui.Session.Restore(RushFourVerification.Side(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        Require(AssetDatabase.GetAssetPath(ui.Session.BackgroundForView())==ProductionFixes.LockedArt,"Door is open before unlocking");Shot("09-side-door-locked");break;
                    case 15:
                        Pick(root,"M4_UNLOCK");Require(root.Q<Button>("M4_UNLOCK").text=="","Lock is still a floating text panel");
                        Require(root.Q<Button>("M4_UNLOCK").resolvedStyle.backgroundColor.a<.05f,"Lock hotspot is an opaque panel");
                        ui.Session.SelectItem("RUSH_SIDEKEY");Click(root,"M4_UNLOCK");
                        Require(AssetDatabase.GetAssetPath(ui.Session.BackgroundForView())==ProductionFixes.UnlockedArt,"Unlocking did not withdraw the painted bolt");
                        Passed("Clicking the actual lock with the key changes to the retracted-bolt image");Shot("10-side-door-unlocked");break;
                    case 16:
                        ui.Session.Restore(ui.Session.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        Require(root.Q<Button>("M4_UNLOCK")==null&&root.Q<Button>("M4_OPEN_DOOR")!=null,"Restored door exposes incorrect interaction");
                        Require(AssetDatabase.GetAssetPath(ui.Session.BackgroundForView())==ProductionFixes.UnlockedArt,"Restore lost door state");
                        Shot("11-side-door-restored");break;
                    case 17:
                        Pick(root,"M4_OPEN_DOOR");Click(root,"M4_OPEN_DOOR");
                        Require(ui.Session.Story.State.world==WorldPhase.PastEnclosed&&ui.Session.Story.State.completedEvents.Count(e=>e=="M4_DOOR_OPENED")==1,"Opening door did not change the whole house once");
                        Passed("Restored unlocked door can be opened and enters the enclosed world once");Shot("12-door-world-transition");break;
                    case 18:
                        LastCard(root);ui.Session.Restore(ProductionFixes.Complete(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
                    case 19:
                        ReadableNarration(root);Require(ui.Session.Completed,"Wrong final milestone state");Passed("Chapter 4 milestone narration is readable on a dark backing");Shot("13-milestone-readable");break;
                    default:
                        if(report.screenshots.Any(path=>!File.Exists(path)))return;
                        Finish(null);return;
                }
                phase++;
            }catch(Exception e){Finish(e);}
        }
        static void ReadableNarration(VisualElement root){
            var text=root.Q<Label>(className:"fd-scene-narration");Require(text!=null,"Narration backing class missing");
            Require(text.resolvedStyle.backgroundColor.a>.8f&&text.resolvedStyle.color.r>.85f,"Narration contrast not applied");
            Require(text.worldBound.xMin>=root.worldBound.xMin-1&&text.worldBound.xMax<=root.worldBound.xMax+1&&text.worldBound.yMax<=root.worldBound.yMax+1,"Narration leaves the screen");
        }
        static void Pick(VisualElement root,string id){
            var target=root.Q<Button>(id);Require(target!=null,"Missing button "+id);
            var picked=root.panel.Pick(target.worldBound.center);while(picked!=null&&picked!=target)picked=picked.parent;
            Require(picked==target,"Button is covered or not laid out: "+id);
        }
        static void Click(VisualElement root,string id){var button=root.Q<Button>(id);Require(button!=null,"Missing button "+id);Submit(button);}
        static void LastCard(VisualElement root){var button=root.Q(className:"fd-card")?.Query<Button>().ToList().LastOrDefault();Require(button!=null,"Conversation/transition card missing");Submit(button);}
        static void Submit(Button button){using(var e=NavigationSubmitEvent.GetPooled()){e.target=button;button.SendEvent(e);}}
        static void Shot(string name){var path=Path.Combine(output,name+".png");ScreenCapture.CaptureScreenshot(path);report.screenshots.Add(path);}
        static void Passed(string message){report.passed.Add(message);}
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        static void Finish(Exception error){
            EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);Application.runInBackground=oldRunInBackground;
            if(error!=null)report.failed.Add("Phase "+phase+": "+error.Message);
            File.WriteAllText(Path.Combine(output,"play-checks.json"),JsonUtility.ToJson(report,true));
            Debug.Log("FIVE_FIXES_PLAY_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed. "+output);
            if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);else EditorApplication.isPlaying=false;
        }
    }
}
