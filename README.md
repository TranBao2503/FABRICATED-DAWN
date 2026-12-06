# Fabricated Dawn

Game kinh dị giải đố point-and-click Việt Nam, bối cảnh Hà Nội năm 2004. Project chính là **Game/**, Unity **6000.6.6f1**. Nội dung hiện có đã tách thành Mở đầu và Chapter 1–4, mỗi phần có scene và dữ liệu riêng.

## Mở game

1. Mở thư mục `Game` trong Unity Hub.
2. Mở `Assets/FabricatedDawn/Chapters/Opening/Opening.unity`, bấm Play → Bắt đầu/Tiếp tục.
3. Hoặc menu **Tools → Fabricated Dawn → Game → Mở game**. Các mục Mở Chapter 1–4 cho phép mở từng màn để làm việc.

Trong Editor, mở riêng một chapter rồi Bắt đầu sẽ preview đúng phần đó với trạng thái đầu màn được lấy từ luồng chơi cũ. Khi chơi từ Mở đầu, game tự chuyển scene, giữ inventory, manh mối, lựa chọn và save. Chưa thêm menu chọn chapter cho người chơi.

## Tìm đúng thư mục

| Thư mục | Chứa gì |
| --- | --- |
| `Game/Assets/FabricatedDawn/Chapters/` | Game.asset, Mở đầu, Chapter01–04 và thiết lập dùng chung. |
| `Game/Assets/FabricatedDawn/Art/` | Art dùng chung, giữ nguyên hình và GUID. |
| `Game/Assets/FabricatedDawn/Development/LegacyScenes/` | Các scene demo/toolkit cũ, được loại khỏi danh sách build đang bật. |
| `docs/` | Bàn giao, cách làm việc và bản đồ thư mục. |
| `tools/` | Plugin Codex, template toolkit và gói phát hành cũ. |
| `references/` | Ảnh tham khảo. |
| `tests/` | Kiểm tra plugin/installer. Kiểm tra gameplay và chuyển scene nằm trong Game. |
| `archive/` | Project scaffold, tài liệu và báo cáo cũ. |

- [Cách mở và sửa từng chapter](docs/CHAPTERS.md)
- [Bàn giao cho người tiếp tục code](docs/HANDOFF.md)
- [Bản đồ thư mục](docs/STRUCTURE.md)
- [Kế hoạch](docs/PROJECT_PLAN.md)

Đây là cấu trúc dự án để phát triển game tiếp từ nội dung hiện có; chưa phải game hoàn thiện. Chapter 5–8 chưa được triển khai. Mục tiêu cuối vẫn đủ tám màn, Bad End và ending thường; chưa có âm thanh và nhân vật vẫn là người que. Google Docs gốc chỉ đọc.
