# Asset âm thanh FABRICATED DAWN

Nhập ngày 10/12/2026 theo yêu cầu thêm sound từ [Drive nguồn](https://drive.google.com/drive/folders/1R4toCNneV9AUsYq43j072p5JdY1W3yGr).

- 218 file âm thanh rời và 110 file trong ZIP nguồn; 240 clip riêng biệt trong Unity. 88 file trong ZIP trùng chính xác SHA-256 với file rời nên dùng chung asset; 22 âm thanh vong hồn khác được giữ ở `Spirits/Bundle`. Mọi tên/đường dẫn gốc vẫn tra được trong `sound-manifest.json` và `sound-catalog.csv`.
- `Ambience`: môi trường; `Spirits`: ba vong hồn; `UI`: giao diện; `Items`: tương tác vật phẩm; `Story`: sự kiện cốt truyện. Các nhóm có `Original` và `New` để giữ riêng hai phiên bản từ Drive, chưa tự chọn bản phát trong game.
- `Unassigned/bg2.mp3`: tên nguồn chưa mô tả rõ ngữ cảnh, chờ gán. `Busy Street [Sound Effect].mp3` nằm trong `Ambience`.
- Giữ nguyên bytes, tên file, định dạng, sample rate và số kênh của bản nguồn. Không cắt, chuẩn hóa âm lượng hay tạo âm mới. ZIP được kiểm CRC và giải nén có kiểm tra đường dẫn; file ZIP nguồn giữ tại worklog tải về, không nhập ZIP thành asset Unity. Manifest ghi hash và quan hệ giữa từng file ZIP với asset tương ứng.
- Kiểm tra Unity: đủ 240 AudioClip. 238 WAV giữ chính xác số mẫu; 2 MP3 có khoảng 64–76 ms phần đệm giải mã trong Unity. Không sửa file để bù đệm, chưa bật loop tự động.
- Ngày 13/12 đã ghép cue/loop vào Mở đầu và Màn 1–4 qua `Settings/CaseFileSounds.asset`. Xem `docs/SOUND.md` ở root repo để tra điểm phát. Ngày đầu chỉ sinh hoạt bình thường; không thêm sự kiện dọa hoặc thay đổi câu chuyện.
- Bộ ảnh biểu cảm tại `references/characters/2026-12-06` vẫn là bản xem trước; việc thêm sound không nhập hoặc thay nhân vật.

Trong Unity: mở `Assets/FabricatedDawn/Audio`, chọn clip rồi nghe thử bằng nút Play ở phần Preview của Inspector. Trong game có Tạm dừng → Âm thanh để chỉnh mức phát. Các clip chưa có ngữ cảnh vẫn giữ trong kho.
