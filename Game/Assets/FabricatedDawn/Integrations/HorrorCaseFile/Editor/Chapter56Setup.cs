using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace FabricatedDawn.CaseFile.Editor {
 public static class Chapter56Setup {
  public static void Apply(){
   if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before importing chapters.");
   for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save the open scene first.");
   var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
   if(game==null)throw new InvalidOperationException("Missing existing campaign");
   bool installed=game.chapters.Any(c=>c.number==5)||game.chapters.Any(c=>c.number==6);
   if(installed){Chapter56Verification.Verify();return;}
   Directory.CreateDirectory(CampaignSetup.Folder(5));Directory.CreateDirectory(CampaignSetup.Folder(6));AssetDatabase.Refresh();
   var c5=ChapterFiveSetup.Build(game.settings);var rooms=new List<AdventureRoom>();var clues=new List<ClueDefinition>();var dialogue=new List<DialogueDefinition>();ChapterSixSetup.Build(rooms,clues,dialogue);
   var five=Chapter(5,"Những người chưa đi","M5_PAST_DINING",c5.rooms,c5.clues,c5.dialogues);
   var six=Chapter(6,"Lời báo mộng","M6_DREAM_SHRINE",rooms.ToArray(),clues.ToArray(),dialogue.ToArray());
   var gate=ChapterFiveSetup.Go("M4_TO_CHAPTER5","Tiếp tục tìm dấu vết","M5_PAST_DINING",.65f,.76f,.3f,.12f);
   gate.requiredPuzzle=game.settings.completionPuzzleId;gate.visibleAfterPuzzle=gate.requiredPuzzle;gate.solvesPuzzle="M5_ENTERED";gate.visualClass="action";gate.checkpointAfter=true;
   var four=game.chapters.Single(c=>c.number==4);var end=four.rooms.Single(room=>room.id=="M4_MILESTONE");
   end.hotspots=end.hotspots.Concat(new[]{gate}).ToArray();EditorUtility.SetDirty(four);
   game.settings.items=game.settings.items.Concat(c5.items).GroupBy(i=>i.id).Select(g=>g.First()).ToArray();
   game.settings.objectiveUpdates=game.settings.objectiveUpdates.Concat(ChapterFiveSetup.Objectives()).Concat(new[]{new AdventureObjective{afterPuzzle="M6_ENTERED",text="Lắng nghe lời nhắc trong giấc mơ rồi đối chiếu với sơ đồ nhà."}}).Concat(ChapterSixSetup.Objectives()).ToArray();
   game.settings.completionPuzzleId="";EditorUtility.SetDirty(game.settings);
   game.chapters=game.chapters.Concat(new[]{five,six}).OrderBy(c=>c.number).ToArray();EditorUtility.SetDirty(game);AssetDatabase.SaveAssets();
   UnityEngine.Object.DestroyImmediate(c5);
   var content=game.CreateContent();try{var entry=EntryStates(content);five.editorPreviewCheckpoint=entry[0].Story.CaptureCheckpoint();six.editorPreviewCheckpoint=entry[1].Story.CaptureCheckpoint();EditorUtility.SetDirty(five);EditorUtility.SetDirty(six);}finally{UnityEngine.Object.DestroyImmediate(content);}
   AssetDatabase.SaveAssets();
   foreach(var chapter in new[]{five,six}){
    if(!File.Exists(chapter.scenePath)&&!AssetDatabase.CopyAsset(game.chapters.Single(c=>c.number==4).scenePath,chapter.scenePath))throw new IOException("Cannot create chapter scene.");
    var scene=EditorSceneManager.OpenScene(chapter.scenePath);game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
    var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();ui.campaign=game;ui.chapter=game.chapters.Single(c=>c.number==chapter.number);ui.content=null;ui.gameObject.name="Chapter"+chapter.number.ToString("00");
    EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
   }
   CampaignSetup.ConfigureBuild(game);AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);
  }
  static AdventureChapterDefinition Chapter(int n,string title,string entry,AdventureRoom[] rooms,ClueDefinition[] clues,DialogueDefinition[] dialogue){
   var name="Chapter"+n.ToString("00");var chapter=ScriptableObject.CreateInstance<AdventureChapterDefinition>();chapter.number=n;chapter.title=title;chapter.name=name;chapter.entryRoomId=entry;chapter.scenePath=CampaignSetup.Folder(n)+"/"+name+".unity";chapter.rooms=rooms;chapter.clues=clues;chapter.dialogues=dialogue;
   AssetDatabase.CreateAsset(chapter,CampaignSetup.Folder(n)+"/"+name+".asset");return chapter;
  }
  internal static AdventureSession[] EntryStates(AdventureDefinition content){
   var five=BeforeFive(content);Act(five,content.finale!=null?"M4_TO_M5":"M4_TO_CHAPTER5");
   var six=new AdventureSession(content);six.Restore(five.Story.CaptureCheckpoint());CompleteFive(six,ChildDisposition.Leave);return new[]{five,six};
  }
  internal static AdventureSession BeforeFive(AdventureDefinition content){
   if(content.finale!=null){var full=RushFourVerification.Past(content);FullCampaignSetup.Route(full,FullCampaignSetup.EndFour.Substring(0,FullCampaignSetup.EndFour.LastIndexOf(' ')));return full;}
   var s=RushFourVerification.Past(content);Act(s,"M4_CHECK_EXIT","M4_CHECK_WINDOW","M4_PAST_UP","M4_TO_HIDDEN","M4_MATCH_OBJECT","M4_CONFIRM","M4_REST");return s;
  }
  internal static void OpenBox(AdventureSession s){
   Act(s,"M5_PICK_SHARD_1","M5_PICK_SHARD_2","M5_PICK_SHARD_3","M5_MERGE_SHARDS","M5_TO_CHILD_ROOM","M5_PICK_TOY_KEY");
   s.SelectItem("M5_TOY_KEY");Act(s,"M5_OPEN_TOY_BOX","M5_READ_TOY_BOX");
  }
  internal static void CompleteFive(AdventureSession s,ChildDisposition choice){
   OpenBox(s);if(choice==ChildDisposition.Harm)s.SelectItem(s.CurrentRoom.hotspots.Single(h=>h.id=="M5_CHOICE_HARM").item.id);
   Act(s,choice==ChildDisposition.Return?"M5_CHOICE_RETURN":choice==ChildDisposition.Harm?"M5_CHOICE_HARM":"M5_CHOICE_LEAVE");
   Act(s,"M5_CHILD_BACK","M5_TO_STUDY","M5_CHECK_CALENDAR","M5_CHECK_OLD_PHOTO","M5_UNLOCK_DRAWER","M5_TAKE_LETTER","M5_TAKE_CASSETTE","M5_READ_HUSBAND_SECRET","M5_HIDE_AND_FLEE","M5_CHASE_TO_SHRINE","M5_EXAMINE_CLUES_IN_SHRINE","M5_TO_M6_DREAM");
  }
  internal static void CompleteSix(AdventureSession s){
   Act(s,"M6_DREAM_VOICE");while(s.ActiveDialogue!=null)s.AdvanceDialogue();Act(s,"M6_MAP_WALL","M6_SHRINE_BREACH","M6_DODGE_FIRST_STRIKE","M6_LEAVE_SHRINE_TO_M7_TARGET");
  }
  internal static void Act(AdventureSession s,params string[] ids){foreach(var id in ids){var result=s.Interact(id);if(!result.succeeded)throw new InvalidOperationException(id+": "+result.message);}}
  internal static void RefinePlaceholders(AdventureRoom[] rooms){
   foreach(var room in rooms)foreach(var h in room.hotspots){
    if(h.kind==InteractionKind.Travel){h.visualClass="choice";h.sceneHotspot=false;}
    switch(h.id){
     case "M5_PICK_SHARD_1":h.bounds=new Rect(.36f,.68f,.08f,.07f);h.label="Nhặt mảnh tranh cạnh chạn gỗ";h.response="Nhặt được mảnh tranh sáp thứ nhất trên nền gạch cạnh chạn gỗ.";break;
     case "M5_PICK_SHARD_2":h.bounds=new Rect(.53f,.75f,.08f,.07f);h.label="Nhặt mảnh tranh trên bàn";h.response="Nhặt được mảnh tranh sáp thứ hai trên mép bàn ăn.";break;
     case "M5_PICK_SHARD_3":h.bounds=new Rect(.12f,.77f,.08f,.07f);h.label="Nhặt mảnh tranh trên nền gạch";h.response="Nhặt được mảnh tranh sáp thứ ba trên nền gạch.";break;
     case "M5_PAST_BOWL_BALL":h.bounds=new Rect(.40f,.75f,.07f,.07f);break;
     case "M5_PAST_COUGH":h.visibleAfterPuzzle="M5_SHARDS_READY";break;
     case "M5_READ_TOY_BOX":case "M5_EXAMINE_CLUES_IN_SHRINE":case "M6_HEAR_DREAM_WORDS":case "M6_VIEW_MARKED_MAP":
      h.artwork=null;h.visualClass="choice";h.sceneHotspot=false;
      if(h.id=="M5_READ_TOY_BOX")h.hiddenAfterPuzzle="M5_CHILD_BOX_READ";break;
    }
   }
  }
  public static void RefineAndPlayBatch(){
   var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
   foreach(var chapter in game.chapters.Where(c=>c.number>=5)){RefinePlaceholders(chapter.rooms);EditorUtility.SetDirty(chapter);}
   AssetDatabase.SaveAssets();Chapter56Verification.Verify();Chapter56PlayVerification.RunBatch();
  }
  static string BatchOutput(){var args=Environment.GetCommandLineArgs();int n=Array.IndexOf(args,"-fdOutput");return n>=0?args[n+1]:Path.Combine(Path.GetTempPath(),"FabricatedDawn-Chapter56Checks");}
  public static void RitualBatch()=>RitualPovVerification.RunAt(BatchOutput());
  public static void SoundBatch(){SessionState.SetString("FabricatedDawn.SoundPlay.Output",BatchOutput());SoundPlayVerification.Run();}
  public static void ApplyBatch(){
   try{Apply();Chapter56Verification.Verify();CampaignVerification.Verify();SceneArtVerification.Verify();SoundSetup.Verify();CharacterSetup.Verify();AssetDatabase.SaveAssets();Debug.Log("CHAPTER56_BATCH_VERIFIED");EditorApplication.Exit(0);}catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
  }
 }
}
