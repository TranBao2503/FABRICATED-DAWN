# Hợp nhất Unity project

## Điểm xuất phát

Worktree FULL_DEMO_1-8 trên nhánh fullgame/integration-review. Repo HEAD là 50128aa và chứa các thay đổi tích hợp, art, tour Unity chưa commit từ các lượt trước. Mốc so sánh là Reports/Campaign/final-full-campaign-play.json với 33 kiểm tra đạt. Sau mốc đó, sáu sprite vong đã được chuyển vào Art/Characters/Ghosts với GUID cũ.

## Cấu trúc sau khi dọn

Game/ là Unity project duy nhất trong repo có đủ Assets, Packages và ProjectSettings. Main Menu dùng Opening.unity. Build Settings chỉ có Opening và Chapter01–08. Game.asset vẫn là campaign chung, giữ content ID và codec checkpoint. Cấu hình M5, M6 và finale nằm trong Chapters/Shared, phần phòng, manh mối và hội thoại chỉ nằm trong asset chapter. Tất cả scene chapter dùng chung runtime và giao diện.

Mở riêng một chapter trong Editor lấy trạng thái đầu màn trong asset chapter. Mỗi chapter ghi vào ChapterPreviews/ChapterXX. Full Game lấy trạng thái thật qua SceneManager, dùng thư mục save chính. Các tour tự động chuyển cả hai chế độ sang thư mục kiểm thử riêng.

## Danh mục

- consolidation-removed.txt liệt kê năm scene demo Chapter và các file .meta đã được loại bỏ. Bản sao nguồn nằm trong retired-chapter-scenes.zip.
- consolidation-moved.txt liệt kê các nguồn chuyển sang Chương/Shared, Data/Items, Development/Fixtures và các thư mục archive. Khi di chuyển asset đang dùng, .meta được chuyển cùng để giữ GUID.
- Art/ChapterOne được giữ vì PreSplitCampaign cần bát cơm legacy để đọc dữ liệu cũ. Bộ art đó không nằm trong đồ thị tham chiếu của campaign chính.
- Development/Fixtures/PreSplitCampaign.asset và Data/Sandbox là dữ liệu regression của campaign trước khi tách và toolkit. Không có scene nào khởi chạy các dữ liệu này.
- Prototype lịch sử giữ nguyên package, asset và cấu hình trong HistoricalSettings. tests/plugin-checks.mjs vẫn lấy package chuẩn ở archive/toolkit-prototype/Packages. Các worktree nguồn bên ngoài repo tích hợp vẫn nguyên vị trí.
- Giữ nguyên tài liệu, GDD, cache Library và các báo cáo cũ. Còn giữ một số công cụ scaffold cấp package và nguồn lịch sử ngoài phạm vi chạy game.

## Kết quả Unity sau khi dọn

| Kiểm tra | Kết quả |
| --- | --- |
| Opening đến Good Ending | 33/33 |
| Main Menu, Continue, backup và mở riêng Chapter01–08 | 19/19 |
| Scene, manifest và build order | 7/7 |
| Bộ regression gameplay | 42/42 |
| Ba lựa chọn M5 qua lưu và tải lại | 3/3 |
| Quy tắc kinh dị | 31/31 |
| Art direction | 4/4 |
| Đối chiếu GUID hình nền và asset chapter | 24 cặp ART_LOCK, 255 tham chiếu |

Năm tiến trình Unity cuối đều có UNITY_EXIT=0. Bản build độc lập, FPS và trải nghiệm chơi tay chưa được kiểm trong lượt này. Không push hoặc merge.
