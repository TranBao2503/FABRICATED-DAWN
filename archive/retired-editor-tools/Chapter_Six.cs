using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static FabricatedDawn.CaseFile.Editor.ChapterFiveSetup; // dùng chung hàm tạo hotspot và test

namespace FabricatedDawn.CaseFile.Editor
{
    public static class ChapterSixSetup
    {
        const string Data = "Assets/FabricatedDawn/Data/ChapterSix";
        public const string ContentPath = Data + "/ChapterSix.asset";
        public const string ScenePath = "Assets/FabricatedDawn/Development/LegacyScenes/ChapterSix.unity";

        static readonly List<AdventureRoom> rooms = new List<AdventureRoom>();
        static readonly List<ClueDefinition> clues = new List<ClueDefinition>();
        static readonly List<DialogueDefinition> dialogues = new List<DialogueDefinition>();

        // Mở riêng Màn 6 để thử nhanh, không cần chơi lại Màn 5.
        [MenuItem("Tools/Fabricated Dawn/Màn 6/Chuẩn bị và mở Lời báo mộng")]
        public static void Open()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi chuẩn bị màn.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Data);
            AssetDatabase.Refresh();
            // Use the existing imported sprites without changing Chapter One import settings.

            var content = AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ContentPath);
            if (content == null)
            {
                content = ScriptableObject.CreateInstance<AdventureDefinition>();
                AssetDatabase.CreateAsset(content, ContentPath);
            }

            content.contentId = "fabricated-dawn-chapter-six-v1";
            content.startRoomId = "M6_DREAM_SHRINE";
            content.isStoryDemo = true; // Standalone story preview with its own content-scoped checkpoint.
            content.plannedChapterCount = 8;
            content.completionPuzzleId = "";
            content.items = new ItemDefinition[0];
            content.initialItems = new ItemDefinition[0];

            var allRooms = new List<AdventureRoom>();
            var allClues = new List<ClueDefinition>();
            var allDialogues = new List<DialogueDefinition>();
            Build(allRooms, allClues, allDialogues);
            content.rooms = allRooms.ToArray();
            content.clues = allClues.ToArray();
            content.dialogues = allDialogues.ToArray();
            content.initiallyUnlockedRooms = content.rooms.Select(r => r.id).ToArray();
            content.initialObjective = "Màn 6: Lắng nghe lời nhắc trong giấc mơ và đối chiếu với sơ đồ nhà quá khứ.";
            content.objectiveUpdates = Objectives();
            EditorUtility.SetDirty(content);

            if (!File.Exists(ScenePath) && !AssetDatabase.CopyAsset("Assets/FabricatedDawn/Development/LegacyScenes/StoryDemo.unity", ScenePath))
                throw new IOException("Thiếu scene mẫu StoryDemo.");

            var scene = EditorSceneManager.OpenScene(ScenePath);
            var ui = UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if (ui == null) throw new InvalidOperationException("Scene thiếu giao diện.");
            ui.content = content;
            EditorUtility.SetDirty(ui);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            // Standalone Editor preview. Keep Opening first in Build Settings.

            AssetDatabase.SaveAssets();
            Verify();
            Debug.Log("CHAPTER_SIX_READY: " + ScenePath);
        }

        internal static void Build(List<AdventureRoom> targetRooms, List<ClueDefinition> targetClues, List<DialogueDefinition> targetDialogues)
        {
            rooms.Clear();
            clues.Clear();
            dialogues.Clear();
            BuildChapter6();
            targetRooms.AddRange(rooms);
            targetClues.AddRange(clues);
            targetDialogues.AddRange(dialogues);
        }

        internal static AdventureObjective[] Objectives() => new[]
        {
            Obj("M6_DREAM_GUESSED", "Đã đối chiếu lời nhắc trong giấc mơ với sơ đồ nhà quá khứ. Chờ biến cố trong phòng thờ."),
            Obj("M6_BREACH_ESCAPED", "Phòng thờ mất bảo vệ tuyệt đối. Hướng tới chỗ giấu chứng cứ.")
        };

        static void BuildChapter6()
        {
            Clue("M6_DREAM_WORDS_CLUE", "Những từ lặp lại trong giấc mơ",
                "Hình tượng tổ tiên/Thổ địa chỉ vào vài món đồ, lặp những từ ngắn: “tủ”, “sau vách”, “dao” — cùng câu nói: \"Con đàn bà điên đó sắp đến rồi!\" \"Đến rồi!\"");
            Clue("M6_MAP_MARKED_CLUE", "Vị trí cần tới trên sơ đồ nhà quá khứ",
                "Đối chiếu từ khóa với sơ đồ căn nhà quá khứ đã đánh dấu khu vực cần tìm ở Màn 7 (khu vực sau vách / tủ ẩn).");
            Clue("M6_BREACH_CLUE", "Phòng thờ mất bảo vệ tuyệt đối",
                "Tiếng ru chen vào giấc mơ; hình tượng trong phòng thờ bị xé/bẻ vặn. Lệ quỷ vượt ngưỡng vào tận bên trong.");

            TalkData("M6_ANCESTOR_DREAM", "Giấc mơ · Tổ tiên / Thổ địa",
                "“tủ”... “sau vách”... “dao”...",
                "\"Con đàn bà điên đó sắp đến rồi!\" \"Đến rồi!\"");

            var pickWall = Inspect("M6_MAP_WALL", "Đối chiếu: “sau vách” (Sơ đồ nhà quá khứ)", .20f, .44f, .22f, .16f,
                "Khớp từ khóa với sơ đồ nhà quá khứ: đánh dấu vị trí sau vách để tới ở Màn 7.");
            pickWall.solvesPuzzle = "M6_DREAM_GUESSED";
            pickWall.checkpointAfter = true;

            var pickCabinet = Inspect("M6_MAP_CABINET", "Đối chiếu: “tủ”", .46f, .44f, .18f, .16f,
                "Từ khóa ngắn “tủ” vang lại; nghe rõ lời nhắc ngắn và thử đối chiếu lại trên sơ đồ.");

            var pickKnife = Inspect("M6_MAP_KNIFE", "Đối chiếu: “dao”", .68f, .44f, .18f, .16f,
                "Từ khóa ngắn “dao” vang lại; nghe rõ lời nhắc ngắn và thử đối chiếu lại trên sơ đồ.");

            var breach = Inspect("M6_SHRINE_BREACH", "Tỉnh dậy: Hình tượng bị xé / bẻ vặn trong phòng thờ", .36f, .66f, .28f, .14f,
                "Tiếng ru xé toạc giấc mơ. Hình tượng trong phòng thờ bị bẻ vặn, lệ quỷ đã vượt ngưỡng ngay bên trong!");
            breach.requiredPuzzle = "M6_DREAM_GUESSED";
            breach.solvesPuzzle = "M6_BREACH_OCCURRED";
            breach.checkpointAfter = true;

            var dodgeFirstHit = Inspect("M6_DODGE_FIRST_STRIKE", "Né đòn tấn công đầu tiên trong phòng thờ", .65f, .57f, .26f, .115f,
                "Bạn tránh được đòn đầu tiên của lệ quỷ ngay trong phòng thờ. Từ đây không còn phòng trú chắc chắn.");
            dodgeFirstHit.requiredPuzzle = "M6_BREACH_OCCURRED";
            dodgeFirstHit.solvesPuzzle = "M6_BREACH_ESCAPED";
            dodgeFirstHit.checkpointAfter = true;

            var exitShrineToTarget = Go("M6_LEAVE_SHRINE_TO_M7_TARGET", "Rời phòng thờ · Hướng tới chỗ giấu chứng cứ (Màn 7) →", "M6_HALL_TO_M7", .40f, .83f, .40f, .10f);
            exitShrineToTarget.requiredPuzzle = "M6_BREACH_ESCAPED";

            var breachTrace = Read("M6_READ_BREACH_TRACE", "Ghi nhận dấu vết phòng thờ bị xâm nhập", "M6_BREACH_CLUE", "M6_BREACH_NOTED", .12f, .66f, .20f, .14f, null);
            breachTrace.visibleAfterPuzzle = "M6_BREACH_OCCURRED";

            Room("M6_DREAM_SHRINE", "Màn 6 · Giấc mơ trong phòng thờ & Sơ đồ quá khứ", "shrine-past",
                pickWall, pickCabinet, pickKnife, breach, dodgeFirstHit, exitShrineToTarget, breachTrace,
                Read("M6_HEAR_DREAM_WORDS", "Nghe lại lời nhắc ngắn trong giấc mơ", "M6_DREAM_WORDS_CLUE", "M6_HEARD_WORDS", .12f, .22f, .26f, .12f, null),
                Read("M6_VIEW_MARKED_MAP", "Xem sơ đồ đã đánh dấu cho Màn 7", "M6_MAP_MARKED_CLUE", "M6_VIEWED_MAP", .42f, .22f, .26f, .12f, null),
                Talk("M6_DREAM_VOICE", "Lắng nghe giọng nói trong giấc mơ", "M6_ANCESTOR_DREAM", .72f, .22f, .22f, .12f));

            Room("M6_HALL_TO_M7", "Hành lang sau khi phòng thờ sụp đổ · Chờ Màn 7", "hall-past",
                Inspect("M6_NO_SAFE_ROOM", "Nhận thức: Không còn phòng trú chắc chắn", .30f, .45f, .40f, .18f,
                    "Phòng thờ không còn là nơi trú ẩn an toàn. Lối dẫn tới chỗ giấu chứng cứ đã mở ra cho Màn 7."));
        }

        static AdventureRoom Room(string id, string title, string bg, params AdventureHotspot[] hotspots)
        {
            var r = new AdventureRoom
            {
                id = id,
                title = title,
                chapter = 6,
                subtitle = "MÀN 6 · LỜI BÁO MỘNG",
                presentBackground = BG(bg),
                pastBackground = BG(bg),
                hotspots = hotspots,
                placeholderColor = new Color(.23f, .24f, .21f)
            };
            foreach (var h in hotspots)
            {
                if (h.id == "M6_VIEW_MARKED_MAP") Place(h, Art("fd-081"), .438f, .45f, .105f, .12f, .45f);
                if (h.id == "M6_MAP_CABINET") h.bounds = new Rect(.46f, .585f, .18f, .078f);
                if (h.id == "M6_LEAVE_SHRINE_TO_M7_TARGET") h.bounds = new Rect(.38f, .83f, .30f, .10f);
            }
            rooms.Add(r);
            return r;
        }

        static void Clue(string id, string title, string body) => clues.Add(new ClueDefinition { id = id, title = title, body = body });
        static void TalkData(string id, string speaker, params string[] lines) => dialogues.Add(new DialogueDefinition { id = id, speaker = speaker, lines = lines });

        [MenuItem("Tools/Fabricated Dawn/Màn 6/Kiểm tra gameplay và checkpoint")]
        public static void Verify()
        {
            var c = AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ContentPath);
            if (c == null) throw new InvalidOperationException("Chưa có nội dung Màn 6. Hãy chạy menu Chuẩn bị trước.");
            var sandbox = AssetDatabase.LoadAssetAtPath<AdventureDefinition>("Assets/FabricatedDawn/Data/Sandbox/ToolkitAdventure.asset");
            var report = sandbox != null ? ToolkitVerification.Run(sandbox) : new VerificationReport();

            Check(report, "Content validates", () =>
            {
                var errors = AdventureValidator.Errors(c);
                Require(errors.Count == 0, string.Join("; ", errors));
            });

            Check(report, "M6 dream clue, shrine breach, and escape unlock M7 path", () =>
            {
                var s = new AdventureSession(c);
                Require(s.CurrentRoom.id == "M6_DREAM_SHRINE");
                Require(!s.Interact("M6_READ_BREACH_TRACE").succeeded);
                Require(!s.Interact("M6_SHRINE_BREACH").succeeded);
                Act(s, "M6_MAP_WALL");
                Act(s, "M6_SHRINE_BREACH");
                Require(!s.Interact("M6_LEAVE_SHRINE_TO_M7_TARGET").succeeded);
                Act(s, "M6_DODGE_FIRST_STRIKE");
                Act(s, "M6_LEAVE_SHRINE_TO_M7_TARGET");
                Require(s.CurrentRoom.id == "M6_HALL_TO_M7");
            });

            Directory.CreateDirectory("Assets/FabricatedDawn/Reports");
            File.WriteAllText("Assets/FabricatedDawn/Reports/chapter-six-checks.json", JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();
            if (report.failed.Count > 0) throw new InvalidOperationException(string.Join("\n", report.failed));
            Debug.Log("CHAPTER_SIX_VERIFIED: " + report.passed.Count + " passed, 0 failed.");
        }
    }
}
