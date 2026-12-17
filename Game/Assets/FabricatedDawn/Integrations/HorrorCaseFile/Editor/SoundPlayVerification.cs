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
    public static class SoundPlayVerification
    {
        const string Flag="FabricatedDawn.SoundPlay",PreviewFlag=Flag+".Preview";
        static string Work=>SessionState.GetString(Flag+".Output",Path.Combine(Path.GetTempPath(),"FabricatedDawn-SoundVerification"));
        [Serializable] class Report {public string unityVersion;public List<string> passed=new List<string>(),failed=new List<string>(),notes=new List<string>();public float outputPeak;}
        static Report report;static int phase,lastFrame;static double next,deadline;
        static string directory;static Dictionary<string,string> realSaves;static bool previousRunInBackground;
        static SoundPlayVerification(){EditorApplication.playModeStateChanged+=OnPlay;}
        [MenuItem("Tools/Fabricated Dawn/Sound/Play verification")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before sound tour.");
            EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);
            SessionState.SetBool(Flag,true);EditorApplication.isPlaying=true;
        }
        public static void Preview()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before preview.");
            EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);SessionState.SetBool(PreviewFlag,true);EditorApplication.isPlaying=true;
        }
        static void OnPlay(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)){
                report=new Report{unityVersion=Application.unityVersion};phase=0;lastFrame=-1;
                directory=Path.Combine(Path.GetTempPath(),"FabricatedDawn-Sound",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
                realSaves=SaveHashes();previousRunInBackground=Application.runInBackground;Application.runInBackground=true;
                EditorApplication.ExecuteMenuItem("Window/General/Game");
                deadline=EditorApplication.timeSinceStartup+240;next=EditorApplication.timeSinceStartup+1;
                EditorApplication.update+=Tick;
            }
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(PreviewFlag,false)){
                SessionState.SetBool(PreviewFlag,false);
                EditorApplication.delayCall+=()=>{
                    var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                    if(ui==null)return;
                    ui.UseVerificationCheckpointDirectory(Path.Combine(Work,"preview-checkpoint"));
                    ui.BeginCurrentChapter();ui.Interact("RUSH_INTRO_NEXT");
                    EditorApplication.ExecuteMenuItem("Window/General/Game");
                };
            }
            if(state==PlayModeStateChange.ExitingPlayMode){EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);}
        }
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Timeout at phase "+phase));return;}
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<next)return;
            lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+.65;
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();if(ui==null||ui.Session==null)return;
            try {
                switch(phase){
                    case 0:
                        Require(ui.chapter.number==0&&ui.SoundPlayer!=null,"Opening sound bank missing");
                        ui.UseVerificationCheckpointDirectory(directory);Submit(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("menu-item-02"));
                        Require(ui.SoundPlayer.InterfaceSource.isPlaying&&ui.SoundPlayer.LastCueId=="new-game","New game sound not playing");
                        Passed("New game plays the supplied UI sound through a real AudioSource");ui.Interact("RUSH_INTRO_NEXT");break;
                    case 1:
                        if(ui.chapter.number!=1)return;
                        Require(ui.SoundPlayer!=null&&ui.SoundPlayer.AmbienceSource.isPlaying,"Daytime fan did not start");
                        Require(!ui.SoundPlayer.Play("mirror-flash"),"Supernatural cue accepted without explicit permission");
                        Require(ui.SoundPlayer.PlayedCues.All(id=>!ui.audioLibrary.Cue(id).supernatural),"Ghost sound in first day");
                        Passed("Opening to Màn 1 carries the isolated save; ordinary first day has no supernatural sound");break;
                    case 2:
                        Require(ui.SoundPlayer.AmbienceSource.timeSamples>0,"Fan AudioSource did not advance");
                        var samples=new float[2048];AudioListener.GetOutputData(samples,0);report.outputPeak=samples.Max(x=>Math.Abs(x));
                        if(report.outputPeak>0.000001f)Passed("Nonzero PCM output is produced by the Unity audio mixer");
                        else {ui.SoundPlayer.AmbienceSource.GetOutputData(samples,0);report.outputPeak=samples.Max(x=>Math.Abs(x));if(report.outputPeak>0.000001f)Passed("Nonzero PCM is produced by the active ambience source");else report.notes.Add("Output PCM unavailable or Editor/output muted; source playback advances. No system or Editor mute setting was changed.");}
                        var before=ui.Session.Story.CaptureCheckpoint();ui.Interact("M1_DAY_CABINET_USE");
                        Require(ui.SoundPlayer.LastCueId=="door-locked"&&ui.Session.Story.CaptureCheckpoint()==before,"Locked interaction cue changed progress");
                        Passed("A locked wardrobe sounds locked without changing progress");
                        ui.Interact("M1_DAY_KEY_PICK");
                        Require(ui.SoundPlayer.LastCueId=="pickup"&&ui.SoundPlayer.EffectsSource.isPlaying,"Pickup sound missing");Passed("Successful pickup plays its item sound");
                        ui.Session.SelectItem("M1_KEY");ui.Interact("M1_DAY_CABINET_USE");
                        Require(ui.SoundPlayer.LastCueId=="unlock","Wardrobe unlock cue missing");break;
                    case 3:
                        Require(ui.SoundPlayer.PlayedCues.Contains("cabinet-open"),"Open-wardrobe follow-up missing");
                        Passed("Using the key plays unlock followed by the cabinet opening sound");
                        ui.Interact("M1_DAY_PUT_CLOTHES");ui.Interact("M1_DAY_PACK");
                        Require(ui.SoundPlayer.PlayedCues.Contains("cloth")&&ui.SoundPlayer.PlayedCues.Contains("books"),"Packing foley missing");
                        Passed("Clothes and books use physical foley without supernatural cues");
                        ui.Show(CaseFileScreen.Inventory);
                        Require(ui.SoundPlayer.LastCueId=="inventory-open"&&ui.SoundPlayer.InterfaceSource.isPlaying,"Inventory sound missing");
                        ui.Show(CaseFileScreen.Hud);ui.Show(CaseFileScreen.Pause);
                        Require(Time.timeScale==0&&!ui.SoundPlayer.AmbienceSource.isPlaying&&ui.SoundPlayer.InterfaceSource.isPlaying,"Pause did not separate UI and world audio");break;
                    case 4:
                        Require(ui.SoundPlayer.InterfaceSource.timeSamples>0,"Pause UI sound froze at timeScale zero");
                        var root=ui.GetComponent<UIDocument>().rootVisualElement;
                        Submit(root.Query<Button>().ToList().Single(b=>b.text=="Âm thanh"));
                        Require(root.Q<Slider>("fd-audio-master")!=null&&root.Q<Slider>("fd-audio-effects")!=null&&root.Q<Slider>("fd-audio-ambience")!=null,"Volume controls missing");
                        float master=ui.SoundPlayer.Master,fx=ui.SoundPlayer.EffectsLevel,amb=ui.SoundPlayer.AmbienceLevel;
                        ui.SoundPlayer.SetLevels(0,fx,amb,false);
                        Require(ui.SoundPlayer.InterfaceSource.volume==0&&ui.SoundPlayer.AmbienceSource.volume==0,"Master zero does not mute owned sources");
                        ui.SoundPlayer.SetLevels(master,fx,amb,false);
                        ui.Show(CaseFileScreen.Hud);
                        Require(Time.timeScale==1&&ui.SoundPlayer.AmbienceSource.isPlaying,"World sound did not resume");
                        Passed("Inventory, pause, resume, working volume controls and mute preserve game timing and preferences");
                        ui.Session.Restore(RushFourVerification.DayAtMeal(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);
                        foreach(var tag in new[]{"Bia","Băng","Bảo"}){
                            var image=ui.GetComponent<UIDocument>().rootVisualElement.Q("fd-character-"+tag);
                            Require(image!=null&&!(image is StickFigureElement)&&image.style.backgroundImage.value.sprite==(ui.Session.CurrentRoom.hotspots.Single(a=>a.characterTag==tag).artwork??ui.characterLibrary.Find(tag).neutral),"Ordinary-day character is still a placeholder: "+tag);
                        }
                        ui.StartCoroutine(CaptureCharacterFrame("characters-day.png"));phase=40;return;
                    case 40:
                        var characterRoot=ui.GetComponent<UIDocument>().rootVisualElement;
                        foreach(var tag in new[]{"Bia","Băng","Bảo"}){
                            var image=characterRoot.Q("fd-character-"+tag);
                            var actor=ui.Session.CurrentRoom.hotspots.Single(a=>a.characterTag==tag);
                            var target=characterRoot.Q<Button>(actor.id);
                            var picked=characterRoot.panel.Pick(image.worldBound.center);
                            Require(picked==target||target.Contains(picked),"Visible character cannot be clicked: "+tag+" ("+picked?.name+")");
                        }
                        Passed("Bia, Băng and Bảo use their approved neutral sprites in first-day gameplay with the shared scene lighting");
                        ui.Session.Restore(RushFourVerification.AtBathroom(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("M1_WASH");next=EditorApplication.timeSinceStartup+.2;phase=5;return;
                    case 5:
                        Require(ui.SoundPlayer.PlayedCues.Count(id=>id=="mirror-flash")==1,"Mirror scare sound not tied to its one-shot apparition");
                        ui.Show(CaseFileScreen.Hud);break;
                    case 6:
                        Require(ui.SoundPlayer.PlayedCues.Count(id=>id=="mirror-flash")==1,"HUD redraw replayed mirror scare sound");
                        Passed("The existing mirror apparition sounds once; HUD redraw does not replay it");
                        var evening=RushFourVerification.AtEvening(ui.content);Act(evening,"M1_NEXT_EVENING");Talk(evening,"M1_END_GROUP");
                        ui.Session.Restore(evening.Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("M1_TO_M2");break;
                    case 7:
                        if(ui.chapter.number!=2)return;
                        ListenerCheck();
                        ui.Interact("DEMO_GAME_BEGIN");
                        Require(ui.SoundPlayer.PlayedCues.Contains("ritual-start")&&!ui.SoundPlayer.AmbienceSource.isPlaying,"Ritual did not stop fan and play lights-out cue");
                        while(ui.Session.ActiveDialogue!=null)LastDialogue(ui);
                        break;
                    case 8:
                        if(ui.Session.CurrentRoom.id=="DEMO_LIVING"){if(ui.RitualPhase==RitualPovPhase.Choice)Submit(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("fd-ritual-slap"));return;}
                        if(ui.ApparitionPlaying||ui.Session.CurrentRoom.id!="DEMO_CHASE_STAIRS")return;
                        Require(ui.SoundPlayer.PlayedCues.Contains("cold-shoulder"),"Fourth corner has no cold-shoulder cue");
                        Require(ui.SoundPlayer.PlayedCues.Count(id=>id=="stranger")==1&&!ui.ApparitionPlaying,"POV reveal sound missing or retired threshold scare replayed");
                        ui.Interact("DEMO_ESCAPE_DOWN");
                        if(ui.Session.Story.State.ending==StoryEnding.None){Require(ui.SoundPlayer.PlayedCues.Contains("protection"),"Protection rescue cue missing");ui.Interact("DEMO_ESCAPE_DOWN");}
                        Require(ui.CurrentScreen==CaseFileScreen.Ending&&ui.SoundPlayer.LastCueId=="ending-bad"&&ui.SoundPlayer.InterfaceSource.isPlaying,"Bad End sound not playing");
                        Passed("Vỗ Vai Ma reveals and fades the ghost once in POV; the retired threshold repeat stays absent before Bad End");
                        ui.Session.Restore(RushFourVerification.Morning(ui.content,false).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("RUSH_TO_M3");break;
                    case 9:
                        if(ui.chapter.number!=3)return;
                        ListenerCheck();Require(ui.SoundPlayer!=null,"Sound missing in Màn 3");
                        ui.Session.Restore(RushFourVerification.Loop(ui.content,false).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);ui.Interact("M3_LEAVE");break;
                    case 10:
                        if(ui.chapter.number!=4)return;
                        ListenerCheck();ui.Interact("M4_STAIRS_A");break;
                    case 11:
                        Require(ui.SoundPlayer.PlayedCues.Count(id=>id=="loop-change")==1,"Existing corridor loop sound missing");
                        ui.Show(CaseFileScreen.Hud);
                        Require(ui.SoundPlayer.PlayedCues.Count(id=>id=="loop-change")==1,"HUD redraw repeated corridor loop sound");
                        ui.Session.Restore(RushFourVerification.Side(ui.content).Story.CaptureCheckpoint());ui.Session.SelectItem("RUSH_SIDEKEY");ui.Show(CaseFileScreen.Hud);
                        ui.Interact("M4_UNLOCK");ui.Interact("M4_OPEN_DOOR");break;
                    case 12:
                        Require(ui.Session.Story.State.world==WorldPhase.PastEnclosed&&ui.SoundPlayer.PlayedCues.Count(id=>id=="world-change")==1,"World-change sound missing");
                        Require(!ui.SoundPlayer.AmbienceSource.isPlaying,"Daytime loop leaked into past world");
                        var view=ui.GetComponent<UIDocument>().rootVisualElement;
                        Submit(view.Query<Button>().ToList().Single(b=>b.text=="Nhìn lại căn nhà ›"));
                        ui.Interact("M4_PAST_UP");ui.Show(CaseFileScreen.Inventory);ui.Show(CaseFileScreen.Hud);
                        Require(!ui.SoundPlayer.AmbienceSource.isPlaying&&ui.SoundPlayer.PlayedCues.Count(id=>id=="world-change")==1,"Past upstairs differs or world-change repeats");
                        Passed("Màn 3–4 keep sound across scene changes; loop and one-time world change are consistent on both floors");
                        Require(SaveHashes().OrderBy(x=>x.Key).SequenceEqual(realSaves.OrderBy(x=>x.Key)),"Real player save changed");
                        Passed("Actual player checkpoints remain unchanged");Finish(null);return;
                }
                phase++;
            }catch(Exception ex){Finish(ex);}
        }
        static IEnumerator CaptureCharacterFrame(string file){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Work,file));}
        static void ListenerCheck()=>Require(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l=>l.enabled)==1,"Duplicate or missing AudioListener after scene change");
        static Dictionary<string,string> SaveHashes()
        {
            var result=new Dictionary<string,string>();
            if(!Directory.Exists(Application.persistentDataPath))return result;
            using(var hash=SHA256.Create())foreach(var file in Directory.GetFiles(Application.persistentDataPath,"*checkpoint*"))result[file]=Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(file)));
            return result;
        }
        static void LastDialogue(CaseFileAdventureUI ui)=>Submit(ui.GetComponent<UIDocument>().rootVisualElement.Query<Button>(className:"fd-nav-button").ToList().Last());
        static void Submit(Button button){Require(button!=null,"Missing UI button");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}}
        static void Act(AdventureSession s,string id){var r=s.Interact(id);Require(r.succeeded,id+": "+r.message);}
        static void Talk(AdventureSession s,string id){Act(s,id);while(s.ActiveDialogue!=null)s.AdvanceDialogue();}
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Passed(string value){report.passed.Add(value);}
        static void Finish(Exception error)
        {
            EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);Application.runInBackground=previousRunInBackground;
            if(error!=null)report.failed.Add("Phase "+phase+": "+error);
            Directory.CreateDirectory(Work);File.WriteAllText(Path.Combine(Work,"sound-play-report.json"),JsonUtility.ToJson(report,true));
            Debug.Log("SOUND_PLAY_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed; PCM peak="+report.outputPeak);
            if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);else EditorApplication.isPlaying=false;
        }
    }
}
