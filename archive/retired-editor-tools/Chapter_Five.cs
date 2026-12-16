using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FabricatedDawn.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FabricatedDawn.CaseFile.Editor
{
    public static class ChapterFiveSetup
    {
        const string Data = "Assets/FabricatedDawn/Data/ChapterFive";
        const string ArtRoot = "Assets/FabricatedDawn/Art/RushFour";
        public const string ContentPath = Data + "/ChapterFive.asset";
        public const string ScenePath = "Assets/FabricatedDawn/Development/LegacyScenes/ChapterFive.unity";

        static ItemDefinition toyShard1, toyShard2, toyShard3, toyBoxKey, wardCharm, husbandLetter, cassetteTape;
        static readonly List<AdventureRoom> rooms = new List<AdventureRoom>();
        static readonly List<ClueDefinition> clues = new List<ClueDefinition>();
        static readonly List<DialogueDefinition> dialogues = new List<DialogueDefinition>();

        [MenuItem("Tools/Fabricated Dawn/Màn 5/Chuẩn bị và mở Những người chưa đi")]
        public static void Open()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Dừng Play trước khi chuẩn bị màn.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Data);
            AssetDatabase.Refresh();
            // Use the existing imported sprites without changing Chapter One import settings.

            toyShard1 = Item("M5_SHARD_1", "Mảnh tranh sáp 1 (góc tủ đồ chơi)", "Mảnh tranh bút sáp vẽ nét góc ngủ và chỗ giấu đồ chơi.", "fragment1");
            toyShard2 = Item("M5_SHARD_2", "Mảnh tranh sáp 2 (dưới chạn gỗ)", "Mảnh tranh bút sáp nét xanh-đỏ chỉ đường vào góc ngủ.", "fragment2");
            toyShard3 = Item("M5_SHARD_3", "Mảnh tranh sáp 3 (sau ghế bàn ăn)", "Mảnh tranh bút sáp hoàn chỉnh nét vẽ chiếc hộp cũ.", "fragment3");
            toyBoxKey = Item("M5_TOY_KEY", "Chìa khóa hộp cũ của bé", "Chìa nhỏ mở chiếc hộp cũ giấu đồ chơi ở góc ngủ.", "fd-022");
            wardCharm = Item("M5_WARD_CHARM", "Bùa trấn sắc đỏ", "Vật trấn có thể gây tổn thương cho vong nhi nếu sử dụng.", "fd-026");
            husbandLetter = Item("M5_HUSBAND_LETTER", "Thư chưa gửi của người chồng", "Bức thư chưa gửi nhắc tới mẹ ruột, người họ hàng và một ngăn giấu khác.", "fd-010");
            cassetteTape = Item("M5_CASSETTE", "Băng cassette cũ", "Cuộn băng trong ngăn tủ của người chồng ghi lại lời nhắc mơ hồ.", "tape-front");

            var content = AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ContentPath);
            if (content == null)
            {
                content = ScriptableObject.CreateInstance<AdventureDefinition>();
                AssetDatabase.CreateAsset(content, ContentPath);
            }

            content.contentId = "fabricated-dawn-chapter-five-v1";
            content.startRoomId = "M5_PAST_DINING";
            content.isStoryDemo = true; // Standalone story preview with its own content-scoped checkpoint.
            content.plannedChapterCount = 8;
            content.completionPuzzleId = "";
            content.items = new[] { toyShard1, toyShard2, toyShard3, toyBoxKey, wardCharm, husbandLetter, cassetteTape };
            content.initialItems = new[] { wardCharm };

            rooms.Clear();
            clues.Clear();
            dialogues.Clear();

            BuildChapter5();
            // Nối phòng Màn 6 để chơi hết Màn 5 thì đi tiếp được.
            ChapterSixSetup.Build(rooms, clues, dialogues);

            content.rooms = rooms.ToArray();
            content.clues = clues.ToArray();
            content.dialogues = dialogues.ToArray();
            content.initiallyUnlockedRooms = content.rooms.Select(r => r.id).ToArray();
            content.initialObjective = "Màn 5: Tìm đủ 3 mảnh tranh sáp, mở hộp đồ chơi của bé và ngăn kéo của chồng.";
            content.objectiveUpdates = new[]
            {
                Obj("M5_SHARDS_READY", "Đã đủ 3 mảnh tranh sáp: tới góc ngủ tìm chìa và mở hộp cũ của bé."),
                Obj("M5_TOY_DECIDED", "Đã xử lý đồ chơi của bé. Nếu chưa, hãy mở ngăn kéo khóa của người chồng bằng mã từ lịch và ảnh cũ."),
                Obj("M5_HUSBAND_OPENED", "Đã đọc thư và nghe băng. Tiếng ru vang gần: nấp và rút về phòng thờ!"),
                Obj("M5_FLED_TO_SHRINE", "Đã thoát tiếng ru. Về phòng thờ đối chiếu thư, sổ và băng."),
                Obj("M5_SHRINE_CLUE", "Đã đối chiếu xong. Nghỉ lại trong phòng thờ để sang Màn 6.")
            }.Concat(ChapterSixSetup.Objectives()).ToArray();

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
            Debug.Log("CHAPTER_FIVE_READY: " + ScenePath);
        }

        static void BuildChapter5()
        {
            Clue("M5_PAST_TRACES_CLUE", "Dấu vết rõ ràng trong nhà quá khứ",
                "Chiếc bát nhỏ mẻ miệng nằm ngay trên chạn gỗ cũ; quả bóng đỏ lăn sát góc phòng bé; tiếng ho khan vang từ hành lang cạnh phòng làm việc.");
            Clue("M5_CHILD_BOX_CLUE", "Sổ sốt, vỏ thuốc và mảnh ảnh gia đình",
                "Bên trong hộp cũ có sổ ghi những ngày bé bị sốt cao, vỏ thuốc đã bóc và một mảnh ảnh gia đình bị xé lệch.");
            Clue("M5_CHOICE_RETURN_CLUE", "Đã trả đồ cho bé",
                "Vong nhi chỉ thoáng hiện, không tấn công. Nhóm đã trả đồ cho bé.");
            Clue("M5_CHOICE_LEAVE_CLUE", "Đã để yên đồ chơi",
                "Vong nhi chỉ thoáng hiện, không tấn công. Nhóm để nguyên đồ của bé.");
            Clue("M5_HUSBAND_SECRET_CLUE", "Thư chưa gửi và băng cassette",
                "Bức thư chưa gửi nhắc về mẹ ruột, một người trong dòng họ và lời dặn cất giấu một ngăn bí mật; băng cassette có đoạn nhiễu lạ.");
            Clue("M5_SHRINE_CLUE_CLUE", "Lời nhắc về ngăn giấu khác",
                "Trong phòng thờ, đối chiếu thư, sổ và băng cho thấy tên người thuộc dòng họ cùng lời nhắc tới một ngăn giấu khác chưa lộ diện.");

            TalkData("M5_GHOST_CHILD_HELP", "Vong nhi",
                "Vong nhi nhìn vào mảnh ảnh cũ rồi chỉ tay về phía hành lang sâu và vách ngăn.",
                "Ánh mắt bé dịu lại; về sau bé có thể chỉ đường cho nhóm.");
            TalkData("M5_GHOST_HUSBAND_WARN", "Vong nam",
                "Bóng người đàn ông hiện lên chớp nhoáng khi đoạn thư nhắc tới mẹ ruột bị lật mở.",
                "Lối đi bị dội một luồng khí lạnh đẩy lùi: Đừng động vào những gì không thuộc về các người.");

            // ---- Nhà quá khứ: chạn gỗ & bàn ăn ----
            var shard1 = H("M5_PICK_SHARD_1", "Nhặt mảnh tranh sáp (trên chạn gỗ)", InteractionKind.Pickup, .18f, .42f, .12f, .12f,
                "Nhặt được mảnh tranh sáp thứ nhất cạnh chiếc bát nhỏ trên chạn gỗ.");
            shard1.item = toyShard1; shard1.artwork = toyShard1.icon; shard1.solvesPuzzle = "M5_SHARD_1";

            var shard2 = H("M5_PICK_SHARD_2", "Nhặt mảnh tranh sáp (gần bàn ăn)", InteractionKind.Pickup, .45f, .65f, .12f, .12f,
                "Nhặt được mảnh tranh sáp thứ hai kẹt dưới mép bàn ăn.");
            shard2.item = toyShard2; shard2.artwork = toyShard2.icon; shard2.solvesPuzzle = "M5_SHARD_2";

            var shard3 = H("M5_PICK_SHARD_3", "Nhặt mảnh tranh sáp (gần cửa phòng bé)", InteractionKind.Pickup, .63f, .48f, .12f, .12f,
                "Nhặt được mảnh tranh sáp thứ ba rơi gần ngưỡng cửa phòng nhỏ của bé.");
            shard3.item = toyShard3; shard3.artwork = toyShard3.icon; shard3.solvesPuzzle = "M5_SHARD_3";

            var mergeShards = Inspect("M5_MERGE_SHARDS", "Ghép 3 mảnh tranh bút sáp", .50f, .36f, .22f, .10f,
                "Ba mảnh tranh sáp khớp lại, vẽ rõ góc ngủ và chiếc hộp nhỏ của bé cùng chìa khóa đặt cạnh.");
            mergeShards.requiredPuzzles = new[] { "M5_SHARD_1", "M5_SHARD_2", "M5_SHARD_3" };
            mergeShards.solvesPuzzle = "M5_SHARDS_READY";

            Place(shard1, toyShard1.icon, .324f, .390f, .055f, .094f, .50f);
            Place(shard2, toyShard2.icon, .285f, .711f, .075f, .118f, .5f);
            Place(shard3, toyShard3.icon, .654f, .707f, .062f, .094f, .45f);
            mergeShards.bounds = new Rect(.07f, .718f, .175f, .11f);
            Room("M5_PAST_DINING", "Nhà quá khứ · Chạn gỗ & Bàn ăn", "kitchen-past",
                shard1, shard2, shard3, mergeShards,
                Read("M5_PAST_BOWL_BALL", "Bát nhỏ trên chạn & bóng đỏ", "M5_PAST_TRACES_CLUE", "M5_PAST_TRACES", .22f, .25f, .16f, .16f, Art("fd-004")),
                Inspect("M5_PAST_COUGH", "Lắng nghe tiếng ho", .52f, .20f, .18f, .12f, "[Phụ đề âm thanh] Tiếng ho khan vang rõ từ phía sau hành lang, kèm tiếng ghế dịch chuyển."),
                Go("M5_TO_CHILD_ROOM", "Vào phòng nhỏ của bé →", "M5_BEDROOM_1_PAST", .78f, .28f, .18f, .42f),
                Go("M5_TO_STUDY", "Sang phòng làm việc của chồng →", "M5_BEDROOM_2_PAST", .02f, .32f, .14f, .40f),
                Go("M5_TO_SHRINE_SAFE", "Về phòng thờ →", "M5_SHRINE_M5", .40f, .78f, .22f, .12f));

            // ---- Phòng của bé ----
            var pickBoxKey = H("M5_PICK_TOY_KEY", "Nhặt chìa khóa hộp cũ", InteractionKind.Pickup, .22f, .58f, .10f, .10f,
                "Nhặt được chiếc chìa khóa nhỏ đúng như nét vẽ trên tranh sáp.");
            pickBoxKey.item = toyBoxKey; pickBoxKey.artwork = toyBoxKey.icon;
            pickBoxKey.requiredPuzzle = "M5_SHARDS_READY";
            pickBoxKey.lockedResponse = "Cần ghép đủ 3 mảnh tranh bút sáp trước khi tìm chìa mở hộp.";

            var openToyBox = H("M5_OPEN_TOY_BOX", "Mở hộp cũ bằng chìa khóa", InteractionKind.UseItem, .36f, .56f, .16f, .14f,
                "Hộp cũ bật mở. Bên trong có sổ ghi những ngày bé bị sốt, vỏ thuốc và một mảnh ảnh gia đình. Vong nhi thoáng hiện, không tấn công.");
            openToyBox.item = toyBoxKey;
            openToyBox.solvesPuzzle = "M5_TOY_BOX_OPENED";

            // Ba lựa chọn loại trừ nhau: cùng giải một puzzle rồi cùng ẩn.
            var toyReturn = Read("M5_CHOICE_RETURN", "Lựa chọn: Trả đồ cho bé", "M5_CHOICE_RETURN_CLUE", "M5_TOY_DECIDED", .048f, .732f, .188f, .125f, null);
            var toyLeave = Read("M5_CHOICE_LEAVE", "Lựa chọn: Để yên đồ chơi", "M5_CHOICE_LEAVE_CLUE", "M5_TOY_DECIDED", .244f, .732f, .185f, .125f, null);
            var toyHarm = H("M5_CHOICE_HARM", "Lựa chọn: Dùng vật trấn làm tổn thương vong nhi", InteractionKind.UseItem, .437f, .732f, .255f, .125f,
                "Vật trấn lóe sáng làm vong nhi giật lùi; người mẹ ngoài hành lang trở nên kích động hơn, giảm hỗ trợ về sau.");
            toyHarm.item = wardCharm;
            toyHarm.solvesPuzzle = "M5_TOY_DECIDED";
            foreach (var choice in new[] { toyReturn, toyLeave, toyHarm })
            {
                choice.sceneHotspot = false;
                choice.visibleAfterPuzzle = "M5_TOY_BOX_OPENED";
                choice.hiddenAfterPuzzle = "M5_TOY_DECIDED";
                choice.checkpointAfter = true;
            }

            var talkChild = Talk("M5_TALK_CHILD", "Quan sát vong nhi", "M5_GHOST_CHILD_HELP", .62f, .30f, .18f, .16f);
            talkChild.visibleAfterPuzzle = "M5_TOY_BOX_OPENED";

            var readToyBox = Read("M5_READ_TOY_BOX", "Xem sổ sốt, vỏ thuốc & mảnh ảnh", "M5_CHILD_BOX_CLUE", "M5_CHILD_BOX_READ", .54f, .54f, .16f, .14f, null);
            readToyBox.visibleAfterPuzzle = "M5_TOY_BOX_OPENED";

            Place(pickBoxKey, toyBoxKey.icon, .212f, .628f, .065f, .07f, .55f);
            Place(openToyBox, Art("care-chest-closed"), .347f, .069f, .054f, .057f);
            openToyBox.bounds = new Rect(.327f, .019f, .094f, .113f);
            openToyBox.artworkAfterPuzzle = "M5_TOY_BOX_OPENED";
            openToyBox.alternateArtwork = Art("care-chest-open");
            openToyBox.alternateArtworkBounds = new Rect(.347f, .037f, .054f, .089f);
            Place(readToyBox, Art("notebook-open"), .724f, .53f, .121f, .11f, .45f);
            Room("M5_BEDROOM_1_PAST", "Phòng nhỏ của bé · Góc ngủ", "care-room-past",
                pickBoxKey, openToyBox, toyReturn, toyLeave, toyHarm, readToyBox, talkChild,
                Go("M5_CHILD_BACK", "← Ra khu chạn gỗ & bàn ăn", "M5_PAST_DINING", .02f, .32f, .13f, .38f));

            // ---- Phòng làm việc ----
            var checkCalendar = Inspect("M5_CHECK_CALENDAR", "Xem lịch cũ trên bàn", .20f, .26f, .18f, .16f,
                "Tờ lịch cũ trên bàn làm việc khoanh tròn con số 1904.");
            checkCalendar.solvesPuzzle = "M5_CODE_1904";

            var checkOldPhoto = Inspect("M5_CHECK_OLD_PHOTO", "Lật mặt sau ảnh chụp cũ", .42f, .26f, .18f, .16f,
                "Mặt sau bức ảnh cũ ghi tay số 88.");
            checkOldPhoto.solvesPuzzle = "M5_CODE_88";

            var unlockDrawer = Inspect("M5_UNLOCK_DRAWER", "Mở ngăn kéo khóa của người chồng", .66f, .46f, .20f, .16f,
                "Bạn ghép hai con số thành 190488. Ngăn kéo bật mở, bên trong có thư chưa gửi và băng cassette cũ.");
            unlockDrawer.requiredPuzzles = new[] { "M5_CODE_1904", "M5_CODE_88" };
            unlockDrawer.lockedResponse = "Ngăn kéo có khóa số. Hãy xem kỹ lịch và ảnh cũ.";
            unlockDrawer.solvesPuzzle = "M5_DRAWER_UNLOCKED";
            unlockDrawer.checkpointAfter = true;

            var takeLetter = H("M5_TAKE_LETTER", "Lấy thư chưa gửi", InteractionKind.Pickup, .64f, .66f, .12f, .10f,
                "Nhặt được thư chưa gửi. Khi đọc tới đoạn liên quan mẹ ruột, vong nam hiện chớp nhoáng rồi rút lui.");
            takeLetter.item = husbandLetter; takeLetter.artwork = husbandLetter.icon;
            takeLetter.requiredPuzzle = "M5_DRAWER_UNLOCKED";
            takeLetter.solvesPuzzle = "M5_GOT_LETTER";

            var takeCassette = H("M5_TAKE_CASSETTE", "Lấy băng cassette", InteractionKind.Pickup, .78f, .66f, .12f, .10f,
                "Nhặt được băng cassette của người chồng.");
            takeCassette.item = cassetteTape; takeCassette.artwork = cassetteTape.icon;
            takeCassette.requiredPuzzle = "M5_DRAWER_UNLOCKED";
            takeCassette.solvesPuzzle = "M5_GOT_CASSETTE";

            var readHusbandSecret = Read("M5_READ_HUSBAND_SECRET", "Đọc thư & nghe băng (đoạn mẹ ruột)", "M5_HUSBAND_SECRET_CLUE", "M5_HUSBAND_OPENED", .48f, .66f, .14f, .10f, Art("fd-010"));
            readHusbandSecret.requiredPuzzles = new[] { "M5_GOT_LETTER", "M5_GOT_CASSETTE" };
            readHusbandSecret.checkpointAfter = true;

            var hideAndFlee = Inspect("M5_HIDE_AND_FLEE", "Nấp khi tiếng ru tới gần & rút về phòng thờ", .22f, .68f, .24f, .12f,
                "Tiếng ru dội sát bên. Nhóm nép mình qua đoạn chuyển cảnh ngắn rồi chạy về phòng thờ.");
            hideAndFlee.requiredPuzzle = "M5_HUSBAND_OPENED";
            hideAndFlee.solvesPuzzle = "M5_FLED_TO_SHRINE";
            hideAndFlee.checkpointAfter = true;

            var enterShrineFromChase = Go("M5_CHASE_TO_SHRINE", "Vào phòng thờ an toàn →", "M5_SHRINE_M5", .76f, .76f, .20f, .12f);
            enterShrineFromChase.requiredPuzzle = "M5_FLED_TO_SHRINE";

            var talkHusband = Talk("M5_HUSBAND_GHOST", "Vong nam hiện ra khi nhắc mẹ ruột", "M5_GHOST_HUSBAND_WARN", .18f, .46f, .18f, .14f);
            talkHusband.visibleAfterPuzzle = "M5_GOT_LETTER";

            Place(checkCalendar, Art("fd-084"), .224f, .399f, .055f, .104f);
            Place(checkOldPhoto, Art("fd-005"), .312f, .414f, .074f, .09f);
            unlockDrawer.bounds = new Rect(.437f, .535f, .16f, .105f);
            Place(takeLetter, husbandLetter.icon, .438f, .44f, .062f, .066f, .48f);
            Place(takeCassette, cassetteTape.icon, .533f, .44f, .061f, .066f, .56f);
            readHusbandSecret.bounds = new Rect(.211f, .55f, .16f, .098f);
            Room("M5_BEDROOM_2_PAST", "Phòng làm việc & Ngăn tủ của người chồng", "hidden-room",
                checkCalendar, checkOldPhoto, unlockDrawer, takeLetter, takeCassette, readHusbandSecret, hideAndFlee, enterShrineFromChase,
                talkHusband,
                Go("M5_STUDY_BACK", "← Quay lại khu chạn gỗ & bàn ăn", "M5_PAST_DINING", .02f, .32f, .13f, .38f));

            // ---- Phòng thờ ----
            var examine = Read("M5_EXAMINE_CLUES_IN_SHRINE", "Đối chiếu thư, sổ & băng trong phòng thờ", "M5_SHRINE_CLUE_CLUE", "M5_SHRINE_CLUE", .35f, .42f, .28f, .16f, null);
            examine.requiredPuzzles = new[] { "M5_TOY_DECIDED", "M5_FLED_TO_SHRINE" };
            examine.lockedResponse = "Còn thiếu: xử lý đồ chơi của bé, và lấy thư cùng băng của người chồng.";

            var goM6 = Go("M5_TO_M6_DREAM", "Nghỉ lại trong phòng thờ · Vào Màn 6 →", "M6_DREAM_SHRINE", .80f, .34f, .17f, .26f);
            goM6.requiredPuzzle = "M5_SHRINE_CLUE";
            goM6.checkpointAfter = true;

            Place(examine, Art("notebook-open"), .438f, .453f, .115f, .118f, .35f);
            Room("M5_SHRINE_M5", "Phòng thờ · Điểm tựa tạm thời (Màn 5)", "shrine-past",
                examine, goM6,
                Go("M5_SHRINE_BACK_PAST", "← Ra ngoài nhà quá khứ", "M5_PAST_DINING", .02f, .35f, .13f, .36f));
        }

        static AdventureRoom Room(string id, string title, string bg, params AdventureHotspot[] hotspots)
        {
            var r = new AdventureRoom
            {
                id = id,
                title = title,
                chapter = 5,
                subtitle = "MÀN 5 · NHỮNG NGƯỜI CHƯA ĐI",
                presentBackground = BG(bg),
                pastBackground = BG(bg),
                hotspots = hotspots,
                placeholderColor = new Color(.23f, .24f, .21f)
            };
            foreach (var h in hotspots)
            {
                if (h.id == "M5_PAST_BOWL_BALL") Place(h, h.artwork, .393f, .37f, .052f, .085f);
                if (h.id == "M5_TO_SHRINE_SAFE") h.bounds = new Rect(.45f, .785f, .155f, .098f);
                if (h.id == "M5_HIDE_AND_FLEE") h.bounds = new Rect(.22f, .72f, .22f, .10f);
                if (h.id == "M5_HUSBAND_GHOST") h.bounds = new Rect(.69f, .32f, .12f, .22f);
                if (h.id == "M5_CHASE_TO_SHRINE") h.bounds = new Rect(.85f, .28f, .14f, .38f);
            }
            rooms.Add(r);
            return r;
        }

        internal static AdventureHotspot H(string id, string label, InteractionKind kind, float x, float y, float w, float h, string response) =>
            new AdventureHotspot { id = id, label = label, kind = kind, bounds = new Rect(x, y, w, h), response = response, sceneHotspot = true };

        internal static AdventureHotspot Go(string id, string label, string room, float x, float y, float w, float h)
        {
            var a = H(id, label, InteractionKind.Travel, x, y, w, h, "Đã tới khu vực tiếp theo.");
            a.destinationRoom = room;
            return a;
        }

        internal static AdventureHotspot Inspect(string id, string label, float x, float y, float w, float h, string text, Sprite art = null)
        {
            var a = H(id, label, InteractionKind.Inspect, x, y, w, h, text);
            a.artwork = art;
            return a;
        }

        internal static AdventureHotspot Read(string id, string label, string clue, string puzzle, float x, float y, float w, float h, Sprite art)
        {
            var a = H(id, label, InteractionKind.ReadClue, x, y, w, h, "Đã ghi nhận thông tin quan trọng.");
            a.clueId = clue;
            a.solvesPuzzle = puzzle;
            a.artwork = art;
            return a;
        }

        internal static AdventureHotspot Talk(string id, string label, string dialogue, float x, float y, float w, float h)
        {
            var a = H(id, label, InteractionKind.Talk, x, y, w, h, "Sự kiện hiện ra rõ ràng hơn.");
            a.dialogueId = dialogue;
            return a;
        }

        static void Clue(string id, string title, string body) => clues.Add(new ClueDefinition { id = id, title = title, body = body });
        static void TalkData(string id, string speaker, params string[] lines) => dialogues.Add(new DialogueDefinition { id = id, speaker = speaker, lines = lines });
        internal static AdventureObjective Obj(string id, string text) => new AdventureObjective { afterPuzzle = id, text = text };

        internal static Sprite BG(string name) => RequiredSprite(name == "care-room-past"
            ? "Assets/FabricatedDawn/Chapters/Chapter07/CareCornerArt/care-room-past.png"
            : ArtRoot + "/" + name + ".png");

        static Sprite RequiredSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException("Missing preview art: " + path);
            return sprite;
        }

        internal static Sprite Art(string id)
        {
            const string vault = "Assets/FabricatedDawn/Art/AssetVault/";
            const string art = "Assets/FabricatedDawn/Chapters/Chapter07/";
            switch (id)
            {
                case "fragment1": return RequiredSprite(vault + "Puzzle/fd-079_tranh-ve-bi-xe-ghep-6-manh/02_manh-1-6.png");
                case "fragment2": return RequiredSprite(vault + "Puzzle/fd-079_tranh-ve-bi-xe-ghep-6-manh/05_manh-4-6.png");
                case "fragment3": return RequiredSprite(vault + "Puzzle/fd-079_tranh-ve-bi-xe-ghep-6-manh/07_manh-6-6.png");
                case "tape-front":
                case "notebook-open":
                    return RequiredSprite(art + "InvestigationArt/" + id + ".png");
                case "care-chest-closed":
                case "care-chest-open": return RequiredSprite(art + "CareCornerArt/" + id + ".png");
            }
            var path = Directory.GetFiles(vault, "01_*.png", SearchOption.AllDirectories)
                .Single(f => new DirectoryInfo(Path.GetDirectoryName(f)).Name.StartsWith(id + "_", StringComparison.Ordinal));
            return RequiredSprite(path.Replace('\\', '/'));
        }

        // Normalized to the shared 16:9 camera. Keep the hit area around the painted object.
        internal static void Place(AdventureHotspot h, Sprite sprite, float x, float y, float w, float height, float depth = 1)
        {
            h.artwork = sprite;
            h.artworkBounds = new Rect(x, y, w, height);
            h.bounds = new Rect(x - .015f, y - .012f, w + .03f, height + .024f);
            h.contactShadow = true;
            h.artworkDepth = depth;
            h.artworkTint = new Color32(151, 164, 163, 255);
        }
        static ItemDefinition Item(string id, string title, string purpose, string art)
        {
            var path = Data + "/" + id + ".asset";
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (item == null)
            {
                item = ScriptableObject.CreateInstance<ItemDefinition>();
                AssetDatabase.CreateAsset(item, path);
            }
            item.id = id;
            item.displayName = title;
            item.purpose = purpose;
            item.icon = Art(art);
            item.uses = 1;
            EditorUtility.SetDirty(item);
            return item;
        }

        [MenuItem("Tools/Fabricated Dawn/Màn 5/Kiểm tra gameplay và checkpoint")]
        public static void Verify()
        {
            var c = AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ContentPath);
            if (c == null) throw new InvalidOperationException("Chưa có nội dung Màn 5. Hãy chạy menu Chuẩn bị trước.");
            var sandbox = AssetDatabase.LoadAssetAtPath<AdventureDefinition>("Assets/FabricatedDawn/Data/Sandbox/ToolkitAdventure.asset");
            var report = sandbox != null ? ToolkitVerification.Run(sandbox) : new VerificationReport();

            Check(report, "Content validates", () =>
            {
                var errors = AdventureValidator.Errors(c);
                Require(errors.Count == 0, string.Join("; ", errors));
            });

            Check(report, "M5 toy puzzle requires 3 shards; only one choice can be made", () =>
            {
                var s = new AdventureSession(c);
                OpenToyBox(s);
                Act(s, "M5_CHOICE_RETURN");
                Require(s.Story.State.clues.Contains("M5_CHOICE_RETURN_CLUE"));
                Require(!s.Interact("M5_CHOICE_LEAVE").succeeded);
                Require(s.SelectItem("M5_WARD_CHARM"));
                Require(!s.Interact("M5_CHOICE_HARM").succeeded);
            });

            Check(report, "M5 harm choice locks the other choices", () =>
            {
                var s = new AdventureSession(c);
                OpenToyBox(s);
                Require(s.SelectItem("M5_WARD_CHARM"));
                Act(s, "M5_CHOICE_HARM");
                Require(!s.Interact("M5_CHOICE_RETURN").succeeded);
                Require(!s.Interact("M5_CHOICE_LEAVE").succeeded);
            });

            Check(report, "M5 husband drawer needs both codes; checkpoints restore in study", () =>
            {
                var s = new AdventureSession(c);
                Act(s, "M5_TO_STUDY");
                Require(!s.Interact("M5_UNLOCK_DRAWER").succeeded);
                Act(s, "M5_CHECK_CALENDAR");
                Act(s, "M5_CHECK_OLD_PHOTO");
                Act(s, "M5_UNLOCK_DRAWER");
                var cpDrawer = s.Story.CaptureCheckpoint();
                Act(s, "M5_TAKE_LETTER");
                Act(s, "M5_TAKE_CASSETTE");
                Act(s, "M5_READ_HUSBAND_SECRET");
                Act(s, "M5_HIDE_AND_FLEE");
                var cpChase = s.Story.CaptureCheckpoint();
                Act(s, "M5_CHASE_TO_SHRINE");
                Require(s.CurrentRoom.id == "M5_SHRINE_M5");
                var restored = new AdventureSession(c);
                restored.Restore(cpDrawer);
                Require(restored.CurrentRoom.id == "M5_BEDROOM_2_PAST");
                restored.Restore(cpChase);
                Require(restored.CurrentRoom.id == "M5_BEDROOM_2_PAST");
            });

            Check(report, "M5 cannot be skipped from the shrine", () =>
            {
                var s = new AdventureSession(c);
                Act(s, "M5_TO_SHRINE_SAFE");
                Require(!s.Interact("M5_EXAMINE_CLUES_IN_SHRINE").succeeded);
                Require(!s.Interact("M5_TO_M6_DREAM").succeeded);
            });

            Check(report, "Finishing M5 leads into M6", () =>
            {
                var s = new AdventureSession(c);
                OpenToyBox(s);
                Act(s, "M5_CHOICE_LEAVE");
                Act(s, "M5_CHILD_BACK");
                FinishStudy(s);
                Act(s, "M5_EXAMINE_CLUES_IN_SHRINE");
                Act(s, "M5_TO_M6_DREAM");
                Require(s.CurrentRoom.id == "M6_DREAM_SHRINE" && s.CurrentRoom.chapter == 6);
            });

            Directory.CreateDirectory("Assets/FabricatedDawn/Reports");
            File.WriteAllText("Assets/FabricatedDawn/Reports/chapter-five-checks.json", JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();
            if (report.failed.Count > 0) throw new InvalidOperationException(string.Join("\n", report.failed));
            Debug.Log("CHAPTER_FIVE_VERIFIED: " + report.passed.Count + " passed, 0 failed.");
        }

        // Từ phòng đầu: ghép tranh, lấy chìa, mở hộp. Kết thúc ở phòng của bé.
        static void OpenToyBox(AdventureSession s)
        {
            foreach (var id in new[] { "M5_PICK_SHARD_1", "M5_PICK_SHARD_2", "M5_PICK_SHARD_3", "M5_MERGE_SHARDS", "M5_TO_CHILD_ROOM", "M5_PICK_TOY_KEY" })
                Act(s, id);
            Require(s.SelectItem("M5_TOY_KEY"));
            Act(s, "M5_OPEN_TOY_BOX");
        }

        // Từ khu bàn ăn: hoàn thành phòng làm việc. Kết thúc ở phòng thờ.
        static void FinishStudy(AdventureSession s)
        {
            foreach (var id in new[] { "M5_TO_STUDY", "M5_CHECK_CALENDAR", "M5_CHECK_OLD_PHOTO", "M5_UNLOCK_DRAWER", "M5_TAKE_LETTER", "M5_TAKE_CASSETTE", "M5_READ_HUSBAND_SECRET", "M5_HIDE_AND_FLEE", "M5_CHASE_TO_SHRINE" })
                Act(s, id);
        }

        internal static void Act(AdventureSession s, string id) { var r = s.Interact(id); Require(r.succeeded, id + ": " + r.message); }
        internal static void Require(bool condition, string message = "M5 assertion failed") { if (!condition) throw new InvalidOperationException(message); }
        internal static void Check(VerificationReport r, string name, Action test) { try { test(); r.passed.Add(name); } catch (Exception e) { r.failed.Add(name + ": " + e.Message); } }
    }
}
