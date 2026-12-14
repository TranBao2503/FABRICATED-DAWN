# Mở và phát triển các màn

**Thuật ngữ:** `Chapter01–06` là tên kỹ thuật của Màn 1–4 trong project. Tài liệu không quy định gộp hai màn thành một chương cốt truyện; không dùng tên thư mục để suy ra cách chia chương.

Project Unity: `F:\Ổ D\Project Dawn\Game`, phiên bản 6000.6.6f1. Thư mục gốc bên trong Unity: `Assets/FabricatedDawn/Chapters`.

| Phần | Scene | Nội dung riêng |
| --- | --- | --- |
| Mở đầu | `Opening/Opening.unity` | `Opening/Opening.asset` |
| Chapter 1 — Những ngày ở trọ | `Chapter01/Chapter01.unity` | `Chapter01/Chapter01.asset` |
| Chapter 2 — Người thứ năm | `Chapter02/Chapter02.unity` | `Chapter02/Chapter02.asset` |
| Chapter 3 — Chuyện nhà chủ cũ | `Chapter03/Chapter03.unity` | `Chapter03/Chapter03.asset` |
| Chapter 4 — Cánh cửa trở về | `Chapter04/Chapter04.unity` | `Chapter04/Chapter04.asset` |
| Chapter 5 — Những người chưa đi | `Chapter05/Chapter05.unity` | `Chapter05/Chapter05.asset` |
| Chapter 6 — Lời báo mộng | `Chapter06/Chapter06.unity` | `Chapter06/Chapter06.asset` |

Mỗi asset chapter chứa phòng, hotspot, lời thoại và manh mối do màn đó sở hữu. Những manh mối được tham chiếu qua nhiều màn vẫn được tra trong campaign chung. Ảnh dùng lại giữ nguyên ở Art; vật phẩm dùng chung tiếp tục dùng đúng asset/GUID hiện có, không tạo bản sao theo từng màn.

## Chơi và preview

- Chơi liên tục: mở Opening → Play → Bắt đầu. Hoặc Tiếp tục để tải save đang có, kể cả save được ghi trước lúc tách chapter.
- Làm việc từng màn: Tools → Fabricated Dawn → Game → Mở Chapter tương ứng; Play → Bắt đầu. Chỉ trong Editor, hệ thống dùng checkpoint đầu màn được tạo bằng cách đi qua đúng luồng cũ. Đây không phải tính năng chọn chapter trong bản build.
- Tiếp tục/tải dự phòng sẽ tự tới scene sở hữu phòng đã lưu. Inventory, manh mối, sự kiện, câu đố, lựa chọn và thế giới được giữ khi chuyển scene. Thao tác đi sang phòng vẫn bỏ chọn vật theo luật runtime cũ.
- ID save tạm giữ `fabricated-dawn-rush-four-v1` để tương thích save cũ; tên này không có nghĩa game vẫn chạy từ scene RushDemo.

## Sửa ở đâu

- Phòng, vị trí tương tác, thoại và manh mối: sửa `.asset` của chapter trong Inspector; giữ nguyên ID đang dùng.
- Cấu hình chung và thứ tự objective: `Shared/GameSettings.asset`. File này chỉ giữ cấu hình, được ghép với các chapter khi chạy.
- Hình ảnh: thư mục Art dùng chung. Không đổi bố cục hay tạo art trong lượt tách này.
- UI và chuyển chapter: `Assets/FabricatedDawn/Integrations/HorrorCaseFile/CaseFileAdventureUI.cs` và `CaseFileAdventureUI.Chapters.cs`.
- Schema: package `Packages/com.4koq.fabricated-dawn/Runtime/AdventureChapterDefinition.cs`, `AdventureCampaignDefinition.cs` và `AdventureDefinition.cs`.

`CampaignSetup.Migrate` chỉ phục vụ lần chuyển từ bản gộp, không sinh lại nội dung đang sửa. Nó từ chối chạy khi Game.asset đã tồn tại. Bản gộp được giữ ở `Data/DemoFour/RushDemo.asset` để đối chiếu; không chỉnh bản đó rồi chờ các chapter mới tự đổi theo. Các setup/tour cũ dùng scene trong `Development/LegacyScenes`.

## Kiểm tra

- **Game → Kiểm tra các chapter**: kiểm tra asset, scene/build, tham chiếu liên chapter và 42 kiểm tra gameplay trên dữ liệu đã ghép. Report: `Assets/FabricatedDawn/Reports/chapter-structure-checks.json`, `gameplay-checks.json`.
- **Game → Kiểm tra chuyển chapter trong Play**: chạy chuyển scene thật, Continue, tải dự phòng và preview Editor. Dùng save test riêng ở `%TEMP%/FabricatedDawn-ChapterPlay/<lượt>/chapter-play-checks.json`, không ghi save người chơi.

Chỉ tách phần đã có: Mở đầu và Màn 1–6. Màn 7–8 chưa được triển khai; cuối Màn 6 là điểm chuyển tiếp đang phát triển, chưa phải ending thường.

Khi mở nhầm scene cũ `Development/LegacyScenes/ChapterOne.unity` rồi bấm Play, Editor tự chạy `Chapters/Chapter01/Chapter01.unity`. `RushDemo`/`StoryDemo` cũ dẫn về Opening. `LegacySceneEntry.cs` chỉ chuyển đường vào trong Editor, khôi phục thiết lập Play trước đó sau khi vào game; tour regression cũ được gọi tường minh vẫn có thể chạy. Art cũ giữ làm tư liệu, không dùng trong các chapter hiện tại.

## Sửa các lỗi hình ảnh và đoạn nghe chuyện — 05/12/2026

- Ở M1_READY, nghe hết M1_END_TALK sẽ hiện nút **Chơi Vỗ Vai Ma** và đổi hướng dẫn. Nút dùng sự kiện `dialogue:M1_END_TALK` đã có trong checkpoint, nên save đã nghe xong không phải nghe lại. `AdventureHotspot.visibleAfterEvent` là điều kiện hiển thị tùy chọn, không thêm puzzle hay thay schema save.
- M4_SIDE dùng `Art/RushFour/kitchen-side-locked.png` và `kitchen-side-unlocked.png`: đóng/cài chốt → dùng chìa rút chốt → bấm cửa để đổi không gian. M1 vẫn dùng nền bếp mở cửa cũ; bố cục giữ nguyên.
- Biển 203/302 chỉ dựng ở camera nhìn đúng cửa phòng phía sau. Bác quản lý ở DEMO_M2_SHRINE được đặt chân lên sàn và dịch hitbox đi cùng.
- Các đoạn narration thường dùng class `fd-scene-narration` có nền đỡ chữ. Nội dung thoại và màn 5–8 không được thêm trong lượt sửa này.
- Kiểm tra: 42 gameplay + 7 cấu trúc + 5 hành vi sửa lỗi đạt; tour Play riêng 9 nhóm đạt, chuyển chapter/save 11 nhóm đạt. Công cụ kiểm tra trong Tools → Fabricated Dawn → Game; report tương ứng ở Assets/FabricatedDawn/Reports và thư mục test tạm.
- CampaignVerification giữ kiểm tra ID/route/save và nội dung thoại/manh mối; không còn bắt dữ liệu các phòng phải giống nguyên byte bản demo cũ, vì chapter hiện tại đã tiếp tục phát triển.

## Âm thanh đã ghép

Mở đầu và Màn 1–4 dùng chung `Audio/Settings/CaseFileSounds.asset`. Tạm dừng → Âm thanh để chỉnh mức phát. Không sửa dữ liệu chapter chỉ để gắn cue; xem [SOUND.md](SOUND.md).

## Tích hợp Màn 5–6 — 14/12/2026

Hai file gốc từ origin/Chapter5 (801a95e) đã chuyển vào Integration/Editor thành ChapterFiveSetup.cs và ChapterSixSetup.cs, nối qua Chapter56Setup. Setup chỉ thêm Chapter05–06 lần đầu; nếu đã có thì kiểm tra, không tái sinh/ghi đè nội dung các chapter cũ. Opening vẫn đứng đầu build.

M4_MILESTONE có thêm một lối M4_TO_CHAPTER5, chỉ hiện sau mốc kết Màn 4. Màn 5–6 nhận nguyên trạng thái quá khứ, inventory, sự kiện và lựa chọn từ các màn trước. contentId và schema checkpoint giữ nguyên; các lối mới mở khóa phòng đích theo tiến độ để checkpoint cũ đi tiếp được. Các lựa chọn của bé cập nhật childTrust/childHarmed; phòng thờ chỉ mất bảo hộ thật sau giấc mơ và đối chiếu đúng. M6 không chuyển bản đồ sang quá khứ lần nữa.

Chapter56Verification kiểm tra logic; Chapter56PlayVerification chạy UI, chuyển scene M4→5→6, Continue từ Opening, lựa chọn trả đồ/làm hại và thoát phòng thờ bằng save test riêng. Bộ kiểm tra Màn 1–4 vẫn được giữ; phần kết M4 nay là milestone dẫn tiếp, không kết thúc campaign.

Art M5–6 dùng lại RushFour và palette chung; nơi chưa có ảnh riêng đang dùng tạm ảnh/đồ vật hiện có, không tự sinh thêm ma hay đổi bố cục. Bộ khóa 19 PNG/meta giữ nguyên. .gitattributes giữ LF cho meta đã khóa để checkout Windows không làm sai hash.
