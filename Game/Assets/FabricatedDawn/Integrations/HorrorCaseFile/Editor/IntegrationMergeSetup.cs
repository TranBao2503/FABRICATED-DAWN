using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace FabricatedDawn.CaseFile.Editor
{
    public static class IntegrationMergeSetup
    {
        static string Output { get { var args=Environment.GetCommandLineArgs();int n=Array.IndexOf(args,"-fdOutput");return n>=0?args[n+1]:Path.Combine(Path.GetTempPath(),"FabricatedDawn-IntegratedPOV"); } }
        public static void PrepareBatch()
        {
            try { Apply(); FullCampaignSetup.Configure(); Chapter56Verification.Verify(); SoundSetup.Verify(); CharacterSetup.Verify(); SceneArtVerification.Verify(); EditorSceneManager.OpenScene(CampaignSetup.OpeningScene); AssetDatabase.SaveAssets(); Debug.Log("FULLGAME_LOCAL_POV_PREPARED"); EditorApplication.Exit(0); }
            catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
        }
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before integrating.");
            var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            if(game==null||game.chapters.Length!=9)throw new InvalidOperationException("Expected Opening + 8 chapters.");
            var bank=AssetDatabase.LoadAssetAtPath<CaseFileSoundLibrary>("Assets/FabricatedDawn/Audio/Settings/CaseFileSounds.asset");
            var actors=AssetDatabase.LoadAssetAtPath<CaseFileCharacterLibrary>("Assets/FabricatedDawn/Art/Characters/CharacterLibrary.asset");
            if(bank==null||actors==null)throw new InvalidOperationException("Missing preserved sound or character library.");
            var five=game.chapters.Single(c=>c.number==5);var six=game.chapters.Single(c=>c.number==6);
            AdventureHotspot H(AdventureChapterDefinition c,string id)=>c.rooms.SelectMany(r=>r.hotspots).Single(h=>h.id==id);
            var ward=game.settings.items.Single(i=>i.id=="RUSH_WARD");
            foreach(var c in new[]{five,six})foreach(var room in c.rooms)room.pastOnly=true;
            foreach(var id in new[]{"M5_CHOICE_RETURN","M5_CHOICE_LEAVE","M5_CHOICE_HARM"}){
                var h=H(five,id);h.visibleAfterPuzzle="M5_CHILD_BOX_READ";h.requiredPuzzle="M5_CHILD_BOX_READ";
                h.childDisposition=id.EndsWith("RETURN")?ChildDisposition.Return:id.EndsWith("HARM")?ChildDisposition.Harm:ChildDisposition.Leave;
                if(h.childDisposition==ChildDisposition.Harm)h.item=ward;
            }
            var read=H(five,"M5_READ_TOY_BOX");read.requiredPuzzle="M5_TOY_BOX_OPENED";
            var voice=H(six,"M6_DREAM_VOICE");voice.hiddenAfterPuzzle="M6_DREAM";voice.visualClass="choice";voice.sceneHotspot=false;
            six.dialogues.Single(d=>d.id==voice.dialogueId).puzzleOnComplete="M6_DREAM";
            foreach(var h in six.rooms.SelectMany(r=>r.hotspots).Where(h=>h.id.StartsWith("M6_MAP_"))){
                h.requiredPuzzle="M6_DREAM";h.visibleAfterPuzzle="M6_DREAM";h.hiddenAfterPuzzle="M6_DREAM_GUESSED";h.visualClass="choice";h.sceneHotspot=false;
            }
            var breach=H(six,"M6_SHRINE_BREACH");breach.breaksSanctuary=true;breach.visibleAfterPuzzle="M6_DREAM_GUESSED";breach.hiddenAfterPuzzle="M6_BREACH_OCCURRED";
            H(six,"M6_LEAVE_SHRINE_TO_M7_TARGET").checkpointAfter=true;
            foreach(var id in new[]{"M6_SHRINE_BREACH","M6_DODGE_FIRST_STRIKE","M6_LEAVE_SHRINE_TO_M7_TARGET"}){H(six,id).visualClass="choice";H(six,id).sceneHotspot=false;}
            EditorUtility.SetDirty(five);EditorUtility.SetDirty(six);AssetDatabase.SaveAssets();
            // Rebuild only earned preview snapshots, never room layouts or artwork.
            var content=game.CreateContent();try{
                var state=RushFourVerification.Past(content);FullCampaignSetup.Route(state,FullCampaignSetup.EndFour);
                five.editorPreviewCheckpoint=state.CaptureCheckpoint();
                FullCampaignSetup.Route(state,FullCampaignSetup.Five);six.editorPreviewCheckpoint=state.CaptureCheckpoint();
                FullCampaignSetup.Route(state,FullCampaignSetup.Six);var seven=game.chapters.Single(c=>c.number==7);seven.editorPreviewCheckpoint=state.CaptureCheckpoint();EditorUtility.SetDirty(seven);
            }finally{UnityEngine.Object.DestroyImmediate(content);}
            EditorUtility.SetDirty(five);EditorUtility.SetDirty(six);AssetDatabase.SaveAssets();
            foreach(var chapter in game.chapters){
                var scene=EditorSceneManager.OpenScene(chapter.scenePath);var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                ui.audioLibrary=bank;ui.characterLibrary=actors;EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            CampaignSetup.ConfigureBuild(game);AssetDatabase.SaveAssets();
        }
        public static void RitualBatch()=>RitualPovVerification.RunAt(Output);
        public static void OpenForReview(){EditorSceneManager.OpenScene(CampaignSetup.OpeningScene);EditorApplication.ExecuteMenuItem("Window/General/Game");EditorApplication.isPlaying=true;}
    }
}
