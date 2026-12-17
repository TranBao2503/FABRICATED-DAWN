using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using FabricatedDawn.Editor;
namespace FabricatedDawn.CaseFile.Editor {
 public static class Chapter56Verification {
  [MenuItem("Tools/Fabricated Dawn/Game/Kiểm tra Màn 5–6")]
  public static void Verify(){
   var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);var c=game.CreateContent();var report=new VerificationReport{unityVersion=Application.unityVersion};
   try{
    Check(report,"Campaign includes Màn 5–6, keeps save identity and validates",()=>{Require(game.chapters.Select(x=>x.number).SequenceEqual(Enumerable.Range(0,game.chapters.Length)));Require(c.contentId=="fabricated-dawn-rush-four-v1"&&c.isStoryDemo&&(c.completionPuzzleId==""||c.finale!=null));Require(AdventureValidator.Errors(c).Count==0,string.Join("; ",AdventureValidator.Errors(c)));});
    var entry=Chapter56Setup.EntryStates(c);
    Check(report,"Earned M4→M5 entry preserves past, inventory and protection",()=>{Require(entry[0].CurrentRoom.id=="M5_PAST_DINING"&&entry[0].Story.State.chapter==5&&entry[0].Story.State.world==WorldPhase.PastEnclosed);Require(entry[0].Story.State.inventory.Any(i=>i.id=="RUSH_WARD"));Require(entry[0].Story.State.sanctuary==SanctuaryPhase.Active);});
    Check(report,"Existing M4 checkpoint unlocks M5 only after the old conclusion",()=>{var old=new AdventureSession(c);old.Restore(entry[0].Story.CaptureCheckpoint());Require(old.Story.State.solvedPuzzles.Contains("M4_COMPLETE"));Require(old.Story.State.unlockedRooms.Contains("M5_PAST_DINING"));});
    foreach(var choice in new[]{ChildDisposition.Return,ChildDisposition.Leave,ChildDisposition.Harm}){
     Check(report,"Child choice persists and M6 remains reachable: "+choice,()=>{
      var s=new AdventureSession(c);s.Restore(entry[0].Story.CaptureCheckpoint());Chapter56Setup.OpenBox(s);if(choice==ChildDisposition.Harm)s.SelectItem("RUSH_WARD");
      Chapter56Setup.Act(s,choice==ChildDisposition.Return?"M5_CHOICE_RETURN":choice==ChildDisposition.Harm?"M5_CHOICE_HARM":"M5_CHOICE_LEAVE");
      Require(s.Story.State.childHarmed==(choice==ChildDisposition.Harm));Require(choice!=ChildDisposition.Return||s.Story.State.childTrust>0);
      Require(!s.Interact(choice==ChildDisposition.Return?"M5_CHOICE_LEAVE":"M5_CHOICE_RETURN").succeeded);
      var load=new AdventureSession(c);load.Restore(s.Story.CaptureCheckpoint());Require(load.Story.State.childHarmed==s.Story.State.childHarmed&&load.Story.State.childTrust==s.Story.State.childTrust&&load.Story.State.choices.SequenceEqual(s.Story.State.choices));
      Chapter56Setup.Act(s,"M5_CHILD_BACK","M5_TO_STUDY","M5_CHECK_CALENDAR","M5_CHECK_OLD_PHOTO","M5_UNLOCK_DRAWER","M5_TAKE_LETTER","M5_TAKE_CASSETTE","M5_READ_HUSBAND_SECRET","M5_HIDE_AND_FLEE","M5_CHASE_TO_SHRINE","M5_EXAMINE_CLUES_IN_SHRINE","M5_TO_M6_DREAM");Chapter56Setup.CompleteSix(s);
      Require(s.Story.State.sanctuary==SanctuaryPhase.Broken&&s.Story.State.world==WorldPhase.PastEnclosed&&s.CurrentRoom.id=="M6_HALL_TO_M7");
     });
    }
    Check(report,"Toy box and choices enforce acquisition and evidence order",()=>{var s=new AdventureSession(c);s.Restore(entry[0].Story.CaptureCheckpoint());Chapter56Setup.Act(s,"M5_TO_CHILD_ROOM");Require(!s.Interact("M5_PICK_TOY_KEY").succeeded&&!s.Interact("M5_OPEN_TOY_BOX").succeeded&&!s.Interact("M5_CHOICE_LEAVE").succeeded);});
    Check(report,"Dream must finish before map; wrong answers preserve progress",()=>{var s=new AdventureSession(c);s.Restore(entry[1].Story.CaptureCheckpoint());Require(!s.Interact("M6_MAP_WALL").succeeded);Chapter56Setup.Act(s,"M6_DREAM_VOICE");while(s.ActiveDialogue!=null)s.AdvanceDialogue();Chapter56Setup.Act(s,"M6_MAP_CABINET","M6_MAP_KNIFE");Require(!s.Story.State.solvedPuzzles.Contains("M6_DREAM_GUESSED")&&s.Story.State.sanctuary==SanctuaryPhase.Active);Chapter56Setup.Act(s,"M6_MAP_WALL","M6_SHRINE_BREACH");Require(s.Story.State.sanctuary==SanctuaryPhase.Broken);});
    Check(report,"Breach checkpoint restores broken protection; escape is gated",()=>{var s=new AdventureSession(c);s.Restore(entry[1].Story.CaptureCheckpoint());Require(!s.Interact("M6_LEAVE_SHRINE_TO_M7_TARGET").succeeded);Chapter56Setup.Act(s,"M6_DREAM_VOICE");while(s.ActiveDialogue!=null)s.AdvanceDialogue();Chapter56Setup.Act(s,"M6_MAP_WALL","M6_SHRINE_BREACH");var restore=new AdventureSession(c);restore.Restore(s.Story.CaptureCheckpoint());Require(restore.Story.State.sanctuary==SanctuaryPhase.Broken&&restore.Story.State.completedEvents.Contains("M6_SANCTUARY_BROKEN"));Require(!restore.Interact("M6_LEAVE_SHRINE_TO_M7_TARGET").succeeded);Chapter56Setup.Act(restore,"M6_DODGE_FIRST_STRIKE","M6_LEAVE_SHRINE_TO_M7_TARGET");Require(!restore.Completed&&restore.Story.State.ending==StoryEnding.None);});
    Check(report,"M5–6 use the integrated illustration library and common past lighting",()=>{foreach(var room in c.rooms.Where(x=>x.chapter is 5 or 6)){Require(room.pastOnly&&room.pastBackground!=null&&AssetDatabase.GetAssetPath(room.pastBackground).StartsWith("Assets/FabricatedDawn/Art/"));}Require(entry[0].Story.State.world==WorldPhase.PastEnclosed&&CaseFileAdventureUI.ArtMoodFor(entry[0])==SceneArtMood.Past);});
   }finally{UnityEngine.Object.DestroyImmediate(c);}
   Directory.CreateDirectory("Assets/FabricatedDawn/Reports");File.WriteAllText("Assets/FabricatedDawn/Reports/chapter56-checks.json",JsonUtility.ToJson(report,true));Debug.Log("CHAPTER56_VERIFIED: "+report.passed.Count+" passed, "+report.failed.Count+" failed");if(report.failed.Count>0)throw new InvalidOperationException(string.Join("\n",report.failed));
  }
  static void Require(bool b,string m="Chapter56 check failed"){if(!b)throw new InvalidOperationException(m);}
  static void Check(VerificationReport r,string name,Action a){try{a();r.passed.Add(name);}catch(Exception e){r.failed.Add(name+": "+e.Message);}}
 }
}
