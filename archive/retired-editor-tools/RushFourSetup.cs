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
    // GDD 5.2–5.5. Dialogue wording and puzzle choices are implementation drafts.
    public static class RushFourSetup
    {
        public const string Data="Assets/FabricatedDawn/Data/DemoFour";
        public const string ContentPath=Data+"/RushDemo.asset";
        public const string ScenePath="Assets/FabricatedDawn/Development/LegacyScenes/RushDemo.unity";
        public const string ArtRoot="Assets/FabricatedDawn/Art/RushFour";
        public const string FamilyPhotoDescription="1 bức ảnh gia đình (?) nhưng tất cả các thành viên đều bị bôi đen mặt nhìn không rõ";
        static AdventureDefinition content;
        static List<AdventureRoom> rooms;
        static List<ClueDefinition> clues;
        static List<DialogueDefinition> dialogues;
        static List<ItemDefinition> items;
        static ItemDefinition sideKey,ward;

        [MenuItem("Tools/Fabricated Dawn/Development/Demo Màn 1–4/Chuẩn bị và mở")]
        public static void Open()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Dừng Play trước khi chuẩn bị.");
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            Directory.CreateDirectory(Data);AssetDatabase.Refresh();ImportArt();
            var source=AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ChapterOneSetup.ContentPath);
            if(source==null)throw new InvalidOperationException("Thiếu dữ liệu Màn 1.");
            content=AssetDatabase.LoadAssetAtPath<AdventureDefinition>(ContentPath);
            if(content==null){content=ScriptableObject.CreateInstance<AdventureDefinition>();AssetDatabase.CreateAsset(content,ContentPath);}
            EditorUtility.CopySerialized(source,content);
            content.name="RushDemo";content.contentId="fabricated-dawn-rush-four-v1";
            content.startRoomId="RUSH_INTRO";content.completionPuzzleId="M4_COMPLETE";
            content.completedObjective="Màn 4 hoàn tất. Cả nhóm bị giữ lại trong căn nhà cũ; câu chuyện vẫn còn tiếp.";
            rooms=content.rooms.ToList();clues=content.clues.ToList();dialogues=content.dialogues.ToList();items=content.items.ToList();
            foreach(var room in rooms){
                room.presentOnly=true;
                var old=Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(room.presentBackground));
                room.nightScene=old.EndsWith("-night",StringComparison.Ordinal)||room.id.StartsWith("DEMO_CHASE");
                string name=old.Replace("-night","");
                if(!string.IsNullOrEmpty(name)&&BG(name)!=null)room.presentBackground=BG(name);
                room.pastBackground=room.presentBackground;
                foreach(var h in room.hotspots)h.response=(h.response??"").Replace("[Phụ đề âm thanh] ","");
            }
            ApplyOpeningAndM1();ApplyM2();BuildM3();BuildM4();
            ApplyPlanLayout();
            AddBedroomFixtures();
            BuildOrdinaryDays();
            content.rooms=rooms.ToArray();content.clues=clues.ToArray();content.dialogues=dialogues.ToArray();content.items=items.ToArray();
            content.initiallyUnlockedRooms=rooms.Select(r=>r.id).ToArray();
            content.initialObjective="Hà Nội, 2004 · Những ngày ở trọ";
            content.objectiveUpdates=new[]{
                    O("RUSH_INTRO_DONE","Dọn đồ: tìm chìa trên bàn, chọn chìa rồi mở tủ."),
                    O("M1_CABINET","Cất chồng quần áo trên giường vào tủ."),
                    O("M1_DAY_CLOTHES","Xếp gọn giáo trình trên bàn, rồi xuống phòng khách."),
                    O("M1_DAY_UNPACK","Xuống phòng khách, nói chuyện với Bia, Băng, Bảo rồi ăn cơm."),
                    O("M1_DAY_MEAL","Ăn cơm xong. Lên WC tầng 2 rửa mặt."),
                    O("M1_DAY_WASH","Ghé phòng thờ để nhớ đường, rồi về phòng ngủ nghỉ."),
                    O("M1_ROUTE","Đã nhớ lối đi trong nhà. Về giường nghỉ khi xong bữa cơm và rửa mặt."),
                    O("M1_DAY_DONE","Một ngày ở trọ đã qua. Những buổi học và bữa cơm tiếp tục."),
                    O("M1_SIGNS_BEGIN","Vài ngày sau · nói chuyện với ba bạn rồi xem mâm cơm."),
                    O("M1_BOWL","Lên WC tầng 2, bấm vào vòi nước để rửa mặt."),
                    O("M1_MIRROR","Chọn Quay lại nhìn phía sau để kiểm tra bóng trong gương."),
                    O("M1_TURNED","Xem dấu bàn tay nhỏ sát mép dưới gương."),
                    O("M1_HAND","Đã ghi lại dấu tay. Về phòng và chọn Nghỉ tới khuya."),
                    O("M1_NIGHT","Nửa đêm · ra hành lang để đi vệ sinh."),
                    O("M1_FLOAT","Vào cửa WC màu kem bên phải rồi rửa tay."),
                    O("M1_NIGHT_WC","Trở lại phòng ngủ. Kiểm tra điều vừa thay đổi ngoài hành lang."),
                    O("M1_BALLOON","Về phòng ngủ, đợi trời sáng."),
                    O("M1_READY","Tối hôm sau · nghe các bạn nhắc lại những chuyện lạ."),
                    O("DEMO_GAME_START","Màn 2: đi theo lượt qua bốn góc phòng."),
                    O("DEMO_CORNER_4","Có người ở góc trống. Chạy ra cầu thang!")
                }
                .Concat(new[]{
                    O("DEMO_M2_COMPLETE","Đã tới phòng thờ. Nói chuyện với bác quản lý, đợi trời sáng."),
                    O("M3_BEGIN","Đọc giấy thuê nhà; gọi về nhà, hỏi bà cho thuê và người hàng xóm."),
                    O("M3_EVIDENCE","Đối chiếu giấy thuê, ảnh, lời người nhà và lời hàng xóm ở bàn phòng khách."),
                    O("M3_COMPARE","Lấy chìa cửa phụ trong ngăn tủ. Ghé hàng tạp hóa, hỏi người biết việc thờ cúng rồi nhận vật trấn."),
                    O("M3_PACK","Đã gom hành lý. Thử xuống cầu thang để rời căn nhà."),
                    O("M4_BEGIN","Cầu thang đưa nhóm trở lại. Thử lối đi, ghi lại thứ không đổi qua mỗi lượt."),
                    O("M4_MARK_B","Đối chiếu ô gạch trước phòng phía sau với sơ đồ sửa nhà. Chọn lối dẫn về phía bếp."),
                    O("M4_LOOP","Đã tìm được cửa phụ. Chọn chìa trong túi rồi mở chốt theo sơ đồ."),
                    O("M4_SIDE_DOOR","Cửa đã mở khóa. Bước qua cửa phụ để tìm lối ra."),
                    O("M4_CHANGED","Căn nhà đã đổi khác. Kiểm tra cửa ra, cửa sổ và căn phòng vừa xuất hiện."),
                    O("M4_WINDOW","Tìm căn phòng giống trong ảnh gia đình và đối chiếu đồ vật bên trong.")
                }).ToArray();
            EditorUtility.SetDirty(content);AssetDatabase.SaveAssets();
            if(!File.Exists(ScenePath)&&!AssetDatabase.CopyAsset(ChapterOneSetup.ScenePath,ScenePath))throw new IOException("Thiếu scene mẫu.");
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var ui=UnityEngine.Object.FindAnyObjectByType<CaseFileAdventureUI>();
            if(ui==null)throw new InvalidOperationException("Thiếu giao diện Case File.");
            ui.content=content;EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();
            AssetDatabase.SaveAssets();RushFourVerification.Verify();Debug.Log("RUSH_FOUR_READY: "+ScenePath);
        }

        static void ApplyOpeningAndM1()
        {
            var start=Go("RUSH_INTRO_NEXT","Bước vào những ngày ở trọ ›","M1_BEDROOM",.33f,.75f,.34f,.085f);
            start.solvesPuzzle="RUSH_INTRO_DONE";start.checkpointAfter=true;
            var intro=R("RUSH_INTRO","Hà Nội · năm 2004",1,"living",start);intro.nightScene=true;intro.introCard=true;
            intro.narration="HÀ NỘI, NĂM 2004\n\nTôi là Trần Văn Nam, sinh viên Đại học Thủy Lợi. Tôi cùng Bia, Băng và Bảo thuê chung một căn nhà để tiện đi học.\n\nNhà vốn của họ hàng bên nội. Bà cho thuê rẻ, nhờ chúng tôi trông nom và giữ yên tĩnh ở phòng thờ trên gác.\n\nHôm ấy, tôi trở về sau buổi học. Băng gọi xuống ăn cơm, còn tôi vẫn chưa cất quần áo và xếp xong sách vở.";
            D("M1_BIA_TALK","Bia",null,null,"Cậu xếp nốt sách vở đi. Lát xuống ăn cơm, đừng để mọi người đợi.","Bà cho thuê rẻ cũng là giúp bọn mình. Nhớ trông cửa nẻo cho cẩn thận.");
            D("M1_BANG_TALK","Băng",null,null,"Hôm nay tớ nấu, mai đến lượt cậu đấy. Bếp ở sau nhà, cạnh lối cầu thang.","Tớ lấy bốn cái bát rồi. Ăn xong thì phụ nhau rửa cho nhanh.");
            D("M1_BAO_TALK","Bảo",null,null,"Tớ vừa ghé hàng đầu ngõ. Thiếu gì thì lát ra mua, đừng để đến tối.","Nhà vẫn chia phòng như hồi chủ cũ ở. Phòng thờ trên gác là một phòng riêng, cậu nhớ nhé.");
            D("M1_END_TALK","Bia · Băng · Bảo · Nam",null,null,"Băng: Hôm trước ai bày thêm cái bát nhỏ thế? Tớ nhớ mình chỉ lấy bốn cái.","Nam: Tớ còn gặp một quả bóng đỏ ngoài hành lang. Lúc trở về, nó đã nằm trước cửa phòng.","Bảo: Chắc có đứa trêu thôi. Hay bốn đứa thử Vỗ Vai Ma một lượt cho biết?","Bia: Chơi một lát thôi đấy. Dọn phòng khách cho rộng đã.");
            foreach(var room in rooms.Where(r=>r.id=="M1_LIVING"||r.id=="M1_READY")){
                foreach(var h in room.hotspots.Where(h=>h.kind==InteractionKind.Talk)){
                    string tag=h.id.Contains("BANG")?"Băng":h.id.Contains("BAO")?"Bảo":"Bia";
                    int slot=tag=="Bia"?0:tag=="Băng"?1:2;Person(h,tag,.22f+slot*.20f);
                }
            }
            // GDD 5.2.1: wash -> brief reflection -> look behind -> handprint.
            var mirror=H("M1_MIRROR");Fleeting(mirror,new Rect(.37f,.155f,.27f,.305f),.28f);
            mirror.response="Một bóng người vừa vụt qua trong gương.";
            clues.First(c=>c.id=="M1_MIRROR_CLUE").body="Sau khi rửa mặt, Nam ngẩng lên thì một bóng phụ nữ vụt qua trong gương. Chưa kịp nhìn rõ, bóng đã biến mất.";
            H("M1_MEAL").hiddenAfterPuzzle="M1_BOWL";
            H("M1_BOWL_LOOK").response="Chiếc bát nhỏ đã biến mất. Nam ghi lại hoa văn vào sổ.";
            H("M1_SLEEP").hiddenAfterPuzzle="M1_NIGHT";
            H("M1_SLEEP").visibleAfterPuzzles=new[]{"M1_BOWL","M1_HAND","M1_ROUTE"};
            H("M1_SLEEP").visualClass="action";
            H("M1_SLEEP").requiredEvents=Array.Empty<string>();
            H("M1_TURN").visualClass="action";
            // Keep the obsolete clue definition solely so older checkpoints still load.
            foreach(var room in rooms)room.hotspots=room.hotspots.Where(h=>h.id!="M1_NOTE_READ").ToArray();
            H("M1_CABINET_USE").response="Nam tra chìa vào ổ dưới tay nắm, vặn một vòng rồi kéo cánh tủ mở ra.";
            H("M1_BED_OUT").requiredPuzzle="M1_CABINET";
            H("M1_BED_OUT").lockedResponse="Cất đồ vào tủ trước đã.";
            H("M1_WASH").requiredPuzzle="M1_BOWL";
            H("M1_HALL_WC").requiredPuzzle="M1_BOWL";
            foreach(var id in new[]{"M1_LIVING_UP","M1_LIVING_KITCHEN","M1_LIVING_STREET"}){
                H(id).requiredPuzzle="M1_BOWL";H(id).lockedResponse="Các bạn đang chờ ăn cơm. Ngồi lại nói chuyện và xem mâm cơm trước đã.";
            }
            var evening=Room("M1_LATER");evening.title="Tối hôm sau";evening.introCard=true;
            evening.narration="TỐI HÔM SAU\n\nQua một ngày lên lớp, cả nhóm lại ngồi cùng nhau.\n\nChiếc bát nhỏ, bóng trong gương, quả bóng giữa đêm… Những chuyện ấy vẫn chưa có lời giải.";
            H("M1_NEXT_EVENING").bounds=new Rect(.33f,.75f,.34f,.085f);
            H("M1_NEXT_EVENING").label="Xuống ngồi cùng các bạn ›";
            Room("M1_READY").title="Phòng khách · tối hôm sau";
        }

        // Separate ordinary exploration from the later haunting, while reusing the same house/art.
        static void BuildOrdinaryDays()
        {
            foreach(var tag in new[]{"BIA","BANG","BAO"})
                dialogues.First(d=>d.id=="M1_"+tag+"_TALK").puzzleOnComplete="M1_DAY_"+tag;
            string[] dayRooms={"M1_BEDROOM","M1_HALL","M1_LIVING","M1_KITCHEN","M1_WC1","M1_WC2","M1_SHRINE","M1_YARD","M1_ALLEY"};
            string[] omit={"M1_SLEEP","M1_SOUND","M1_BOWL_LOOK","M1_WASH","M1_MIRROR","M1_TURN","M1_HAND","M1_SHRINE_SILENCE","M1_DOG"};
            foreach(var id in dayRooms){
                var original=Room(id);
                var day=new AdventureRoom{id=DayId(id),title=original.title,chapter=1,presentOnly=true,
                    presentBackground=original.presentBackground,pastBackground=original.pastBackground,
                    reverseBackground=original.reverseBackground,startReversed=original.startReversed,
                    backgroundAfterPuzzle=original.backgroundAfterPuzzle,changedBackground=original.changedBackground,
                    lightsOffEvent=original.lightsOffEvent,backgroundStates=original.backgroundStates};
                var targets=new List<AdventureHotspot>();
                foreach(var h in original.hotspots.Where(h=>!omit.Contains(h.id))){
                    var a=new AdventureHotspot{id=DayId(h.id),label=h.label,kind=h.kind,bounds=h.bounds,
                        artwork=h.artwork,artworkBounds=h.artworkBounds,stickFigure=h.stickFigure,characterTag=h.characterTag,
                        item=h.item,consumeItem=h.consumeItem,clueId=h.clueId,dialogueId=h.dialogueId,
                        destinationRoom=dayRooms.Contains(h.destinationRoom)?DayId(h.destinationRoom):h.destinationRoom,
                        response=h.response,sceneHotspot=h.sceneHotspot,reverseView=h.reverseView,
                        toggleEvent=h.toggleEvent,alternateResponse=h.alternateResponse};
                    if(h.id=="M1_CABINET_USE"){a.solvesPuzzle="M1_CABINET";a.hiddenAfterPuzzle="M1_CABINET";}
                    if(h.id=="M1_BED_OUT"){a.requiredPuzzle="M1_DAY_UNPACK";a.lockedResponse="Cất quần áo vào tủ, rồi xếp giáo trình trên bàn trước đã.";}
                    if(h.id=="M1_PACK"){
                        a.label="Xếp giáo trình trên bàn";
                        a.requiredPuzzle="M1_DAY_CLOTHES";a.visibleAfterPuzzle="M1_DAY_CLOTHES";
                        a.solvesPuzzle="M1_DAY_UNPACK";a.hiddenAfterPuzzle="M1_DAY_UNPACK";
                        a.response="Nam đóng cuốn đang mở, xếp gọn giáo trình trên bàn. Xuống ăn cơm thôi.";
                    }
                    if(h.id=="M1_MEAL"||h.id.StartsWith("M1_RICE_")){
                        a.solvesPuzzle="M1_DAY_MEAL";a.response="Bốn chiếc bát, mỗi người một chỗ. Băng giục cả nhóm ăn cơm cho nóng.";
                        a.requiredPuzzles=new[]{"M1_DAY_BIA","M1_DAY_BANG","M1_DAY_BAO"};
                        a.lockedResponse="Ngồi cùng các bạn, hỏi chuyện đủ ba người rồi hãy ăn.";
                    }
                    if(h.id=="M1_LIVING_UP"||h.id=="M1_LIVING_KITCHEN"||h.id=="M1_LIVING_STREET"||h.id=="M1_HALL_WC"){
                        a.requiredPuzzle="M1_DAY_MEAL";a.lockedResponse="Băng đang gọi ăn cơm. Xuống nói chuyện với các bạn và ăn xong đã.";
                    }
                    if(h.id=="M1_HALL_SHRINE"){a.requiredPuzzle="M1_DAY_WASH";a.lockedResponse="Ăn xong, rửa mặt rồi hãy ghé phòng thờ.";}
                    if(h.id=="M1_COOK")a.solvesPuzzle="M1_DAY_COOK";
                    if(h.id=="M1_SHRINE_SIGN")a.solvesPuzzle="M1_ROUTE";
                    if(h.id=="M1_SHOP")a.response="Nam mua thêm mấy gói mì và xà phòng. Người bán hàng nhắc lát nữa mới có bánh mì nóng.";
                    targets.Add(a);
                }
                if(id=="M1_WC2"){
                    var wash=Inspect("M1_DAY_WASH","Rửa mặt",.43f,.49f,.18f,.18f,"Nam rửa mặt cho tỉnh. Nước mát, tấm gương vẫn phản chiếu căn phòng vắng phía sau.");
                    wash.sceneHotspot=true;wash.solvesPuzzle="M1_DAY_WASH";wash.requiredPuzzle="M1_DAY_MEAL";targets.Insert(0,wash);
                }
                if(id=="M1_SHRINE"){
                    var quiet=Inspect("M1_DAY_SHRINE_QUIET","Nhìn quanh phòng thờ",.22f,.58f,.21f,.12f,"Bàn thờ được giữ gọn gàng. Nam nhớ lời bà dặn, đi nhẹ rồi khép cửa khi ra.");
                    quiet.sceneHotspot=true;targets.Add(quiet);
                }
                if(id=="M1_BEDROOM"){
                    var clothes=Inspect("M1_DAY_PUT_CLOTHES","Cất quần áo vào tủ",.05f,.715f,.14f,.18f,
                        "Nam treo áo, xếp quần vào ngăn tủ. Chỗ quần áo trên giường đã trống.");
                    clothes.requiredPuzzle="M1_CABINET";clothes.lockedResponse="Mở tủ bằng chìa trước đã.";
                    clothes.solvesPuzzle="M1_DAY_CLOTHES";clothes.hiddenAfterPuzzle="M1_DAY_UNPACK";
                    clothes.hiddenAfterEvent="interaction:M1_DAY_PUT_CLOTHES";clothes.sceneHotspot=true;
                    targets.Add(clothes);
                    var rest=Go("M1_DAY_REST","Xong việc, nghỉ ngơi ›","M1_DAYS_LATER",.015f,.80f,.23f,.09f);
                    rest.visualClass="action";
                    rest.requiredPuzzles=new[]{"M1_DAY_UNPACK","M1_DAY_MEAL","M1_DAY_WASH","M1_ROUTE","M1_DAY_BIA","M1_DAY_BANG","M1_DAY_BAO"};
                    rest.requiredEvents=new[]{"dialogue:M1_BIA_TALK","dialogue:M1_BANG_TALK","dialogue:M1_BAO_TALK"};
                    rest.visibleAfterPuzzles=rest.requiredPuzzles.ToArray();rest.solvesPuzzle="M1_DAY_DONE";rest.checkpointAfter=true;
                    rest.lockedResponse="Gặp đủ ba bạn và làm nốt việc sinh hoạt rồi hãy nghỉ.";
                    targets.Add(rest);
                }
                day.hotspots=targets.ToArray();rooms.Add(day);
            }
            clues.First(c=>c.id=="M1_ROUTE_CLUE").body="Tầng 1: phòng khách phía trước, phòng ngủ 1 bên trái, cầu thang bên phải; bếp và WC 1 phía sau, cửa phụ ra sân.\n\nTầng 2: phòng ngủ 2 phía trước bên trái, phòng thờ riêng phía trước bên phải; phòng ngủ 3 phía sau bên trái, WC 2 phía sau bên phải. Ký hiệu trên đồ thờ giống dấu trên vật Nam mang bên mình.";
            H("RUSH_INTRO_NEXT").destinationRoom="M1_DAY_BEDROOM";
            var next=Go("M1_DAYS_LATER_NEXT","Tiếp tục bữa cơm ›","M1_LIVING",.33f,.75f,.34f,.085f);
            next.requiredPuzzle="M1_DAY_DONE";next.solvesPuzzle="M1_SIGNS_BEGIN";next.checkpointAfter=true;
            var later=R("M1_DAYS_LATER","Vài ngày sau",1,"living",next);later.introCard=true;
            later.narration="VÀI NGÀY SAU\n\nNhững buổi học và bữa cơm nối nhau. Cả nhóm đã quen từng lối đi trong nhà.\n\nChiều ấy, Băng vừa dọn mâm. Nam kéo ghế ngồi xuống như mọi khi.";
            D("M1_SIGNS_BIA_TALK","Bia",null,"M1_SIGNS_BIA","Ngồi xuống ăn đi, Nam. Hôm nay Băng nấu đấy.","Ăn xong phụ nhau dọn một tay nhé.");
            D("M1_SIGNS_BANG_TALK","Băng",null,"M1_SIGNS_BANG","Tớ bày đủ bốn cái bát rồi. Cậu lấy đũa hộ tớ.","Mai đến lượt cậu nấu đấy nhé.");
            D("M1_SIGNS_BAO_TALK","Bảo",null,"M1_SIGNS_BAO","Ăn xong tớ ra đầu ngõ mua ít đồ. Cậu cần gì thì bảo.","Thôi ăn lúc còn nóng, lát rồi tính.");
            foreach(var tag in new[]{"BIA","BANG","BAO"})H("M1_"+tag).dialogueId="M1_SIGNS_"+tag+"_TALK";
            foreach(var id in new[]{"M1_BOWL_LOOK","M1_MEAL"}){
                H(id).requiredPuzzles=new[]{"M1_SIGNS_BIA","M1_SIGNS_BANG","M1_SIGNS_BAO"};
                H(id).lockedResponse="Ngồi nói chuyện với đủ ba bạn trước đã.";
            }
            // Unpacking belongs only to the ordinary opening, never to later revisits.
            foreach(var room in rooms)room.hotspots=room.hotspots.Where(h=>h.id!="M1_PACK").ToArray();
        }

        static void AddBedroomFixtures()
        {
            foreach(var room in rooms.Where(r=>r.presentBackground==BG("bedroom")&&!r.pastOnly)) {
                room.backgroundAfterPuzzle="M1_CABINET";
                room.changedBackground=BG("bedroom-open");
                room.backgroundStates=new[]{
                    new AdventureBackgroundState{afterPuzzle="M1_DAY_CLOTHES",background=BG("bedroom-clothes-stored")},
                    new AdventureBackgroundState{afterPuzzle="M1_DAY_UNPACK",background=BG("bedroom-tidy")}
                };
                room.lightsOffEvent="light-off:bedroom-2";
                var light=Inspect(room.id+"_LIGHT_SWITCH","Công tắc đèn",.660f,.335f,.033f,.065f,
                    "Nam tắt công tắc. Căn phòng tối đi.");
                light.sceneHotspot=true;light.toggleEvent=room.lightsOffEvent;
                light.alternateResponse="Nam bật công tắc. Ánh đèn lại sáng.";
                room.hotspots=room.hotspots.Concat(new[]{light}).ToArray();
            }
        }

        static string DayId(string id)=>"M1_DAY_"+id.Substring(3);

        static void ApplyM2()
        {
            Room("DEMO_BAD").presentBackground=BG("hall");Room("DEMO_BAD").pastBackground=BG("hall");Room("DEMO_BAD").nightScene=true;
            D("DEMO_GAME_DIALOGUE","Bia",null,null,"Mỗi đứa đứng một góc. Tắt đèn rồi người đầu đi dọc tường, vỗ vai người kế bên.","Ai được vỗ vai thì đi tiếp. Tới góc trống phải dừng lại. Chỉ có bốn đứa mình thôi.");
            var game=Room("DEMO_LIVING");game.nightScene=true;
            for(int n=1;n<=4;n++){
                var corner=game.hotspots.First(h=>h.id=="DEMO_CORNER_HOTSPOT_"+n);
                corner.sceneHotspot=true;corner.artwork=null;corner.stickFigure=true;corner.characterTag=n==4?"?":new[]{"Bia","Băng","Bảo"}[n-1];
                corner.bounds=new Rect(.08f+(n-1)*.22f,.32f,.17f,.35f);corner.artworkBounds=corner.bounds;
                corner.label=n==4?"Góc đáng lẽ đã trống":"Đi tới góc của "+corner.characterTag;
            }
            H("DEMO_CORNER_HOTSPOT_4").response="Một bờ vai lạnh ngắt. Nam bật đèn: vẫn chỉ có bốn người. Cánh cửa ngoài phòng khách chầm chậm mở.";
            var empty=H("DEMO_CORNER_HOTSPOT_4");empty.stickFigure=false;empty.artworkBounds=default;empty.label="Góc trống · đưa tay về phía trước";
            // GDD 5.3.1: the figure approaches; it is not an inspectable resident.
            var stranger=Inspect("RUSH_STRANGER","Bóng người ngoài ngưỡng cửa",.02f,.18f,.28f,.64f,"Một bóng người tiến lại. Cả nhóm lao về phía cầu thang.");
            Fleeting(stranger,new Rect(.02f,.18f,.28f,.64f),.85f,true,"DEMO_RUN");
            stranger.visibleAfterPuzzle="DEMO_CORNER_4";game.hotspots=game.hotspots.Concat(new[]{stranger}).ToArray();
            foreach(var room in rooms.Where(r=>r.id.StartsWith("DEMO_CHASE")))foreach(var h in room.hotspots){
                if(h.destinationRoom=="DEMO_BAD")h.protectionItem=content.Item("M1_AMULET");
            }
            var safe=Room("DEMO_M2_SHRINE");safe.title="Phòng thờ · qua cơn hoảng sợ";safe.nightScene=true;
            safe.narration="Bóng người đàn bà dừng ngoài ngưỡng cửa.\nMột lát sau, đèn trong nhà sáng trở lại.";
            D("RUSH_MANAGER_TALK","Bác quản lý",null,null,"Bác nghe các cháu gọi nên lên xem. Dây điện nhà này chập chờn, bác vừa nối lại rồi.","Đêm hôm đừng tụ tập làm ầm nữa. Có việc gì thì sáng mai hãy hỏi.");
            var manager=Talk("RUSH_MANAGER","Hỏi bác quản lý","RUSH_MANAGER_TALK",.20f);Person(manager,"Bác quản lý",.24f);
            var morning=Go("RUSH_TO_M3","Đợi trời sáng ›","M3_HOME",.77f,.62f,.20f,.10f);
            morning.requiredEvent="dialogue:RUSH_MANAGER_TALK";morning.solvesPuzzle="M3_BEGIN";morning.checkpointAfter=true;
            safe.hotspots=new[]{manager,morning};
        }

        static void BuildM3()
        {
            sideKey=Item("RUSH_SIDEKEY","Chìa cửa phụ","Chìa có khắc một vạch nhỏ. Giấy sửa nhà đánh dấu đúng chốt cửa phía sau.","fd-022");
            ward=Item("RUSH_WARD","Vật trấn nhỏ","Vật người biết việc thờ cúng gửi nhóm mang theo. Chưa biết có giúp được gì.","fd-021");
            var incense=Item("RUSH_INCENSE","Bó nhang","Mua ở hàng đầu ngõ để dùng khi cần thắp hương.","fd-019");
            var matches=Item("RUSH_MATCHES","Bao diêm","Một bao diêm giấy bình thường.","fd-018");
            var batteries=Item("RUSH_BATTERIES","Đôi pin","Pin mua để phòng khi mất điện.","fd-017");
            C("M3_LEASE","Giấy thuê nhà","Giấy thuê có tên người bà đứng ra cho thuê. Bà nói căn nhà lâu nay chỉ để trống; trên giấy vẫn còn tên một người đàn ông cùng họ bên nội của Nam.");
            C("M3_PHOTO","Ảnh gia đình (?)",FamilyPhotoDescription);
            C("M3_FAMILY","Lời người nhà","Người đàn ông có tên trên giấy thuê thuộc họ bên nội của Nam. Ký hiệu trên vật hộ thân là dấu dòng họ. Đây không phải việc chỉ tình cờ trùng tên.");
            C("M3_GRANDMA","Lời bà cho thuê","Bà nhận con trai đã mất, nhưng né chuyện con dâu. Lời bà không khớp với việc bà từng bảo nhà không có chuyện gì đáng ngại.");
            C("M3_NEIGHBOR","Lời người hàng xóm","Hàng xóm kể bé gái mất trước; về sau người vợ giết chồng rồi tự sát. Đây mới là lời kể cần đối chiếu, chưa giải thích nguyên nhân hay toàn bộ chuyện trong nhà.");
            C("M3_RENOVATION","Sơ đồ sửa nhà","Cầu thang ở bên phải, bếp và cửa phụ phía sau. Trên hành lang, trước cửa phòng ngủ phía sau có một ô gạch bông khuyết cánh. Ô gạch này chưa thay dù các phòng từng sửa lại. Phòng phía sau từng bị sửa và đóng kín. Chốt cửa phụ ứng với dấu một vạch trên chìa.");
            D("M3_FAMILY_TALK","Người nhà · qua điện thoại","M3_FAMILY",null,"Cái tên trên giấy thuê là người bên họ nội nhà mình. Dấu trên vật con đeo cũng là dấu dòng họ ấy.","Con hỏi cho rõ rồi hãy tính. Nếu thấy không yên thì dọn đi, đừng vì tiếc chỗ trọ rẻ mà cố ở.");
            D("M3_GRANDMA_TALK","Bà cho thuê · qua điện thoại","M3_GRANDMA",null,"Con trai bà mất đã lâu rồi. Còn chuyện con dâu, bà không muốn nhắc nữa.","Các cháu cứ lo việc học đi. Nhà cửa có gì thì báo bà.");
            D("M3_NEIGHBOR_TALK","Người hàng xóm","M3_NEIGHBOR",null,"Bác ở đây từ trước. Nhà ấy có đứa bé gái mất, rồi lại xảy ra chuyện vợ chồng nó.","Người vợ giết chồng rồi tự vẫn. Bác chỉ biết chuyện xảy ra như thế, còn đầu đuôi thì không dám nói bừa.");
            D("M3_ELDER_TALK","Người biết việc thờ cúng","M3_RENOVATION","M3_ELDER","Nhà đã sửa qua, nhưng ô gạch trước cửa phòng phía sau vẫn còn. Lúc bối rối, nhìn thứ quen thuộc ấy mà định đường.","Cửa phụ ở phía bếp có chốt một vạch. Các cháu cầm vật này, giữ bên mình. Ta chỉ biết chừng ấy, không dám nhận đã hiểu hết chuyện nhà người ta.");
            D("M3_PACK_TALK","Cả nhóm",null,"M3_PACK","Nam: Giấy tờ và lời kể đều chỉ về căn nhà này. Bà đã giấu chuyện, còn gia đình cũ lại có quan hệ với nhà tớ.","Bia: Vậy dọn đi. Cứ thu xếp đồ, xuống dưới rồi tính chỗ khác.","Băng: Sách vở với quần áo gói xong rồi. Đi cùng nhau, đừng để ai ở lại một mình.");
            var house=R("M3_HOME","Phòng khách · sáng hôm sau",3,"living",
                Read("M3_READ_LEASE","Xem giấy thuê nhà","M3_LEASE","",.19f,.61f,.13f,.14f,Art("fd-010")),
                Go("M3_HOME_PHONE","Gọi điện về nhà ›","M3_PHONE",.02f,.28f,.18f,.11f),
                Go("M3_HOME_STREET","Ra đầu ngõ ›","M3_STREET",.02f,.67f,.18f,.09f),
                Go("M3_HOME_BOARD","Đối chiếu lời kể ›","M3_BOARD",.44f,.65f,.22f,.10f),
                Go("M3_HOME_PACK","Lên gác gom hành lý ›","M3_PACK_ROOM",.77f,.43f,.20f,.12f));
            var phone=R("M3_PHONE","Điện thoại bàn · hỏi chuyện nhà",3,"bedroom",
                Talk("M3_CALL_FAMILY","Gọi người nhà","M3_FAMILY_TALK",.12f),
                Talk("M3_CALL_GRANDMA","Gọi bà cho thuê","M3_GRANDMA_TALK",.38f),
                Go("M3_PHONE_BACK","Xuống phòng khách ›","M3_HOME",.78f,.56f,.19f,.10f));
            var neighbor=Talk("M3_ASK_NEIGHBOR","Hỏi người hàng xóm","M3_NEIGHBOR_TALK",.14f);Person(neighbor,"Hàng xóm",.20f);
            R("M3_STREET","Đầu ngõ · hỏi người từng biết nhà",3,"alley",neighbor,
                Go("M3_STREET_SHOP","Ghé hàng tạp hóa ›","M3_SHOP",.31f,.30f,.18f,.13f),
                Go("M3_STREET_HOME","Trở về nhà ›","M3_HOME",.82f,.55f,.16f,.10f));
            var elder=Talk("M3_ASK_ELDER","Hỏi chuyện lối đi cũ","M3_ELDER_TALK",.14f);Person(elder,"Người lớn tuổi",.18f);
            var receive=Pick("M3_TAKE_WARD","Nhận vật trấn",ward,.40f,.57f);receive.visibleAfterPuzzle="M3_ELDER";
            R("M3_SHOP","Hàng đầu ngõ · mua ít đồ mang theo",3,"alley",elder,receive,
                Pick("M3_BUY_INCENSE","Mua bó nhang",incense,.57f,.56f),Pick("M3_BUY_MATCHES","Mua diêm",matches,.70f,.56f),Pick("M3_BUY_BATTERIES","Mua pin",batteries,.82f,.56f),
                Go("M3_SHOP_BACK","Về đầu ngõ ›","M3_STREET",.81f,.31f,.17f,.10f));
            var evidence=new[]{"M3_LEASE","M3_FAMILY","M3_GRANDMA","M3_NEIGHBOR"};
            var crime=Inspect("M3_FACT_CRIME","Căn nhà từng có án mạng",.08f,.34f,.38f,.09f,"Lời hàng xóm khớp với giấy tờ và lời người nhà.");crime.requiredClues=evidence;crime.solvesPuzzle="M3_FACT_CRIME";
            var hidden=Inspect("M3_FACT_HIDDEN","Bà cho thuê đã giấu chuyện",.52f,.34f,.38f,.09f,"Bà biết gia đình cũ, nhưng đã không nói chuyện xảy ra tại nhà.");hidden.requiredClues=evidence;hidden.solvesPuzzle="M3_FACT_HIDDEN";
            var kin=Inspect("M3_FACT_KIN","Nam có quan hệ phía người chồng",.08f,.47f,.38f,.09f,"Tên trên giấy thuê và dấu dòng họ cùng khớp với lời người nhà.");kin.requiredClues=evidence;kin.solvesPuzzle="M3_FACT_KIN";
            var combine=Inspect("M3_COMPARE","Chốt những điều đã có chứng cứ",.52f,.60f,.38f,.10f,"Ba điều đã khớp. Chưa thể kết luận vì sao bi kịch xảy ra.");combine.requiredPuzzles=new[]{"M3_FACT_CRIME","M3_FACT_HIDDEN","M3_FACT_KIN"};combine.solvesPuzzle="M3_COMPARE";combine.checkpointAfter=true;
            R("M3_BOARD","Đối chiếu · những thông tin không khớp",3,"living",crime,hidden,kin,combine,
                Inspect("M3_WRONG_FACT","Đã biết nguyên nhân cái chết của bé?",.52f,.47f,.38f,.09f,"Chưa đủ chứng cứ. Lời kể ngoài ngõ chưa nói rõ điều ấy."),
                Go("M3_BOARD_BACK","Rời bàn đối chiếu ›","M3_HOME",.03f,.68f,.25f,.09f));
            var takeKey=Pick("M3_TAKE_SIDEKEY","Lấy chìa cửa phụ",sideKey,.47f,.47f);takeKey.visibleAfterPuzzle="M3_COMPARE";
            var pack=Talk("M3_PACK_GROUP","Gom đồ, cùng nhau chuyển trọ","M3_PACK_TALK",.10f);
            pack.requiredPuzzles=new[]{"M3_COMPARE"};pack.requiredClues=new[]{"M3_RENOVATION"};pack.requiredEvents=new[]{"pickup:RUSH_SIDEKEY","pickup:RUSH_WARD"};
            pack.lockedResponse="Chưa thu xếp đủ. Hãy đối chiếu lời kể, lấy chìa cửa phụ và nhận vật trấn ở hàng đầu ngõ.";
            var leave=Go("M3_LEAVE","Xuống cầu thang rời nhà ›","M4_LOOP_A",.77f,.58f,.20f,.11f);leave.requiredEvent="dialogue:M3_PACK_TALK";leave.solvesPuzzle="M4_BEGIN";leave.checkpointAfter=true;
            R("M3_PACK_ROOM","Phòng ngủ · thu xếp hành lý",3,"bedroom",takeKey,pack,leave,
                Go("M3_PACK_BACK","Quay xuống phòng khách ›","M3_HOME",.03f,.68f,.25f,.09f));
            // One explicit evidence milestone helps the objective without guessing what the player knows.
            house.hotspots.First(h=>h.id=="M3_HOME_BOARD").solvesPuzzle="M3_EVIDENCE";
        }

        static void BuildM4()
        {
            C("M4_FIXED_A","Dấu mốc ở chiếu nghỉ","Lượt thứ nhất: trước cửa phòng phía sau vẫn là ô gạch bông khuyết cánh. Biển phòng và hướng cầu thang trông không giống lúc sáng.");
            C("M4_FIXED_B","Dấu mốc vẫn còn nguyên","Lượt kế tiếp: biển phòng đã đổi, nhưng ô gạch khuyết cánh ở nguyên chỗ. Sơ đồ sửa nhà chỉ đường từ đây về phía bếp và cửa phụ.");
            C("M4_EXIT_CLUE","Cửa sau không dẫn ra ngõ","Cánh cửa vừa mở đã đưa cả nhóm trở về lối vào. Phía sau chỉ còn một bức tường kín. Căn nhà và đồ đạc đều đã đổi cùng một lúc.");
            C("M4_WINDOW_CLUE","Bên ngoài cửa sổ","Ngoài cửa sổ không còn là ngõ quen thuộc. Những khoảng tối không nối được với đường phố. Không thể bước ra theo lối này.");
            C("M4_OBJECT_CLUE","Căn phòng trong ảnh","Căn phòng phía sau vốn đóng kín nay đã mở được. Tủ gỗ, thỏ vải và chỗ đặt đồ đều giống ảnh gia đình treo ở lối vào.");
            foreach(var name in new[]{"A","B"}){
                var mark=Read("M4_MARK_"+name,"Nhìn ô gạch trước phòng phía sau",name=="A"?"M4_FIXED_A":"M4_FIXED_B",name=="A"?"M4_MARK_A":"M4_MARK_B",.51f,.65f,.12f,.10f,null);
                var down=Go("M4_STAIRS_"+name,"Thử xuống cầu thang",name=="A"?"M4_LOOP_B":"M4_LOOP_A",.78f,.50f,.18f,.11f);
                var door=Go("M4_WRONG_"+name,"Phòng "+(name=="A"?"203":"302")+" · thử đi lối này",name=="A"?"M4_LOOP_B":"M4_LOOP_A",.26f,.26f,.17f,.13f);
                down.response=door.response="Đi hết lối, cả nhóm lại đứng trước chiếu nghỉ cũ.";
                var correct=Go("M4_ROUTE_"+name,"Theo dấu gạch, tìm lối về bếp ›","M4_SIDE",.03f,.49f,.31f,.11f);
                correct.requiredPuzzles=new[]{"M4_MARK_A","M4_MARK_B"};correct.requiredClues=new[]{"M3_RENOVATION","M1_ROUTE_CLUE"};correct.solvesPuzzle="M4_LOOP";correct.checkpointAfter=true;
                correct.lockedResponse="Đừng vội theo biển phòng. Cần quan sát dấu mốc ở hai lượt và đối chiếu sơ đồ sửa nhà.";
                var room=R("M4_LOOP_"+name,"Chiếu nghỉ · phòng "+(name=="A"?"203":"302"),4,"hall",mark,down,door,correct);
                room.nightScene=true;
                if(name=="B") {
                    var shadow=Inspect("M4_FATHER_GLIMPSE","Bóng người thoáng qua cầu thang",.62f,.22f,.17f,.50f,"Một tiếng ho khan. Bóng người đàn ông vụt khuất phía cầu thang.");
                    Fleeting(shadow,new Rect(.62f,.22f,.17f,.50f),.32f);
                    room.hotspots=room.hotspots.Concat(new[]{shadow}).ToArray();
                }
            }
            var unlock=Inspect("M4_UNLOCK","Dùng chìa mở chốt một vạch",.51f,.37f,.16f,.22f,"Chốt vừa khít dấu trên chìa. Cửa phụ đã mở khóa.");
            unlock.kind=InteractionKind.UseItem;unlock.item=sideKey;unlock.requiredPuzzle="M4_LOOP";unlock.requiredClues=new[]{"M3_RENOVATION"};unlock.solvesPuzzle="M4_SIDE_DOOR";unlock.checkpointAfter=true;unlock.hiddenAfterPuzzle="M4_SIDE_DOOR";
            var open=Go("M4_OPEN_DOOR","Mở cửa phụ, bước ra ngoài ›","M4_PAST_ENTRY",.49f,.25f,.22f,.39f);
            open.requiredPuzzle="M4_SIDE_DOOR";open.visibleAfterPuzzle="M4_SIDE_DOOR";open.opensPastDoor=true;open.solvesPuzzle="M4_CHANGED";open.checkpointAfter=true;
            open.response="Cửa mở. Chỉ một bước chân, cả nhóm đã trở lại lối vào — nhưng toàn bộ căn nhà là một hình dạng khác.";
            var side=R("M4_SIDE","Cửa phụ sau bếp",4,"kitchen",unlock,open,Go("M4_SIDE_BACK","Quay về chiếu nghỉ ›","M4_LOOP_A",.02f,.53f,.20f,.10f));side.nightScene=true;
            var past=R("M4_PAST_ENTRY","Lối vào · căn nhà năm xưa",4,"living-past",
                Read("M4_CHECK_EXIT","Kiểm tra cánh cửa vừa đi qua","M4_EXIT_CLUE","M4_EXIT",.02f,.53f,.20f,.13f,null),
                Read("M4_CHECK_WINDOW","Nhìn ra cửa sổ","M4_WINDOW_CLUE","M4_WINDOW",.06f,.26f,.15f,.23f,null),
                Go("M4_PAST_UP","Lên chiếu nghỉ ›","M4_PAST_HALL",.78f,.38f,.18f,.18f));MakePast(past);
            var hall=R("M4_PAST_HALL","Hành lang cũ · một cửa phòng vừa hiện ra",4,"hall-past",
                Go("M4_TO_HIDDEN","Cửa phòng trong ảnh ›","M4_HIDDEN",.145f,.25f,.09f,.44f),
                Go("M4_PAST_DOWN","Xuống lối vào ›","M4_PAST_ENTRY",.78f,.56f,.18f,.13f));MakePast(hall);
            var child=R("M4_HIDDEN","Căn phòng bị sửa mất",4,"hidden-room",
                Read("M4_MATCH_OBJECT","Đối chiếu thỏ vải với ảnh","M4_OBJECT_CLUE","M4_OBJECT",.53f,.52f,.14f,.18f,Art("fd-003")),
                Inspect("M4_CONFIRM","Căn nhà đã khép kín quanh chúng ta",.12f,.31f,.36f,.13f,"Cửa ra không còn, bên ngoài đã đổi, căn phòng trong ảnh lại hiện ra. Không phải chỉ đi lạc. Cả nhóm đang bị giữ trong một phiên bản khác của căn nhà."),
                Go("M4_HIDDEN_BACK","Ra hành lang cũ ›","M4_PAST_HALL",.84f,.48f,.14f,.18f));MakePast(child);
            var rabbit=child.hotspots.First(h=>h.id=="M4_MATCH_OBJECT");
            // Feet rest on the low cabinet, rather than floating in front of its doors.
            rabbit.artworkBounds=new Rect(.498125f,.406f,.05625f,.10f);
            rabbit.bounds=new Rect(.503f,.411f,.046f,.091f);
            var confirm=child.hotspots.First(h=>h.id=="M4_CONFIRM");confirm.requiredPuzzles=new[]{"M4_EXIT","M4_WINDOW","M4_OBJECT"};
            confirm.visibleAfterPuzzles=confirm.requiredPuzzles.ToArray();confirm.hiddenAfterPuzzle="M4_COMPLETE";
            confirm.solvesPuzzle="M4_COMPLETE";confirm.checkpointAfter=true;
            var finish=Go("M4_REST","Cả nhóm ngồi lại tính đường ›","M4_MILESTONE",.30f,.68f,.36f,.09f);finish.visibleAfterPuzzle="M4_COMPLETE";child.hotspots=child.hotspots.Concat(new[]{finish}).ToArray();
            var milestone=R("M4_MILESTONE","Cuối Màn 4 · phía sau cánh cửa",4,"living-past");MakePast(milestone);
            milestone.narration="CĂN NHÀ KHÔNG CÒN LỐI RA\n\nBốn người hiểu rằng muốn thoát, họ phải lần lại chuyện cũ ngay trong những căn phòng này.\n\nMàn 4 hoàn tất · câu chuyện còn tiếp.";
        }

        // Camera guides use the user's two-floor plan as their shared coordinate system.
        static void ApplyPlanLayout()
        {
            var bedroomDoor=new Rect(.51f,.14f,.10f,.59f);
            var rearDoor=new Rect(.42f,.14f,.12f,.60f);
            var wcDoor=new Rect(.685f,.14f,.09f,.59f);
            var frontBed=new Rect(.44f,.12f,.12f,.65f);
            var frontShrine=new Rect(.25f,.12f,.14f,.65f);
            // One generous target covers the entire painted flight, from top to bottom.
            var stairsUp=new Rect(.675f,.105f,.325f,.825f);
            foreach(var h in rooms.SelectMany(r=>r.hotspots).Where(h=>h.id=="M1_LIVING_UP"||h.id=="M4_PAST_UP"))
                h.bounds=stairsUp;
            foreach(var room in rooms.Where(r=>r.presentBackground==BG("living-past"))) {
                var photo=Inspect(room.id=="M4_PAST_ENTRY"?"M4_FAMILY_PHOTO":"M4_FINAL_FAMILY_PHOTO","Bức ảnh gia đình (?)",.414f,.271f,.093f,.128f,FamilyPhotoDescription);
                photo.kind=InteractionKind.ReadClue;photo.clueId="M3_PHOTO";
                HangFamilyPhoto(photo);room.hotspots=room.hotspots.Concat(new[]{photo}).ToArray();
            }
            var stairGuard=new Rect(.735f,.56f,.25f,.30f);
            // Place bowl feet on the painted tray; the near pair is slightly larger.
            var bowlArt=new[]{
                new Rect(.422f,.695f,.0366f,.065f),new Rect(.4845f,.695f,.0366f,.065f),
                new Rect(.419f,.731f,.040f,.071f),new Rect(.482f,.731f,.040f,.071f),
                new Rect(.5207f,.7317f,.02925f,.052f)
            };
            for(int n=0;n<bowlArt.Length;n++) {
                var bowl=H(n==4?"M1_BOWL_LOOK":"M1_RICE_"+n);
                var rect=bowlArt[n];bowl.artworkBounds=rect;
                bowl.bounds=new Rect(rect.x-.004f,rect.y+.008f,rect.width+.008f,rect.height-.008f);
            }
            foreach(var room in rooms.Where(r=>r.presentBackground==BG("bedroom")))
                foreach(var h in room.hotspots) {
                    if(h.id=="M1_BED_OUT"||h.id=="M1_NIGHT_OUT"||h.id=="M3_PHONE_BACK"||h.id=="M3_PACK_BACK"||h.id=="M3_LEAVE")h.bounds=bedroomDoor;
                    if(h.id=="M1_KEY_PICK")h.bounds=new Rect(.63f,.64f,.06f,.07f);
                    if(h.id=="M1_CABINET_USE")h.bounds=new Rect(.29f,.12f,.17f,.73f);
                    if(h.id=="M1_NOTE_READ"){h.bounds=new Rect(.398f,.375f,.038f,.08f);h.artwork=null;}
                    if(h.id=="M1_SLEEP")h.bounds=new Rect(.015f,.80f,.23f,.09f);
                    if(h.id=="M1_PACK"){h.bounds=new Rect(.748f,.682f,.10f,.13f);h.artwork=null;}
                    if(h.id=="M3_TAKE_SIDEKEY")h.bounds=new Rect(.35f,.54f,.08f,.10f);
                    if(h.id=="M3_LEAVE")h.visibleAfterPuzzle="M3_PACK";
                    if(h.id=="M3_PACK_BACK")h.hiddenAfterPuzzle="M3_PACK";
                }
            foreach(var room in rooms.Where(r=>r.presentBackground==BG("hall"))) {
                bool twoViews=room.ending==StoryEnding.None;
                if(twoViews)room.reverseBackground=BG("hall-reverse");
                room.startReversed=room.id=="M1_HALL_RETURN"||room.id=="DEMO_CHASE_HALL";
                foreach(var h in room.hotspots) {
                    if(h.id=="M1_HALL_BED"||h.id=="M1_RETURN_BED"||h.id=="DEMO_ESCAPE_BED"){h.bounds=frontBed;h.reverseView=true;h.sceneHotspot=true;}
                    if(h.id=="M1_HALL_SHRINE"||h.id=="DEMO_ESCAPE_SHRINE"){h.bounds=frontShrine;h.reverseView=true;h.sceneHotspot=true;}
                    if(h.id=="M1_HALL_WC"||h.id=="M1_NIGHT_TO_WC")h.bounds=wcDoor;
                    if(h.id=="M1_BED3")h.bounds=rearDoor;
                    // The stairwell guard is the broad navigation target, beside the old floor patch.
                    if(h.id=="M1_HALL_DOWN"||h.id.StartsWith("M4_STAIRS_"))h.bounds=stairGuard;
                    if(h.id.StartsWith("M4_WRONG_"))h.bounds=rearDoor;
                    if(h.id.StartsWith("M4_MARK_"))h.bounds=new Rect(.20f,.75f,.08f,.10f);
                    if(h.id.StartsWith("M4_ROUTE_"))h.bounds=new Rect(.49f,.80f,.13f,.075f);
                    if(h.id=="M1_FLOAT")h.bounds=new Rect(.56f,.34f,.10f,.36f);
                    if(h.id=="M1_BALLOON_RETURN"){h.bounds=new Rect(.45f,.76f,.08f,.09f);h.reverseView=true;}
                }
            }
            H("M4_TO_HIDDEN").bounds=rearDoor;
            H("M4_PAST_DOWN").bounds=stairGuard;
            // The old-world hall has the same two camera directions as the ordinary hall.
            Room("M4_PAST_HALL").reverseBackground=BG("hall-reverse-past");
            H("M4_HIDDEN_BACK").bounds=new Rect(.872f,.12f,.128f,.67f);
        }

        static void HangFamilyPhoto(AdventureHotspot photo)
        {
            photo.artwork=BG("family-photo-obscured");
            photo.artworkBounds=new Rect(.4095f,.249f,.100f,.178f);
            photo.bounds=new Rect(.414f,.271f,.093f,.128f);
            photo.response=FamilyPhotoDescription;photo.sceneHotspot=true;
        }

        static void Fleeting(AdventureHotspot target,Rect bounds,float seconds,bool approaches=false,string followUp=null)
        {
            target.artwork=null;target.stickFigure=false;target.artworkBounds=bounds;target.bounds=bounds;
            target.apparitionSeconds=seconds;target.apparitionApproaches=approaches;target.afterApparition=followUp;
            target.hiddenAfterEvent="interaction:"+target.id;target.sceneHotspot=true;
        }

        static AdventureRoom R(string id,string title,int chapter,string bg,params AdventureHotspot[] hs){var r=new AdventureRoom{id=id,title=title,chapter=chapter,subtitle="MÀN "+chapter+" · "+(chapter==3?"CHUYỆN NHÀ CHỦ CŨ":chapter==4?"CÁNH CỬA TRỞ VỀ":"NHỮNG NGÀY Ở TRỌ"),presentBackground=BG(bg),pastBackground=BG(bg),presentOnly=true,hotspots=hs};rooms.Add(r);return r;}
        static void MakePast(AdventureRoom r){r.pastOnly=true;r.presentOnly=false;}
        static AdventureRoom Room(string id)=>rooms.First(r=>r.id==id);
        static AdventureHotspot H(string id)=>rooms.SelectMany(r=>r.hotspots).First(h=>h.id==id);
        static AdventureHotspot Inspect(string id,string label,float x,float y,float w,float h,string response)=>new AdventureHotspot{id=id,label=label,kind=InteractionKind.Inspect,bounds=new Rect(x,y,w,h),response=response};
        static AdventureHotspot Go(string id,string label,string dest,float x,float y,float w,float h){var a=Inspect(id,label,x,y,w,h,"Đã tới lối tiếp theo.");a.kind=InteractionKind.Travel;a.destinationRoom=dest;a.sceneHotspot=true;return a;}
        static AdventureHotspot Read(string id,string label,string clue,string puzzle,float x,float y,float w,float h,Sprite art){var a=Inspect(id,label,x,y,w,h,"Nam ghi lại điều vừa thấy vào sổ.");a.kind=InteractionKind.ReadClue;a.clueId=clue;a.solvesPuzzle=puzzle;a.artwork=art;a.sceneHotspot=true;return a;}
        static AdventureHotspot Talk(string id,string label,string dialogue,float x){var a=Inspect(id,label,x,.42f,.24f,.12f,"Cuộc chuyện trò tiếp tục.");a.kind=InteractionKind.Talk;a.dialogueId=dialogue;return a;}
        static AdventureHotspot Pick(string id,string label,ItemDefinition item,float x,float y){var a=Inspect(id,label,x,y,.11f,.15f,"Đã cất "+item.displayName.ToLowerInvariant()+" vào túi.");a.kind=InteractionKind.Pickup;a.item=item;a.sceneHotspot=true;return a;}
        static void Person(AdventureHotspot h,string name,float x){h.artwork=null;h.stickFigure=true;h.characterTag=name;h.artworkBounds=new Rect(x,.26f,.19f,.47f);h.bounds=new Rect(x+.025f,.27f,.14f,.44f);h.sceneHotspot=true;}
        static void C(string id,string title,string body)=>clues.Add(new ClueDefinition{id=id,title=title,body=body});
        static void D(string id,string speaker,string clue,string puzzle,params string[] lines){var d=dialogues.FirstOrDefault(x=>x.id==id);if(d==null){d=new DialogueDefinition{id=id};dialogues.Add(d);}d.speaker=speaker;d.clueOnComplete=clue;d.puzzleOnComplete=puzzle;d.lines=lines;}
        static AdventureObjective O(string id,string text)=>new AdventureObjective{afterPuzzle=id,text=text};
        static Sprite BG(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot+"/"+name+".png");
        static Sprite Art(string id){var path=Directory.GetFiles("Assets/FabricatedDawn/Art/AssetVault","*.png",SearchOption.AllDirectories).FirstOrDefault(p=>new DirectoryInfo(Path.GetDirectoryName(p)).Name.StartsWith(id+"_",StringComparison.Ordinal));return path==null?null:AssetDatabase.LoadAssetAtPath<Sprite>(path.Replace('\\','/'));}
        static ItemDefinition Item(string id,string title,string purpose,string art){var path=Data+"/"+id+".asset";var i=AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);if(i==null){i=ScriptableObject.CreateInstance<ItemDefinition>();AssetDatabase.CreateAsset(i,path);}i.id=id;i.displayName=title;i.purpose=purpose;i.icon=Art(art);i.uses=1;EditorUtility.SetDirty(i);items.Add(i);return i;}
        static void ImportArt(){if(!Directory.Exists(ArtRoot))return;foreach(var file in Directory.GetFiles(ArtRoot,"*.png")){var t=AssetImporter.GetAtPath(file.Replace('\\','/')) as TextureImporter;if(t==null)continue;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.maxTextureSize=4096;t.SaveAndReimport();}}
    }
}
