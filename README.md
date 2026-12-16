# Fabricated Dawn

Game kinh dị giải đố point-and-click, bối cảnh Hà Nội năm 2004. Mở duy nhất project **Game/** bằng Unity **6000.6.6f1**.

## Full Game Integration

Nhánh `fullgame/integration-review` tập hợp code và bộ art unified của Màn 1–8 trong một project Unity. Luồng chính đi từ **Main Menu → Opening → Màn 1–8 → Good Ending** và giữ inventory, manh mối, lựa chọn cùng checkpoint khi chuyển màn.

- **Chơi toàn tuyến.** Mở `Game/` bằng Unity **6000.6.6f1**, rồi mở `Assets/FabricatedDawn/Chapters/Opening/Opening.unity` và chọn **Play → Bắt đầu**.
- **Test riêng từng màn.** Chọn **Tools → Fabricated Dawn → Game → Mở Chapter 1–8**. Mỗi màn dùng checkpoint Editor riêng.
- **Kết quả kiểm thử tích hợp.** Tour toàn tuyến đạt **33/33** đến Good Ending. Kiểm tra mở riêng từng chapter và chuyển scene đạt **19/19**. Kiểm tra art đạt **4/4**. Quầng sáng mới của ba vong chưa được kiểm lại trong Play Mode.
- **Ưu tiên tiếp theo.** Tái hiện điểm kẹt M1–4 và lỗi lặp phòng thờ M6, chuẩn hóa đường đi giữa các tầng, rà công dụng vật phẩm, và tách chứng cứ M5 khỏi chuỗi điều tra M7. Xem [feedback QA chi tiết Màn 1–6](docs/FEEDBACK_CHAPTER01_06.md).

Dùng nhánh này làm mốc chung để team tiếp tục chỉnh và kiểm thử. Nhánh chưa merge vào `main`.

## Chơi và mở từng chapter

- Chơi nối tiếp từ **Assets/FabricatedDawn/Chapters/Opening/Opening.unity**. Bấm **Play → Bắt đầu**. Main Menu nằm trong scene Opening. **Tiếp tục** nạp checkpoint campaign và đưa người chơi về đúng chapter.
- Để thử riêng, chọn **Tools → Fabricated Dawn → Game → Mở Chapter 1–8** hoặc mở scene tương ứng trong Chapters, rồi bấm **Play → Bắt đầu**. Mỗi chapter dùng trạng thái đầu màn và thư mục checkpoint riêng trong Editor.
- Sau khi sửa, chạy **Kiểm tra các chapter** và **Kiểm tra chuyển chapter trong Play** trong menu Game. Tour toàn tuyến trong batchmode dùng `FabricatedDawn.CaseFile.Editor.FullGamePlayTour.Run`. Xem [hướng dẫn kiểm thử](docs/CHAPTERS.md).

## Vị trí trong project

| Đường dẫn | Nội dung |
| --- | --- |
| `Game/Assets/FabricatedDawn/Chapters/` | Game.asset, Opening, Chapter01–08 và cấu hình trong Shared |
| `Game/Assets/FabricatedDawn/Integrations/HorrorCaseFile/` | UI, chuyển scene, và công cụ kiểm thử Unity trong Editor |
| `Game/Packages/com.4koq.fabricated-dawn/Runtime/` | Gameplay, inventory, dialogue, puzzle, trạng thái và checkpoint |
| `Game/Assets/FabricatedDawn/Art/` | Nền, nhân vật, sprite và hình puzzle |
| `Game/Assets/FabricatedDawn/Audio/` | Âm thanh dùng chung và cue riêng |
| `Game/Assets/FabricatedDawn/Data/` và `Dialogue/` | Vật phẩm, puzzle, hồ sơ kinh dị và tài liệu điều tra |
| `Game/Assets/HorrorCaseFile/` | Thành phần UI và tài nguyên của gói phụ thuộc |
| `Game/Assets/FabricatedDawn/Development/Fixtures/` | Dữ liệu thử tương thích checkpoint trước khi tách chương |
| `Reports/Campaign/` và `Game/Assets/FabricatedDawn/Reports/` | Kết quả Unity, kiểm kê art và nhật ký dọn project |
| `archive/`, `references/`, `tests/` | Nguồn lịch sử, tài nguyên tham khảo và kiểm thử công cụ |

Các scene tham chiếu chung UI Toolkit (UXML/USS) trong Game/Assets/FabricatedDawn/UI và Game/Assets/HorrorCaseFile/UI. Đối tượng trong scene được nối qua component và asset. Repo hiện không có file .prefab riêng. Main Menu, Opening và tám chapter đều nằm trong cùng project và campaign. ID checkpoint hiện hành là `fabricated-dawn-rush-four-v1`.

[Hướng dẫn chapter](docs/CHAPTERS.md) · [Bản đồ thư mục](docs/STRUCTURE.md) · [Bàn giao](docs/HANDOFF.md)
