# Mở và phát triển các chapter

Project Unity đang dùng trên máy: `F:/Ổ D/Project Dawn/Game`, phiên bản 6000.6.6f1.

| Phần | Scene | Nội dung riêng |
| --- | --- | --- |
| Mở đầu | `Opening/Opening.unity` | `Opening/Opening.asset` |
| Chapter 1 — Những ngày ở trọ | `Chapter01/Chapter01.unity` | `Chapter01/Chapter01.asset` |
| Chapter 2 — Người thứ năm | `Chapter02/Chapter02.unity` | `Chapter02/Chapter02.asset` |
| Chapter 3 — Chuyện nhà chủ cũ | `Chapter03/Chapter03.unity` | `Chapter03/Chapter03.asset` |
| Chapter 4 — Cánh cửa trở về | `Chapter04/Chapter04.unity` | `Chapter04/Chapter04.asset` |
| Chapter 5 | `Chapter05/Chapter05.unity` | `Chapter05/Chapter05.asset` |
| Chapter 6 | `Chapter06/Chapter06.unity` | `Chapter06/Chapter06.asset` |
| Chapter 7 | `Chapter07/Chapter07.unity` | `Chapter07/Chapter07.asset` |
| Chapter 8 | `Chapter08/Chapter08.unity` | `Chapter08/Chapter08.asset` |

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

Dữ liệu của bản trước khi tách nằm ở Development/Fixtures/PreSplitCampaign.asset, chỉ phục vụ regression và kiểm tra checkpoint. Chỉnh nội dung trực tiếp ở asset của chapter chính thức.

## Kiểm tra

- **Game → Kiểm tra các chapter**: kiểm tra asset, scene/build, tham chiếu liên chapter và kiểm tra gameplay trên dữ liệu đã ghép. Report: `Assets/FabricatedDawn/Reports/chapter-structure-checks.json`, `gameplay-checks.json`.
- **Game → Kiểm tra chuyển chapter trong Play**: chạy chuyển scene thật, Continue, tải dự phòng và preview Editor. Dùng save test riêng ở `%TEMP%/FabricatedDawn-ChapterPlay/<lượt>/chapter-play-checks.json`, không ghi save người chơi.

Campaign tích hợp đi từ Opening đến Chapter08. Hai mốc nối nội dung là M4 → M5 và M6 → M7.

Các scene demo Chapter cũ đã được rút khỏi Assets. LegacySceneEntry vẫn nhận đường dẫn lịch sử nếu có ai khôi phục scene cũ để đối chiếu.

## Sửa các lỗi hình ảnh và đoạn nghe chuyện — 05/12/2026

- Ở M1_READY, nghe hết M1_END_TALK sẽ hiện nút **Chơi Vỗ Vai Ma** và đổi hướng dẫn. Nút dùng sự kiện `dialogue:M1_END_TALK` đã có trong checkpoint, nên save đã nghe xong không phải nghe lại. `AdventureHotspot.visibleAfterEvent` là điều kiện hiển thị tùy chọn, không thêm puzzle hay thay schema save.
- M4_SIDE dùng `Art/RushFour/kitchen-side-locked.png` và `kitchen-side-unlocked.png`: đóng/cài chốt → dùng chìa rút chốt → bấm cửa để đổi không gian. M1 vẫn dùng nền bếp mở cửa cũ; bố cục giữ nguyên.
- Biển 203/302 chỉ dựng ở camera nhìn đúng cửa phòng phía sau. Bác quản lý ở DEMO_M2_SHRINE được đặt chân lên sàn và dịch hitbox đi cùng.
- Các đoạn narration thường dùng class `fd-scene-narration` có nền đỡ chữ. Nội dung thoại và màn 5–8 không được thêm trong lượt sửa này.
- Kiểm tra: 42 gameplay + 7 cấu trúc + 5 hành vi sửa lỗi đạt; tour Play riêng 9 nhóm đạt, chuyển chapter/save 11 nhóm đạt. Công cụ kiểm tra trong Tools → Fabricated Dawn → Game; report tương ứng ở Assets/FabricatedDawn/Reports và thư mục test tạm.
- CampaignVerification giữ kiểm tra ID/route/save và nội dung thoại/manh mối; không còn bắt dữ liệu các phòng phải giống nguyên byte bản demo cũ, vì chapter hiện tại đã tiếp tục phát triển.

## Ghép POV trên máy với fullgame — 17/12/2026

Nhánh integration/local-pov-fullgame ghép main fef9388 với fullgame/integration-review 712ffef. Dùng scene/art/encounter của fullgame và giữ bộ POV, sprite nhìn sau, sound bank cùng các sửa điều kiện M5–6 trên máy. UpdateRitualPov chạy từ vòng Update của .Horror.cs; không có camera hay mesh 3D mới.

M5 yêu cầu xem chứng cứ trong hộp trước ba lựa chọn, dùng RUSH_WARD đã mang từ M3 và lưu childTrust/childHarmed. M6 phải nghe xong giấc mơ; đoán sai được thử lại, bảo hộ chỉ vỡ một lần và checkpoint sau thoát được lưu. Luồng M6→M7 tiếp tục dùng fullgame.

IntegrationMergeSetup chỉ nối thư viện, điều kiện và preview đã kiếm được; không chạy generator để tái sinh bố cục. Chapter56Verification/PlayVerification giữ các kiểm tra riêng M5–6 và nhận cả campaign 6 hoặc 8 màn. RitualPovVerification kiểm tra riêng hai lựa chọn và việc không hiện lại mặt ma.
