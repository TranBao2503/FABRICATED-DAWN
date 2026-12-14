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
        const string Data = "Assets/FabricatedDawn/Chapters/Shared/Chapter56Items";
        const string ArtRoot = "Assets/FabricatedDawn/Art/RushFour";
        public const string ContentPath = "Assets/FabricatedDawn/Chapters/Chapter05/Chapter05.asset";
        public const string ScenePath = "Assets/FabricatedDawn/Chapters/Chapter05/Chapter05.unity";

        static ItemDefinition toyShard1, toyShard2, toyShard3, toyBoxKey, wardCharm, husbandLetter, cassetteTape;
        static readonly List<AdventureRoom> rooms = new List<AdventureRoom>();
        static readonly List<ClueDefinition> clues = new List<ClueDefinition>();
        static readonly List<DialogueDefinition> dialogues = new List<DialogueDefinition>();

        [MenuItem("Tools/Fabricated Dawn/Màn 5/Chuẩn bị và mở Những người chưa đi")]
        public static void Open(){Chapter56Setup.Apply();CampaignSetup.Open5();}
        internal static AdventureDefinition Build(AdventureDefinition settings)
        {
            Directory.CreateDirectory(Data);AssetDatabase.Refresh();
            toyShard1=Item("M5_SHARD_1","Mảnh tranh sáp 1","Mảnh tranh chỉ góc ngủ của bé.","fd-010");
            toyShard2=Item("M5_SHARD_2","Mảnh tranh sáp 2","Mảnh tranh chỉ chỗ giấu đồ chơi.","fd-010");
            toyShard3=Item("M5_SHARD_3","Mảnh tranh sáp 3","Mảnh tranh còn thiếu.","fd-010");
            toyBoxKey=Item("M5_TOY_KEY","Chìa khóa hộp cũ","Chìa nhỏ tìm thấy từ bức tranh ghép.","fd-022");
            wardCharm=settings.Item("RUSH_WARD");if(wardCharm==null)throw new InvalidOperationException("Missing existing ward from Màn 3.");
            husbandLetter=Item("M5_HUSBAND_LETTER","Thư chưa gửi của người chồng","Thư nhắc tới người trong dòng họ và một ngăn giấu khác.","fd-010");
            cassetteTape=Item("M5_CASSETTE","Băng cassette cũ","Cuộn băng trong ngăn tủ.","fd-007");
            rooms.Clear();clues.Clear();dialogues.Clear();BuildChapter5();Chapter56Setup.RefinePlaceholders(rooms.ToArray());
            var c=ScriptableObject.CreateInstance<AdventureDefinition>();c.contentId=settings.contentId;c.isStoryDemo=true;c.completionPuzzleId="";
            c.startRoomId="M5_PAST_DINING";c.rooms=rooms.ToArray();c.clues=clues.ToArray();c.dialogues=dialogues.ToArray();
            c.items=new[]{toyShard1,toyShard2,toyShard3,toyBoxKey,husbandLetter,cassetteTape};return c;
        }
        internal static AdventureObjective[] Objectives()=>new[]{
            Obj("M5_ENTERED","Tìm ba mảnh tranh bút sáp ở khu bàn ăn, rồi ghép lại."),
            Obj("M5_SHARDS_READY","Tới góc ngủ của bé, tìm chìa và mở hộp cũ."),
            Obj("M5_TOY_BOX_OPENED","Xem đồ trong hộp, rồi quyết định trả đồ, để yên hay dùng vật trấn."),
            Obj("M5_TOY_DECIDED","Tìm mã ở lịch và ảnh cũ để mở ngăn tủ của người chồng."),
            Obj("M5_HUSBAND_OPENED","Tiếng ru đang tới gần. Nấp rồi tìm về phòng thờ."),
            Obj("M5_FLED_TO_SHRINE","Mang thư, sổ và băng vào phòng thờ để đối chiếu."),
            Obj("M5_SHRINE_CLUE","Nghỉ lại trong phòng thờ, lắng nghe lời nhắc trong giấc mơ.")};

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
            mergeShards.solvesPuzzle = "M5_SHARDS_READY";mergeShards.visualClass="choice";mergeShards.visibleAfterPuzzles=mergeShards.requiredPuzzles;mergeShards.hiddenAfterPuzzle="M5_SHARDS_READY";

            Room("M5_PAST_DINING", "Nhà quá khứ · Chạn gỗ & Bàn ăn", "living",
                shard1, shard2, shard3, mergeShards,
                Read("M5_PAST_BOWL_BALL", "Bát nhỏ trên chạn & bóng đỏ", "M5_PAST_TRACES_CLUE", "M5_PAST_TRACES", .22f, .25f, .16f, .16f, Art("fd-004")),
                Inspect("M5_PAST_COUGH", "Lắng nghe tiếng ho", .52f, .20f, .18f, .12f, "[Phụ đề âm thanh] Tiếng ho khan vang rõ từ phía sau hành lang, kèm tiếng ghế dịch chuyển."),
                Go("M5_TO_CHILD_ROOM", "Vào phòng nhỏ của bé →", "M5_CHILD_ROOM", .78f, .28f, .18f, .42f),
                Go("M5_TO_STUDY", "Sang phòng làm việc của chồng →", "M5_HUSBAND_STUDY", .02f, .32f, .14f, .40f),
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
            openToyBox.solvesPuzzle = "M5_TOY_BOX_OPENED";openToyBox.visibleAfterEvent="pickup:M5_TOY_KEY";openToyBox.hiddenAfterPuzzle="M5_TOY_BOX_OPENED";openToyBox.checkpointAfter=true;

            // Ba lựa chọn loại trừ nhau: cùng giải một puzzle rồi cùng ẩn.
            var toyReturn = Read("M5_CHOICE_RETURN", "Lựa chọn: Trả đồ cho bé", "M5_CHOICE_RETURN_CLUE", "M5_TOY_DECIDED", .15f, .74f, .24f, .10f, Art("fd-031"));
            var toyLeave = Read("M5_CHOICE_LEAVE", "Lựa chọn: Để yên đồ chơi", "M5_CHOICE_LEAVE_CLUE", "M5_TOY_DECIDED", .42f, .74f, .24f, .10f, Art("fd-031"));
            var toyHarm = H("M5_CHOICE_HARM", "Lựa chọn: Dùng vật trấn làm tổn thương vong nhi", InteractionKind.UseItem, .69f, .74f, .26f, .10f,
                "Vật trấn lóe sáng làm vong nhi giật lùi; người mẹ ngoài hành lang trở nên kích động hơn, giảm hỗ trợ về sau.");
            toyHarm.item = wardCharm;
            toyHarm.solvesPuzzle = "M5_TOY_DECIDED";toyHarm.childDisposition=ChildDisposition.Harm;
            toyReturn.childDisposition=ChildDisposition.Return;toyLeave.childDisposition=ChildDisposition.Leave;
            foreach (var choice in new[] { toyReturn, toyLeave, toyHarm })
            {
                choice.visibleAfterPuzzle = "M5_CHILD_BOX_READ";
                choice.hiddenAfterPuzzle = "M5_TOY_DECIDED";
                choice.checkpointAfter = true;choice.visualClass="choice";choice.requiredPuzzle="M5_CHILD_BOX_READ";
            }

            var talkChild = Talk("M5_TALK_CHILD", "Quan sát vong nhi", "M5_GHOST_CHILD_HELP", .62f, .30f, .18f, .16f);
            talkChild.visibleAfterPuzzle = "M5_TOY_BOX_OPENED";talkChild.hiddenAfterPuzzle="M5_TOY_DECIDED";

            var readToyBox = Read("M5_READ_TOY_BOX", "Xem sổ sốt, vỏ thuốc & mảnh ảnh", "M5_CHILD_BOX_CLUE", "M5_CHILD_BOX_READ", .54f, .54f, .16f, .14f, Art("fd-070"));
            readToyBox.visibleAfterPuzzle = "M5_TOY_BOX_OPENED";

            Room("M5_CHILD_ROOM", "Phòng nhỏ của bé · Góc ngủ", "bedroom",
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
            unlockDrawer.checkpointAfter = true;unlockDrawer.visibleAfterPuzzles=unlockDrawer.requiredPuzzles;

            var takeLetter = H("M5_TAKE_LETTER", "Lấy thư chưa gửi", InteractionKind.Pickup, .64f, .66f, .12f, .10f,
                "Nhặt được thư chưa gửi. Khi đọc tới đoạn liên quan mẹ ruột, vong nam hiện chớp nhoáng rồi rút lui.");
            takeLetter.item = husbandLetter; takeLetter.artwork = husbandLetter.icon;
            takeLetter.requiredPuzzle = "M5_DRAWER_UNLOCKED";
            takeLetter.solvesPuzzle = "M5_GOT_LETTER";takeLetter.visibleAfterPuzzle="M5_DRAWER_UNLOCKED";

            var takeCassette = H("M5_TAKE_CASSETTE", "Lấy băng cassette", InteractionKind.Pickup, .78f, .66f, .12f, .10f,
                "Nhặt được băng cassette của người chồng.");
            takeCassette.item = cassetteTape; takeCassette.artwork = cassetteTape.icon;
            takeCassette.requiredPuzzle = "M5_DRAWER_UNLOCKED";
            takeCassette.solvesPuzzle = "M5_GOT_CASSETTE";takeCassette.visibleAfterPuzzle="M5_DRAWER_UNLOCKED";

            var readHusbandSecret = Read("M5_READ_HUSBAND_SECRET", "Đọc thư & nghe băng (đoạn mẹ ruột)", "M5_HUSBAND_SECRET_CLUE", "M5_HUSBAND_OPENED", .48f, .66f, .14f, .10f, Art("fd-010"));
            readHusbandSecret.requiredPuzzles = new[] { "M5_GOT_LETTER", "M5_GOT_CASSETTE" };
            readHusbandSecret.checkpointAfter = true;readHusbandSecret.visibleAfterPuzzles=readHusbandSecret.requiredPuzzles;

            var hideAndFlee = Inspect("M5_HIDE_AND_FLEE", "Nấp khi tiếng ru tới gần & rút về phòng thờ", .22f, .68f, .24f, .12f,
                "Tiếng ru dội sát bên. Nhóm nép mình qua đoạn chuyển cảnh ngắn rồi chạy về phòng thờ.");
            hideAndFlee.requiredPuzzle = "M5_HUSBAND_OPENED";
            hideAndFlee.solvesPuzzle = "M5_FLED_TO_SHRINE";
            hideAndFlee.checkpointAfter = true;hideAndFlee.visualClass="choice";hideAndFlee.visibleAfterPuzzle="M5_HUSBAND_OPENED";hideAndFlee.hiddenAfterPuzzle="M5_FLED_TO_SHRINE";

            var enterShrineFromChase = Go("M5_CHASE_TO_SHRINE", "Vào phòng thờ an toàn →", "M5_SHRINE_M5", .76f, .76f, .20f, .12f);
            enterShrineFromChase.requiredPuzzle = "M5_FLED_TO_SHRINE";

            var talkHusband = Talk("M5_HUSBAND_GHOST", "Vong nam hiện ra khi nhắc mẹ ruột", "M5_GHOST_HUSBAND_WARN", .18f, .46f, .18f, .14f);
            talkHusband.visibleAfterPuzzle = "M5_GOT_LETTER";

            Room("M5_HUSBAND_STUDY", "Phòng làm việc & Ngăn tủ của người chồng", "hall",
                checkCalendar, checkOldPhoto, unlockDrawer, takeLetter, takeCassette, readHusbandSecret, hideAndFlee, enterShrineFromChase,
                talkHusband,
                Go("M5_STUDY_BACK", "← Quay lại khu chạn gỗ & bàn ăn", "M5_PAST_DINING", .02f, .32f, .13f, .38f));

            // ---- Phòng thờ ----
            var examine = Read("M5_EXAMINE_CLUES_IN_SHRINE", "Đối chiếu thư, sổ & băng trong phòng thờ", "M5_SHRINE_CLUE_CLUE", "M5_SHRINE_CLUE", .35f, .42f, .28f, .16f, Art("fd-070"));
            examine.requiredPuzzles = new[] { "M5_TOY_DECIDED", "M5_FLED_TO_SHRINE" };examine.visibleAfterPuzzles=examine.requiredPuzzles;
            examine.lockedResponse = "Còn thiếu: xử lý đồ chơi của bé, và lấy thư cùng băng của người chồng.";

            var goM6 = Go("M5_TO_M6_DREAM", "Nghỉ lại trong phòng thờ · Vào Màn 6 →", "M6_DREAM_SHRINE", .72f, .66f, .24f, .12f);
            goM6.requiredPuzzle = "M5_SHRINE_CLUE";
            goM6.checkpointAfter = true;goM6.solvesPuzzle="M6_ENTERED";goM6.visualClass="choice";goM6.visibleAfterPuzzle="M5_SHRINE_CLUE";

            Room("M5_SHRINE_M5", "Phòng thờ · Điểm tựa tạm thời (Màn 5)", "shrine",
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
                presentBackground = BG(bg),pastBackground=BG(bg),pastOnly=true,
                hotspots = hotspots,
                placeholderColor = new Color(.23f, .24f, .21f)
            };
            foreach(var h in hotspots)if(h.artwork==null&&h.kind!=InteractionKind.Travel&&h.visualClass!="choice"){
                h.visualClass="choice";if(h.kind==InteractionKind.Inspect&&!string.IsNullOrEmpty(h.solvesPuzzle))h.hiddenAfterPuzzle=h.solvesPuzzle;
            }
            rooms.Add(r);
            return r;
        }

        internal static AdventureHotspot H(string id, string label, InteractionKind kind, float x, float y, float w, float h, string response) =>
            new AdventureHotspot { id = id, label = label, kind = kind, bounds = new Rect(x, y, w, h), response = response, sceneHotspot = true };

        internal static AdventureHotspot Go(string id, string label, string room, float x, float y, float w, float h)
        {
            var a = H(id, label, InteractionKind.Travel, x, y, w, h, "Đã tới khu vực tiếp theo.");
            a.destinationRoom = room;a.unlocksRoom=room;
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

        internal static Sprite BG(string name)
        {
            if(name=="living")name="living-past";else if(name=="bedroom")name="hidden-room";else if(name=="hall")name="hall-past";else if(name=="hall-night")name="hall-reverse-past";
            var path = ArtRoot + "/" + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogWarning("Thiếu ảnh nền: " + path);
            return sprite;
        }

        internal static Sprite Art(string id)
        {
            const string vault = "Assets/FabricatedDawn/Art/AssetVault";
            var p = !Directory.Exists(vault) ? null : Directory.GetFiles(vault, "*.png", SearchOption.AllDirectories)
                .FirstOrDefault(f => new DirectoryInfo(Path.GetDirectoryName(f)).Name.StartsWith(id + "_", StringComparison.Ordinal));
            var sprite = p == null ? null : AssetDatabase.LoadAssetAtPath<Sprite>(p.Replace('\\', '/'));
            if (sprite == null) Debug.LogWarning("Thiếu artwork: " + id);
            return sprite;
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
            item.uses = 1;item.origin=ItemOrigin.Memory;item.pastOnly=true;
            EditorUtility.SetDirty(item);
            return item;
        }

        [MenuItem("Tools/Fabricated Dawn/Màn 5/Kiểm tra gameplay và checkpoint")]
        public static void Verify()=>Chapter56Verification.Verify();
    }
}
