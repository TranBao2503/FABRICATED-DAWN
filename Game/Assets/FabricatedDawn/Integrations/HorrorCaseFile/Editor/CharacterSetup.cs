using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class CharacterSetup
    {
        public const string Root="Assets/FabricatedDawn/Art/Characters",BankPath=Root+"/CharacterLibrary.asset";
        [MenuItem("Tools/Fabricated Dawn/Characters/Import approved characters")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play before character setup.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("An open scene has unsaved changes.");
            var previous=EditorSceneManager.GetActiveScene().path;
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(var path in Directory.GetFiles(Root,"*.png",SearchOption.AllDirectories)){
                var importer=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.spritePixelsPerUnit=100;
                importer.maxTextureSize=2048;importer.filterMode=FilterMode.Bilinear;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var bank=AssetDatabase.LoadAssetAtPath<CaseFileCharacterLibrary>(BankPath);
            if(bank==null){bank=ScriptableObject.CreateInstance<CaseFileCharacterLibrary>();AssetDatabase.CreateAsset(bank,BankPath);}
            bank.characters=new[]{Character("Bia","Bia"),Character("Băng","Bang"),Character("Bảo","Bao")};
            bank.smilingGhost=Sprite("Spirits/smiling-ghost.png");bank.smilingGhostBack=Sprite("Spirits/smiling-ghost-back.png");EditorUtility.SetDirty(bank);AssetDatabase.SaveAssets();
            var campaign=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            foreach(var chapter in campaign.chapters){
                var scene=EditorSceneManager.OpenScene(chapter.scenePath);var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                if(ui==null)throw new InvalidOperationException("Missing active UI: "+chapter.scenePath);
                ui.characterLibrary=bank;EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Verify();CampaignVerification.Verify();SceneArtVerification.Verify();
            EditorSceneManager.OpenScene(string.IsNullOrEmpty(previous)?CampaignSetup.OpeningScene:previous);
        }
        static CaseFileCharacterArt Character(string tag,string folder)=>new CaseFileCharacterArt{tag=tag,
            neutral=Sprite(folder+"/neutral.png"),talk=Sprite(folder+"/talk.png"),uneasy=Sprite(folder+"/uneasy.png"),
            startled=Sprite(folder+"/startled.png"),ritualBack=Sprite(folder+"/ritual-back.png"),flee=Sprite(folder+"/flee.png"),seatedMeal=Sprite(folder+"/seated-meal.png")};
        static Sprite Sprite(string path){var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/"+path);if(sprite==null)throw new InvalidOperationException("Missing character sprite: "+path);return sprite;}
        public static void Verify()
        {
            var bank=AssetDatabase.LoadAssetAtPath<CaseFileCharacterLibrary>(BankPath);
            if(bank==null||bank.smilingGhost==null||bank.smilingGhostBack==null||bank.characters.Length!=3)throw new InvalidOperationException("Character library incomplete");
            foreach(var tag in new[]{"Bia","Băng","Bảo"}){
                var c=bank.Find(tag);if(c==null||new[]{c.neutral,c.talk,c.uneasy,c.startled,c.ritualBack,c.flee,c.seatedMeal}.Any(s=>s==null))throw new InvalidOperationException("Missing poses: "+tag);
            }
            var campaign=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignSetup.CampaignPath);
            foreach(var chapter in campaign.chapters){EditorSceneManager.OpenScene(chapter.scenePath);if(UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>().characterLibrary!=bank)throw new InvalidOperationException("Missing scene character library");}
            Debug.Log("CHARACTERS_VERIFIED: 21 approved human sprites, selected smiling ghost, 5 active scenes");
        }
    }
}
