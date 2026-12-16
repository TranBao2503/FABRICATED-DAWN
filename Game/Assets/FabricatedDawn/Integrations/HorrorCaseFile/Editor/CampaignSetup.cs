using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class CampaignSetup
    {
        public const string Root = "Assets/FabricatedDawn/Chapters";
        public const string CampaignPath = Root + "/Game.asset";
        public const string LegacyScenes = "Assets/FabricatedDawn/Development/LegacyScenes";
        public const string LegacyCampaignFixture = "Assets/FabricatedDawn/Development/Fixtures/PreSplitCampaign.asset";
        public const string UnifiedBackgrounds = "Assets/FabricatedDawn/Art/RushFour";
        public const string OpeningScene = Root + "/Opening/Opening.unity";
        public static string Folder(int number) => Root + "/" + (number == 0 ? "Opening" : "Chapter" + number.ToString("00"));

        [MenuItem("Tools/Fabricated Dawn/Game/Mở game")]
        public static void Open() => OpenChapter(0);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 1")]
        public static void Open1() => OpenChapter(1);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 2")]
        public static void Open2() => OpenChapter(2);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 3")]
        public static void Open3() => OpenChapter(3);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 4")]
        public static void Open4() => OpenChapter(4);

        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 5")]
        public static void Open5() => OpenChapter(5);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 6")]
        public static void Open6() => OpenChapter(6);

        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 7")]
        public static void Open7() => OpenChapter(7);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 8")]
        public static void Open8() => OpenChapter(8);

        static void OpenChapter(int number)
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi mở scene.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var game = AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath);
            if (game == null) throw new InvalidOperationException("Không tìm thấy campaign Game.asset.");
            ConfigureBuild(game);
            EditorSceneManager.OpenScene(game.chapters.Single(c => c.number == number).scenePath);
        }

        internal static AdventureSession[] EntryStates(AdventureDefinition content) {
            var opening=new AdventureSession(content);
            var first=new AdventureSession(content); Act(first,"RUSH_INTRO_NEXT");
            var second=RushFourVerification.AtEvening(content); Act(second,"M1_NEXT_EVENING");
            Act(second,"M1_END_GROUP");while(second.ActiveDialogue!=null)second.AdvanceDialogue(); Act(second,"M1_TO_M2");
            return new[]{opening,first,second,RushFourVerification.Morning(content),RushFourVerification.Loop(content)};
        }
        static void Act(AdventureSession session,string id) {
            var result=session.Interact(id);if(!result.succeeded)throw new InvalidOperationException(id+": "+result.message);
        }

        public static void ConfigureBuild(AdventureCampaignDefinition game) {
            var active=game.chapters.Select(c=>new EditorBuildSettingsScene(c.scenePath,true)).ToArray();
            EditorBuildSettings.scenes = active;
        }

    }
}
