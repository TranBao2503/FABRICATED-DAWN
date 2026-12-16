# Cấu trúc dự án

Chỉ mở **Game/** trong Unity 6000.6.6f1. Thư mục Opening chứa Main Menu và phần mở đầu. Chapters chứa 8 scene chính thức và Game.asset. Các scene giữ nguyên đường dẫn và GUID để checkpoint, Build Settings và tham chiếu asset tiếp tục dùng được.

| Thư mục | Nội dung |
| --- | --- |
| Game/Assets/FabricatedDawn/Chapters | Opening, Chapter01–08 và manifest Game.asset |
| Game/Assets/FabricatedDawn/Chapters/Shared | GameSettings, cấu hình Chapter05, Chapter06 và Finale |
| Game/Assets/FabricatedDawn/Data/Items | Asset vật phẩm dùng chung, giữ nguyên GUID khi gom vào đây |
| Game/Assets/FabricatedDawn/Development/Fixtures | PreSplitCampaign dùng để kiểm tra tương thích save cũ |
| Game/Assets/FabricatedDawn/Integrations/HorrorCaseFile | UI, chuyển chapter, editor và kiểm thử |
| Game/Assets/FabricatedDawn/Art và Audio | Hình ảnh và âm thanh dùng chung |
| Game/Assets/HorrorCaseFile | Gói giao diện và asset phụ thuộc |
| Game/Packages | Runtime và dependencies |
| docs, references, tests, tools | Bàn giao, tài liệu, tham khảo và kiểm thử công cụ |
| Reports/Campaign | Kết quả Play Mode, bảng art, danh sách di chuyển và loại bỏ |
| archive | Nguồn lịch sử ngoài Unity. Prototype giữ package để kiểm tra tương thích plugin, ProjectSettings cũ được lưu dưới HistoricalSettings |

Mỗi chapter sở hữu phòng, manh mối và thoại. Game.asset ghép dữ liệu vào bộ nhớ khi chạy. Cách mở từng chapter và các tour kiểm thử nằm trong [CHAPTERS.md](CHAPTERS.md).

Chapter07 và Chapter08 chỉ giữ scene và asset chapter như Chapter01–06. Asset hỗ trợ ở Art/Chapter07–08, Audio/Chapter07, Data/Items, Data/Puzzles/Chapter07, Data/Horror/Chapter07-08 và Dialogue/Investigation/Chapter07, tính từ Assets/FabricatedDawn.
