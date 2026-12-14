using System;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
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
        public static void Open5()=>OpenChapter(5);
        [MenuItem("Tools/Fabricated Dawn/Game/Mở Chapter 6")]
        public static void Open6()=>OpenChapter(6);

        static void OpenChapter(int number)
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi mở scene.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var game = AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath);
            if (game == null) throw new InvalidOperationException("Chưa có Game.asset; chạy migration một lần từ nội dung hiện có.");
            ConfigureBuild(game);
            EditorSceneManager.OpenScene(game.chapters.Single(c => c.number == number).scenePath);
        }

        // One-time migration. Existing chapter assets are never regenerated or overwritten.
        public static void Migrate()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi tách màn.");
            if (AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath) != null)
                throw new InvalidOperationException("Các chapter đã tồn tại; không ghi đè dữ liệu đang phát triển.");
            var source = AssetDatabase.LoadAssetAtPath<AdventureDefinition>(RushFourSetup.ContentPath);
            if (source == null) throw new InvalidOperationException("Thiếu nội dung hiện có để tách màn.");
            var errors = AdventureValidator.Errors(source);
            if (errors.Count > 0) throw new InvalidOperationException(string.Join("; ", errors));
            if (source.rooms.Any(r => r.chapter < 1 || r.chapter > 4)) throw new InvalidOperationException("Unexpected chapter outside the existing M1–4 scope.");

            ArchiveLegacyScenes();
            Directory.CreateDirectory(Root + "/Shared");
            for (int n=0;n<=4;n++) Directory.CreateDirectory(Folder(n));
            AssetDatabase.Refresh();
            var settings = ScriptableObject.CreateInstance<AdventureDefinition>();
            EditorUtility.CopySerialized(source,settings);
            settings.name="GameSettings";
            settings.rooms=Array.Empty<AdventureRoom>(); settings.clues=Array.Empty<ClueDefinition>(); settings.dialogues=Array.Empty<DialogueDefinition>();
            AssetDatabase.CreateAsset(settings,Root+"/Shared/GameSettings.asset");
            var game=ScriptableObject.CreateInstance<AdventureCampaignDefinition>();
            game.name="Game"; game.settings=settings;
            game.chapters=new AdventureChapterDefinition[5];
            var entries=EntryStates(source);
            var names=new[]{"Mở đầu","Những ngày ở trọ","Người thứ năm","Chuyện nhà chủ cũ","Cánh cửa trở về"};
            for(int n=0;n<=4;n++) {
                var chapter=ScriptableObject.CreateInstance<AdventureChapterDefinition>();
                chapter.number=n; chapter.title=names[n];
                chapter.name=n==0?"Opening":"Chapter"+n.ToString("00");
                chapter.scenePath=Folder(n)+"/"+chapter.name+".unity";
                chapter.entryRoomId=entries[n].CurrentRoom.id;
                chapter.editorPreviewCheckpoint=entries[n].Story.CaptureCheckpoint();
                chapter.rooms=source.rooms.Where(r=>Owner(r)==n).ToArray();
                chapter.dialogues=source.dialogues.Where(d=>DialogueOwner(source,d.id)==n).ToArray();
                chapter.clues=source.clues.Where(c=>ClueOwner(source,c.id)==n).ToArray();
                AssetDatabase.CreateAsset(chapter,Folder(n)+"/"+chapter.name+".asset");
                game.chapters[n]=chapter;
            }
            AssetDatabase.CreateAsset(game,CampaignPath);
            AssetDatabase.SaveAssets();
            FinishSceneSetup();
        }

        // Resume scene wiring after an interrupted migration without replacing any chapter content.
        public static void FinishSceneSetup()
        {
            for(int n=0;n<=4;n++) {
                var game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath);
                if(game==null||game.chapters.Length!=5)throw new InvalidOperationException("Incomplete chapter assets.");
                var scenePath=game.chapters[n].scenePath;
                if (!File.Exists(scenePath)&&!AssetDatabase.CopyAsset(RushFourSetup.ScenePath,scenePath)) throw new IOException("Could not create chapter scene.");
                var scene=EditorSceneManager.OpenScene(scenePath);
                // Opening another scene can unload assets that were only referenced by Editor local variables.
                game=AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath);
                var chapter=game.chapters[n];
                var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
                if(ui==null) throw new InvalidOperationException("Missing existing game UI.");
                if(ui.campaign!=null&&(ui.campaign!=game||ui.chapter!=chapter))throw new InvalidOperationException("Scene belongs to different content.");
                ui.content=null; ui.campaign=game; ui.chapter=chapter;
                ui.gameObject.name=chapter.name;
                // The disabled toolkit controller is only a legacy component, not a second game.
                var old=ui.GetComponent<AdventureUI>(); if(old!=null) UnityEngine.Object.DestroyImmediate(old);
                EditorUtility.SetDirty(ui); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            }
            ConfigureBuild(AssetDatabase.LoadAssetAtPath<AdventureCampaignDefinition>(CampaignPath)); AssetDatabase.SaveAssets();
            CampaignVerification.Verify();
            EditorSceneManager.OpenScene(OpeningScene);
            Debug.Log("GAME_CHAPTERS_READY: Opening + Chapter01–04; no new story, art or audio.");
        }

        static int Owner(AdventureRoom room) => room.id=="RUSH_INTRO"?0:room.chapter;
        static int DialogueOwner(AdventureDefinition source,string id) {
            var room=source.rooms.FirstOrDefault(r=>r.hotspots.Any(h=>h.dialogueId==id));
            return room!=null?Owner(room):Fallback(id);
        }
        static int ClueOwner(AdventureDefinition source,string id) {
            var room=source.rooms.FirstOrDefault(r=>r.hotspots.Any(h=>h.clueId==id));
            if(room!=null)return Owner(room);
            var dialogue=source.dialogues.FirstOrDefault(d=>d.clueOnComplete==id);
            return dialogue!=null?DialogueOwner(source,dialogue.id):Fallback(id);
        }
        static int Fallback(string id) => id.StartsWith("M4_")?4:id.StartsWith("M3_")?3:id.StartsWith("DEMO_")?2:1;

        internal static AdventureSession[] EntryStates(AdventureDefinition content) {
            var opening=new AdventureSession(content);
            var first=new AdventureSession(content); Act(first,"RUSH_INTRO_NEXT");
            var second=RushFourVerification.AtEvening(content); Act(second,"M1_NEXT_EVENING");
            Act(second,"M1_END_GROUP");while(second.ActiveDialogue!=null)second.AdvanceDialogue(); Act(second,"M1_TO_M2");
            var original=new[]{opening,first,second,RushFourVerification.Morning(content),RushFourVerification.Loop(content)};
            return content.Room("M5_PAST_DINING")==null?original:original.Concat(Chapter56Setup.EntryStates(content)).ToArray();
        }
        static void Act(AdventureSession session,string id) {
            var result=session.Interact(id);if(!result.succeeded)throw new InvalidOperationException(id+": "+result.message);
        }

        public static void ConfigureBuild(AdventureCampaignDefinition game) {
            var active=game.chapters.Select(c=>new EditorBuildSettingsScene(c.scenePath,true)).ToArray();
            EditorBuildSettings.scenes=active.Concat(EditorBuildSettings.scenes.Where(s=>!active.Any(a=>a.path==s.path)).Select(s=>new EditorBuildSettingsScene(s.path,false))).ToArray();
        }

        static void ArchiveLegacyScenes() {
            const string old="Assets/FabricatedDawn/Scenes";
            if(!AssetDatabase.IsValidFolder(old)) throw new IOException("Missing legacy scene folder.");
            var project=Path.GetFullPath("Assets/FabricatedDawn").TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
            foreach(var path in new[]{old,LegacyScenes})
                if(!Path.GetFullPath(path).StartsWith(project,StringComparison.OrdinalIgnoreCase))throw new IOException("Scene path escapes project.");
            if(Directory.Exists(LegacyScenes))throw new IOException("Legacy archive already exists.");
            Directory.CreateDirectory("Assets/FabricatedDawn/Development"); AssetDatabase.Refresh();
            var error=AssetDatabase.MoveAsset(old,LegacyScenes);
            if(!string.IsNullOrEmpty(error))throw new IOException(error);
        }
    }
}
