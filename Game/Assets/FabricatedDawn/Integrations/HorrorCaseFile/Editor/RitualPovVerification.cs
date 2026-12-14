using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile.Editor
{
    [InitializeOnLoad]
    public static class RitualPovVerification
    {
        const string Flag="FabricatedDawn.RitualPov",PreviewFlag=Flag+".Preview";
        static string Output=>SessionState.GetString(Flag+".Output",Path.Combine(Path.GetTempPath(),"FabricatedDawn-RitualPov"));
        [Serializable] class Report {public string unityVersion;public List<string> passed=new List<string>(),failed=new List<string>();public bool cameraUnchanged;public int meshRenderers;}
        static Report report;static int phase,lastFrame,meshCount;static double next,deadline;
        static Vector2 pan;static float elapsed;static string cameras,checkpoint,fifthCheckpoint,declinedCheckpoint;
        static bool previousBackground,previewCapture;
        static Dictionary<string,string> saves;
        static RitualPovVerification(){EditorApplication.playModeStateChanged+=OnPlay;}
        [MenuItem("Tools/Fabricated Dawn/Game/Verify 2D ritual POV")]
        public static void Run()=>RunAt(Path.Combine(Path.GetTempPath(),"FabricatedDawn-RitualPov"));
        public static void RunAt(string directory){Begin(directory,false);}
        public static void PreviewAt(string directory){SessionState.SetInt(Flag+".PreviewRound",1);Begin(directory,true);}
        public static void PreviewGhostAt(string directory){SessionState.SetInt(Flag+".PreviewRound",4);Begin(directory,true);}
        static void Begin(string directory,bool preview)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before POV verification.");
            SessionState.SetString(Flag+".Output",directory);Directory.CreateDirectory(directory);
            var campaign=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            EditorSceneManager.OpenScene(campaign.chapters.Single(c=>c.number==2).scenePath);
            SessionState.SetBool(preview?PreviewFlag:Flag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&(SessionState.GetBool(Flag,false)||SessionState.GetBool(PreviewFlag,false))){
                previousBackground=Application.runInBackground;Application.runInBackground=true;
                EditorApplication.ExecuteMenuItem("Window/General/Game");
                phase=0;lastFrame=-1;next=EditorApplication.timeSinceStartup+.5;deadline=EditorApplication.timeSinceStartup+160;
                if(SessionState.GetBool(Flag,false)){report=new Report{unityVersion=Application.unityVersion};saves=SaveHashes();EditorApplication.update+=Tick;}
                else {previewCapture=false;EditorApplication.update+=PreviewTick;}
            }
            if(state==PlayModeStateChange.ExitingPlayMode){
                if(SessionState.GetBool(Flag,false)||SessionState.GetBool(PreviewFlag,false))Application.runInBackground=previousBackground;
                SessionState.SetBool(Flag,false);SessionState.SetBool(PreviewFlag,false);EditorApplication.update-=Tick;EditorApplication.update-=PreviewTick;
            }
        }
        static void StartRitual(CaseFileAdventureUI ui,string directory)
        {
            ui.UseVerificationCheckpointDirectory(directory);ui.BeginCurrentChapter();ui.Interact("DEMO_GAME_BEGIN");
            while(ui.Session.ActiveDialogue!=null){
                var root=ui.GetComponent<UIDocument>().rootVisualElement;
                Submit(root.Query<Button>(className:"fd-nav-button").ToList().Last());
            }
        }
        static void PreviewTick()
        {
            if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.1;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();if(ui==null||ui.Session==null)return;
            if(phase==0){StartRitual(ui,Path.Combine(Output,"preview-checkpoint"));phase++;return;}
            if(ui.RitualPhase==RitualPovPhase.Choice&&ui.RitualRound<SessionState.GetInt(Flag+".PreviewRound",1)){ui.TapRitualShoulder();return;}
            if(!previewCapture&&ui.RitualPhase==RitualPovPhase.Choice){
                previewCapture=true;Shot(ui,"preview-pov");EditorApplication.update-=PreviewTick;
            }
        }
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Timeout at phase "+phase));return;}
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<next)return;lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+.12;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();if(ui==null||ui.Session==null)return;
            try {
                var root=ui.GetComponent<UIDocument>().rootVisualElement;
                switch(phase){
                    case 0:
                        StartRitual(ui,Path.Combine(Output,"checkpoint"));
                        cameras=CameraSignature();meshCount=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length;
                        Require(root.Q("fd-ritual-viewport")!=null,"No 2D ritual viewport");
                        Require(root.Query<Button>(className:"fd-ritual-choice").ToList().Count==2,"Not exactly two ritual choices");
                        Passed("Ritual uses a clipped 2D picture and exactly Vỗ vai / Không vỗ controls");Shot(ui,"01-corner");break;
                    case 1:
                        if(ui.RitualPhase!=RitualPovPhase.Walking)return;
                        Require(ui.SoundPlayer.PlayedCues.Contains("shoulder-tap")&&ui.SoundPlayer.PlayedCues.Contains("footsteps"),"No audible received tap/steps");
                        pan=ui.RitualPan;next=EditorApplication.timeSinceStartup+.3;break;
                    case 2:
                        Require((pan-ui.RitualPan).sqrMagnitude>.01f,"2D picture did not move");
                        Require(CameraSignature()==cameras&&UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length==meshCount,"A Camera or 3D scene changed");
                        Require(new[]{ui.SoundPlayer.InterfaceSource,ui.SoundPlayer.EffectsSource,ui.SoundPlayer.StorySource,ui.SoundPlayer.AmbienceSource}.All(a=>a.spatialBlend==0),"Audio was changed to 3D");
                        Passed("Received tap starts actual 2D pan/zoom; cameras, meshes and 2D audio stay unchanged");
                        Shot(ui,"02-walking");phase=20;return;
                    case 20:
                        elapsed=ui.RitualPhaseSeconds;pan=ui.RitualPan;ui.Show(CaseFileScreen.Pause);next=EditorApplication.timeSinceStartup+.4;phase=3;return;
                    case 3:
                        Require(ui.RitualPhaseSeconds==elapsed&&ui.RitualPan==pan,"POV movement continued while paused");
                        ui.Show(CaseFileScreen.Hud);Passed("Pause and resume retain the current POV movement without restarting a turn");break;
                    case 4:
                        if(ui.RitualPhase!=RitualPovPhase.Choice)return;
                        Require(root.Q<Button>("fd-ritual-slap").enabledInHierarchy,"Tap choice not ready");
                        Require(root.Q<Button>("DEMO_CORNER_HOTSPOT_1")==null,"Old overhead corner hotspot remains");
                        checkpoint=ui.Session.Story.CaptureCheckpoint();Submit(root.Q<Button>("fd-ritual-wait"));
                        Require(ui.Session.Story.CaptureCheckpoint()==checkpoint&&ui.Session.Story.State.ending==StoryEnding.None,"Waiting consumed a turn or caused a failure");break;
                    case 5:
                        if(!root.Q<Button>("fd-ritual-slap").enabledInHierarchy)return;
                        Require(ui.Session.Story.CaptureCheckpoint()==checkpoint,"Waiting changed persisted story state");
                        Passed("Không vỗ waits safely, writes no story event and enables both choices again");
                        Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.Find("Bia").ritualBack,"First shoulder is not the approved Bia back sprite");
                        Shot(ui,"03-choice");phase=21;return;
                    case 21:
                        Submit(root.Q<Button>("fd-ritual-slap"));
                        Require(ui.Session.Story.State.solvedPuzzles.Contains("DEMO_CORNER_1"),"Tap did not complete the first existing turn");phase=6;return;
                    case 6:
                        var before=ui.Session.Story.CaptureCheckpoint();ui.TapRitualShoulder();ui.Interact("DEMO_CORNER_HOTSPOT_2");
                        Require(ui.Session.Story.CaptureCheckpoint()==before,"Double tap or direct hotspot skipped the moving/waiting phase");
                        Passed("Double click cannot skip a turn or bypass the POV");
                        phase++;return;
                    case 7:
                        if(ui.RitualRound!=2||ui.RitualPhase!=RitualPovPhase.Choice)return;
                        checkpoint=ui.Session.Story.CaptureCheckpoint();new CheckpointStore(ui.CheckpointPath,ui.content.contentId).Save(ui.Session);
                        Submit(root.Q<Button>("fd-ritual-slap"));ui.Show(CaseFileScreen.Pause);
                        Submit(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-item-03"));
                        Require(ui.Session.Story.CaptureCheckpoint()==checkpoint&&ui.RitualRound==2&&ui.RitualPhase==RitualPovPhase.Waiting,"Checkpoint did not resume the earned turn");
                        Passed("Existing checkpoint format restores the earned turn with no new save fields");break;
                    case 8:
                        if(ui.RitualRound!=2||ui.RitualPhase!=RitualPovPhase.Choice)return;
                        Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.Find("Băng").ritualBack,"Wrong Băng back sprite");Submit(root.Q<Button>("fd-ritual-slap"));break;
                    case 9:
                        if(ui.RitualRound!=3||ui.RitualPhase!=RitualPovPhase.Choice)return;
                        Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.Find("Bảo").ritualBack,"Wrong Bảo back sprite");Submit(root.Q<Button>("fd-ritual-slap"));break;
                    case 10:
                        if(ui.RitualRound!=4||ui.RitualPhase!=RitualPovPhase.Choice)return;
                        Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.smilingGhostBack,"Fifth person faces the player before the choice");
                        fifthCheckpoint=ui.Session.Story.CaptureCheckpoint();Submit(root.Q<Button>("fd-ritual-wait"));
                        Require(root.Q<Label>("fd-ritual-status").text=="Một tấm lưng xa lạ.","Refusal description is wrong");
                        Require(ui.RitualPhase==RitualPovPhase.UnfamiliarBack&&!root.Q<Button>("fd-ritual-slap").enabledInHierarchy,"Refusal timer did not begin");
                        Shot(ui,"04-unfamiliar-back");break;
                    case 11:
                        Require(ui.Session.Story.CaptureCheckpoint()==fifthCheckpoint,"Refusal was recorded as a touch");
                        if(ui.RitualPhaseSeconds<1.2f)return;
                        elapsed=ui.RitualPhaseSeconds;ui.Show(CaseFileScreen.Pause);next=EditorApplication.timeSinceStartup+.5;phase=23;return;
                    case 23:
                        Require(ui.RitualPhase==RitualPovPhase.UnfamiliarBack&&ui.RitualPhaseSeconds==elapsed,"Three-second timer ran while paused");
                        ui.Show(CaseFileScreen.Hud);ui.TapRitualShoulder();
                        Require(ui.Session.Story.CaptureCheckpoint()==fifthCheckpoint,"Disabled tap changed the refusal branch");
                        Passed("Final Không vỗ shows the unfamiliar-back description and its three-second wait pauses correctly");phase=24;return;
                    case 24:
                        if(ui.RitualPhase==RitualPovPhase.UnfamiliarBack){
                            elapsed=ui.RitualPhaseSeconds;
                            Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.smilingGhostBack,"Face revealed before three seconds");
                            Require(ui.Session.Story.CaptureCheckpoint()==fifthCheckpoint,"Waiting faked a shoulder tap");return;
                        }
                        Require(ui.RitualPhase==RitualPovPhase.Reveal&&elapsed>=2.75f,"Ghost turned before its three-second wait");
                        if(ui.RitualPhaseSeconds<.45f)return;
                        Require(root.Q("fd-ritual-shoulder").style.backgroundImage.value.sprite==ui.characterLibrary.smilingGhost,"Ghost did not turn around automatically");
                        Require(ui.SoundPlayer.PlayedCues.Count(c=>c=="stranger")==1&&!ui.SoundPlayer.PlayedCues.Contains("cold-shoulder"),"Refusal played a tap or repeated reveal sound");
                        Passed("After the three-second refusal the ghost turns around without a tap or cold-shoulder cue");Shot(ui,"05-automatic-turn");phase=25;return;
                    case 25:
                        if(ui.RitualPhase!=RitualPovPhase.Vanish||ui.RitualPhaseSeconds<.28f)return;
                        Require(root.Q("fd-ritual-shoulder").style.opacity.value<.6f,"Ghost did not fade away");
                        Require(!ui.ApparitionPlaying&&root.Q("fd-apparition-blocker")==null,"Retired left-side face returned");Shot(ui,"06-vanishing");phase=26;return;
                    case 26:
                        if(ui.RitualPhase!=RitualPovPhase.Lights)return;
                        declinedCheckpoint=ui.Session.Story.CaptureCheckpoint();
                        Require(ui.Session.Story.State.solvedPuzzles.Contains("DEMO_CORNER_4")&&ui.Session.Story.State.choices.Contains("ritual:declined-fifth-shoulder"),"Refusal did not resolve the round");
                        Require(!ui.Session.Story.State.completedEvents.Contains("interaction:DEMO_CORNER_HOTSPOT_4"),"Refusal falsely recorded a shoulder tap");
                        Passed("Ghost vanishes, progresses the round without faking contact, and suppresses the repeated left-side face");phase=13;return;
                    case 13:
                        if(ui.Session.CurrentRoom.id!="DEMO_CHASE_STAIRS")return;
                        Require(root.Q("fd-apparition-blocker")==null&&!ui.ApparitionPlaying,"Left-side ghost repeated on the escape route");
                        ui.Session.Restore(declinedCheckpoint);ui.Show(CaseFileScreen.Hud);
                        Require(ui.RitualPhase==RitualPovPhase.Escape&&!ui.ApparitionPlaying,"Loading a completed refusal replayed the ghost");
                        ui.Interact("DEMO_RUN");Require(ui.Session.CurrentRoom.id=="DEMO_CHASE_STAIRS","Loaded refusal cannot continue");
                        Passed("Completed-refusal checkpoint loads and continues without replaying either ghost appearance");
                        ui.Session.Restore(fifthCheckpoint);ui.Show(CaseFileScreen.Hud);phase=30;return;
                    case 30:
                        if(ui.RitualPhase!=RitualPovPhase.Choice||ui.RitualRound!=4)return;
                        Submit(root.Q<Button>("fd-ritual-slap"));
                        Require(ui.Session.Story.State.completedEvents.Contains("interaction:DEMO_CORNER_HOTSPOT_4"),"Real tap branch no longer records contact");phase=31;return;
                    case 31:
                        Require(!ui.ApparitionPlaying&&root.Q("fd-apparition-blocker")==null,"Left-side face replayed on the tap branch");
                        if(ui.Session.CurrentRoom.id!="DEMO_CHASE_STAIRS")return;
                        Require(ui.SoundPlayer.PlayedCues.Count(c=>c=="stranger")==2&&ui.SoundPlayer.PlayedCues.Count(c=>c=="cold-shoulder")==1,"Each branch did not reveal once, or refusal played tap audio");
                        Passed("Real Vỗ vai still works, shows/fades the ghost once and also omits the retired threshold repeat");
                        Require(ui.RitualPhase==RitualPovPhase.None&&root.Q("fd-ritual-viewport")==null,"POV leaked into the chase");
                        Require(CameraSignature()==cameras&&UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Length==meshCount,"POV moved a camera or added a 3D mesh");
                        Require(SaveHashes().OrderBy(p=>p.Key).SequenceEqual(saves.OrderBy(p=>p.Key)),"Real player checkpoint changed");
                        Passed("Both routes preserve the original chase, 2D rendering and real player saves");
                        report.cameraUnchanged=true;report.meshRenderers=meshCount;Finish(null);return;
                }
                phase++;
            }catch(Exception ex){Finish(ex);}
        }
        static string CameraSignature()=>string.Join("|",UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).OrderBy(c=>c.GetEntityId().ToString()).Select(c=>c.GetEntityId()+":"+c.transform.position+":"+c.transform.rotation+":"+c.orthographic+":"+c.fieldOfView));
        static Dictionary<string,string> SaveHashes()
        {
            var result=new Dictionary<string,string>();if(!Directory.Exists(Application.persistentDataPath))return result;
            using(var hash=SHA256.Create())foreach(var path in Directory.GetFiles(Application.persistentDataPath,"*checkpoint*"))result[path]=Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)));
            return result;
        }
        static void Shot(CaseFileAdventureUI ui,string name)=>ui.StartCoroutine(Capture(name));
        static IEnumerator Capture(string name){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Output,name+".png"));}
        static void Submit(Button button){Require(button!=null,"Missing UI button");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}}
        static void Passed(string text){report.passed.Add(text);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        static void Finish(Exception error)
        {
            EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);Application.runInBackground=previousBackground;
            if(error!=null)report.failed.Add("Phase "+phase+": "+error);
            Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"ritual-pov-report.json"),JsonUtility.ToJson(report,true));
            Debug.Log("RITUAL_POV_2D_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed");
            if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);else EditorApplication.isPlaying=false;
        }
    }
}

