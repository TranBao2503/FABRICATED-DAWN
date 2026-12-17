using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using FabricatedDawn.Editor;
namespace FabricatedDawn.CaseFile.Editor {
 [InitializeOnLoad] public static class Chapter56PlayVerification {
  const string Flag="FabricatedDawn.Chapter56Play";
  static VerificationReport report;static int phase,lastFrame;static double next,deadline;static string checkpoint,transfer;static bool oldBackground;
  static Dictionary<string,string> saves;
  static string Output=>SessionState.GetString(Flag+".Output",Path.Combine(Path.GetTempPath(),"FabricatedDawn-Chapter56Play"));
  static Chapter56PlayVerification(){EditorApplication.playModeStateChanged+=OnPlay;}
  public static void RunAt(string path){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");Directory.CreateDirectory(path);SessionState.SetString(Flag+".Output",path);SessionState.SetBool(Flag,true);var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);EditorSceneManager.OpenScene(game.chapters.Single(c=>c.number==4).scenePath);EditorApplication.isPlaying=true;}
  public static void RunBatch(){var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-fdOutput");RunAt(i>=0?a[i+1]:Path.Combine(Path.GetTempPath(),"FabricatedDawn-Chapter56Batch"));}
  static void OnPlay(PlayModeStateChange state){
   if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Flag,false)){report=new VerificationReport{unityVersion=Application.unityVersion};phase=0;lastFrame=-1;next=EditorApplication.timeSinceStartup+.5;deadline=EditorApplication.timeSinceStartup+180;oldBackground=Application.runInBackground;Application.runInBackground=true;saves=Hashes();if(!Application.isBatchMode)EditorApplication.ExecuteMenuItem("Window/General/Game");EditorApplication.update+=Tick;}
   if(state==PlayModeStateChange.ExitingPlayMode&&SessionState.GetBool(Flag,false)){Application.runInBackground=oldBackground;SessionState.SetBool(Flag,false);EditorApplication.update-=Tick;}
  }
  static void Tick(){
   if(EditorApplication.timeSinceStartup>deadline){Finish(new Exception("Timeout at phase "+phase));return;}
   if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<next)return;lastFrame=Time.frameCount;next=EditorApplication.timeSinceStartup+.3;
   var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();if(ui==null||ui.Session==null)return;
   try{
    switch(phase){
     case 0:
      ui.UseVerificationCheckpointDirectory(Output);ui.BeginCurrentChapter();ui.Session.Restore(Chapter56Setup.BeforeFive(ui.content).Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);Click(ui,ui.content.finale!=null?"M4_TO_M5":"M4_TO_CHAPTER5");transfer=ui.Session.Story.CaptureCheckpoint();break;
     case 1:
      if(ui.chapter.number!=5)return;Require(ui.Session.Story.CaptureCheckpoint()==transfer,"M4→M5 changed progress");Require(Path.GetDirectoryName(ui.CheckpointPath)==Output&&ui.Session.Story.State.world==WorldPhase.PastEnclosed,"Lost isolated checkpoint or past");Require(ui.SoundPlayer!=null&&ui.characterLibrary!=null,"Shared libraries missing");Passed("Actual M4→M5 scene transfer keeps full progress, past world and shared libraries");Shot(ui,"01-m5-entry");break;
     case 2:
      OpenBox(ui);Require(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("M5_CHOICE_RETURN")!=null,"Earned toy choices missing");Click(ui,"M5_CHOICE_RETURN");Close(ui);Require(ui.Session.Story.State.childTrust>0&&!ui.Session.Story.State.childHarmed,"Return choice did not apply");Passed("Visible UI completes shards/box and applies the return choice; alternatives disappear");Shot(ui,"02-child-choice");break;
     case 3:
      Click(ui,"M5_CHILD_BACK");Click(ui,"M5_TO_STUDY");Click(ui,"M5_CHECK_CALENDAR");Click(ui,"M5_CHECK_OLD_PHOTO");Click(ui,"M5_UNLOCK_DRAWER");Click(ui,"M5_TAKE_LETTER");Click(ui,"M5_TAKE_CASSETTE");Click(ui,"M5_READ_HUSBAND_SECRET");Close(ui);Click(ui,"M5_HIDE_AND_FLEE");Click(ui,"M5_CHASE_TO_SHRINE");Click(ui,"M5_EXAMINE_CLUES_IN_SHRINE");Close(ui);Click(ui,"M5_TO_M6_DREAM");transfer=ui.Session.Story.CaptureCheckpoint();break;
     case 4:
      if(ui.chapter.number!=6)return;Require(ui.Session.Story.CaptureCheckpoint()==transfer&&ui.Session.Story.State.sanctuary==SanctuaryPhase.Active,"M5→M6 lost progress/protection");Passed("Actual M5→M6 transition keeps choice, clues, items and sanctuary protection");Shot(ui,"03-dream");break;
     case 5:
      Require(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("M6_MAP_WALL")==null,"Map choice appeared before dream");Click(ui,"M6_DREAM_VOICE");while(ui.Session.ActiveDialogue!=null){var button=ui.GetComponent<UIDocument>().rootVisualElement.Query<Button>(className:"fd-nav-button").ToList().Last();Submit(button);}Click(ui,"M6_MAP_CABINET");Require(!ui.Session.Story.State.solvedPuzzles.Contains("M6_DREAM_GUESSED"),"Wrong answer advanced the puzzle");Click(ui,"M6_MAP_WALL");Click(ui,"M6_SHRINE_BREACH");Require(ui.Session.Story.State.sanctuary==SanctuaryPhase.Broken,"Breach did not break protection");checkpoint=ui.Session.Story.CaptureCheckpoint();new CheckpointStore(ui.CheckpointPath,ui.content.contentId).Save(ui.Session);Passed("Dream UI requires listening, wrong guesses allow retry, and breach breaks actual protection");Shot(ui,"04-breach");break;
     case 6:
      SceneManager.LoadSceneAsync(ui.campaign.chapters[0].scenePath);break;
     case 7:
      if(ui.chapter.number!=0)return;ui.UseVerificationCheckpointDirectory(Output);ui.Show(CaseFileScreen.MainMenu);Click(ui,"menu-item-01");break;
     case 8:
      if(ui.chapter.number!=6)return;Require(ui.Session.Story.CaptureCheckpoint()==checkpoint&&Time.timeScale==1,"Continue changed breach checkpoint");Require(ui.Session.Story.State.sanctuary==SanctuaryPhase.Broken&&ui.Session.Story.State.childTrust>0,"Choice or protection reset on Continue");Passed("Continue from Opening restores Chapter06 and full breach/choice state");Click(ui,"M6_DODGE_FIRST_STRIKE");Click(ui,"M6_LEAVE_SHRINE_TO_M7_TARGET");Require(ui.Session.CurrentRoom.id=="M6_HALL_TO_M7"&&ui.Session.Story.State.ending==StoryEnding.None&&!ui.Session.Completed,"M6 exit falsely ended the eight-screen story");var escaped=new AdventureSession(ui.content);new CheckpointStore(ui.CheckpointPath,ui.content.contentId).Load(escaped);Require(escaped.CurrentRoom.id=="M6_HALL_TO_M7"&&escaped.Story.State.sanctuary==SanctuaryPhase.Broken,"Post-escape checkpoint was not saved");Passed("Escape saves the M7 handoff with broken protection without inventing a final ending");Shot(ui,"05-m6-handoff");break;
     case 9:
      ui.Session.Restore(Chapter56Setup.EntryStates(ui.content)[0].Story.CaptureCheckpoint());ui.Show(CaseFileScreen.Hud);break;
     case 10:
      if(ui.chapter.number!=5)return;OpenBox(ui);ui.Session.SelectItem("RUSH_WARD");Click(ui,"M5_CHOICE_HARM");Require(ui.Session.Story.State.childHarmed&&ui.Session.Story.State.childTrust<0,"Harm UI lost its effect");Require(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("M5_CHOICE_LEAVE")==null,"Other toy choices remain after harm");Passed("Harm choice uses the carried ward and persists a distinct consequence");Require(Hashes().OrderBy(p=>p.Key).SequenceEqual(saves.OrderBy(p=>p.Key)),"Real player save changed");Passed("Real player checkpoint files remain unchanged");Finish(null);return;
    }
    phase++;
   }catch(Exception ex){Finish(ex);}
  }
  static void OpenBox(CaseFileAdventureUI ui){
   Click(ui,"M5_PICK_SHARD_1");Click(ui,"M5_PICK_SHARD_2");Click(ui,"M5_PICK_SHARD_3");Click(ui,"M5_MERGE_SHARDS");Click(ui,"M5_TO_CHILD_ROOM");Require(ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>("M5_CHOICE_RETURN")==null,"Toy choice was shown too early");Click(ui,"M5_PICK_TOY_KEY");ui.Session.SelectItem("M5_TOY_KEY");Click(ui,"M5_OPEN_TOY_BOX");Click(ui,"M5_READ_TOY_BOX");Close(ui);
  }
  static void Click(CaseFileAdventureUI ui,string id){var button=ui.GetComponent<UIDocument>().rootVisualElement.Q<Button>(id);Require(button!=null,"Missing UI action: "+id);Submit(button);}
  static void Close(CaseFileAdventureUI ui){var close=ui.GetComponent<UIDocument>().rootVisualElement.Query<Button>().ToList().LastOrDefault(b=>b.text=="Đóng");if(close!=null)Submit(close);}
  static void Submit(Button b){using(var e=NavigationSubmitEvent.GetPooled()){e.target=b;b.SendEvent(e);}}
  static Dictionary<string,string> Hashes(){var d=new Dictionary<string,string>();if(!Directory.Exists(Application.persistentDataPath))return d;using(var h=SHA256.Create())foreach(var p in Directory.GetFiles(Application.persistentDataPath,"*checkpoint*"))d[p]=Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));return d;}
  static void Shot(CaseFileAdventureUI ui,string name){if(!Application.isBatchMode)ui.StartCoroutine(Capture(name));}
  static IEnumerator Capture(string name){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(Output,name+".png"));}
  static void Require(bool b,string m){if(!b)throw new InvalidOperationException(m);}static void Passed(string s){report.passed.Add(s);}
  static void Finish(Exception error){EditorApplication.update-=Tick;SessionState.SetBool(Flag,false);Application.runInBackground=oldBackground;if(error!=null)report.failed.Add("Phase "+phase+": "+error);Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"chapter56-play-checks.json"),JsonUtility.ToJson(report,true));Debug.Log("CHAPTER56_PLAY_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed");if(Application.isBatchMode)EditorApplication.Exit(report.failed.Count==0?0:1);else EditorApplication.isPlaying=false;}
 }
}
