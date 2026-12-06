# Project Unity chính

Unity **6000.6.6f1**, tên sản phẩm Fabricated Dawn.

- Scene khởi đầu: `Assets/FabricatedDawn/Chapters/Opening/Opening.unity`.
- Scene từng màn: `Assets/FabricatedDawn/Chapters/Chapter01/Chapter01.unity` đến `Chapter04/Chapter04.unity`.
- Data từng màn: file `.asset` cùng thư mục với scene; đây là nội dung đang phát triển.
- Game campaign: `Assets/FabricatedDawn/Chapters/Game.asset`.
- Dùng chung: `Chapters/Shared/GameSettings.asset` giữ inventory definitions, thứ tự objective và ID save cũ.
- Editor: Tools → Fabricated Dawn → Game để mở game/từng chapter và chạy kiểm tra.

Mở scene riêng và bấm Bắt đầu trong Editor để preview đầu màn. Build chơi từ Opening và tự nối các chapter. Trạng thái thật đi theo người chơi khi chuyển scene; preview không được dùng để reset tiến độ trong lúc chơi nối tiếp.

Các scene cũ nằm trong `Assets/FabricatedDawn/Development/LegacyScenes` để đối chiếu/regression. `RushFourSetup` chỉ còn là generator của bản thử cũ; không chạy nó để sửa nội dung hiện tại. `CampaignSetup.Migrate` là chuyển đổi một lần, từ chối ghi đè chapter đã có. Sửa các chapter `.asset` hiện tại hoặc runtime dùng chung.

[Hướng dẫn chapter](../docs/CHAPTERS.md) · [Bàn giao](../docs/HANDOFF.md)
