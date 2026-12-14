# Chuẩn art Fabricated Dawn

Chốt ngày 06/12/2026 theo yêu cầu thống nhất hình và ánh sáng. Bộ nền hiện tại được giữ nguyên PNG; `ART_LOCK.json` ghi SHA-256 của từng ảnh và meta để phát hiện việc vẽ lại ngoài phạm vi.

## Hình và bố cục

- Minh họa 2D vẽ tay, nét mảnh, bề mặt giấy và nét cọ nhẹ. Màu tự nhiên, dịu; tường vàng ngà, gỗ nâu, cửa xanh rêu, gạch bông. Không chuyển sang ảnh thật, 3D, icon bóng hoặc tăng vàng/cam qua từng lần sửa.
- Mẫu chính: `Game/Assets/FabricatedDawn/Art/RushFour/living.png`. Đối chiếu kiến trúc tầng 2 với `hall.png` và `hall-reverse.png`. Mẫu không gian ma: `living-past.png`, `hall-past.png`, `hall-reverse-past.png`.
- Giữ nguyên mặt bằng nhà đã duyệt trong HANDOFF. Đồ nhìn xuyên cửa là cùng một đồ vật ở phòng kế bên: hình dáng, kích thước, vị trí và hướng nhìn phải khớp. Khuôn cửa che phần khuất; không thu ngắn ghế dài để nhét vừa ô cửa.
- Các trạng thái mở/đóng tủ, cất quần áo/sách, khóa/rút chốt phải dùng cùng góc máy và cùng cách tô; giữ đúng số lượng đồ đã chốt.
- Khi sửa chi tiết, chỉ sửa phạm vi được giao. Không tự sinh lại cả nền hay dùng ảnh sinh mới làm mẫu tiếp theo mà bỏ qua mẫu gốc. Nếu công cụ làm lệch phần ngoài phạm vi, phải đối chiếu và xử lý trước khi thay vào Game.
- Cập nhật 13/12/2026 theo yêu cầu mới: Bia/Băng/Bảo dùng bộ PNG đã chuẩn bị trong `Art/Characters`, nối qua `CaseFileCharacterLibrary`; Nam giữ POV thứ nhất. Nhân vật phụ chưa có mẫu vẫn tạm. Ma cười được người dùng chọn cho Màn 2, không suy ra vai của bốn mẫu ma còn lại. Âm thanh đã ghép theo SOUND.md.

## Hiệu chỉnh màu nguồn phòng ngủ — 06/12/2026

Bốn nền `bedroom.png`, `bedroom-open.png`, `bedroom-clothes-stored.png`, `bedroom-tidy.png` có sắc vàng/cam và vùng sáng mạnh ngay trong ảnh nguồn. `ArtworkCorrectionFor` ở `CaseFileAdventureUI.Art.cs` hiệu chỉnh cùng một màu RGB 100/124/170, alpha 0.28 cho cả họ sprite bedroom. Màu được hiệu chỉnh trước props và trước lớp Day/Night/Past; không làm đổi PNG, nét, vị trí hay số lượng đồ. Lớp này không chặn hitbox, không phủ UI và không tô lại item sprite riêng. HUD và Pause dùng cùng hiệu chỉnh.

Các nền phòng khác không nhận hiệu chỉnh này. Đây là cân lại màu ảnh nguồn cho khớp mẫu phòng khách/hành lang, không phải đổi thời gian hay làm riêng một tầng sáng/tối. Giữ nguyên bảng ánh sáng chung bên dưới.

## Ánh sáng dùng chung

`CaseFileAdventureUI.Art.cs` là nơi duy nhất chọn bảng ánh sáng. Lớp này phủ cảnh và đồ vật sau khi dựng xong, nằm dưới lời dẫn và UI; không chặn bấm. Cùng trạng thái dùng cùng màu phủ ở tầng 1, tầng 2 và khi quay người.

| Trạng thái | Quy tắc |
| --- | --- |
| Ban ngày | Dùng nền đã cân màu nguồn nếu cần; không phủ tối theo thời gian hoặc tự làm cũ. |
| Ban đêm | Phủ xanh xám RGB 11/19/31, alpha 0.48 trên cả cảnh và đồ vật. |
| Không gian ma | Ưu tiên trạng thái thế giới `PastEnclosed` hơn cờ đêm của phòng; dùng nền ma đã có và phủ xanh xám RGB 16/26/22, alpha 0.28 ở toàn bộ nhà. Không để lên gác trở về bảng màu ban ngày. |

Nút tắt đèn phòng ngủ giữ lớp tối cục bộ riêng; không làm đổi trạng thái thời gian/thế giới. Pause dùng cùng bảng ánh sáng của phòng đang đứng. Không đổi độ sáng theo số tầng, hướng camera hoặc việc đang mở túi đồ.

PNG không được vẽ lại chỉ để đổi ngày/đêm. Chỉnh ánh sáng chung tại đúng bảng màu trên; không rải bộ lọc riêng vào từng phòng. Chênh lệch do chất liệu và nguồn sáng trong tranh vẫn được giữ, không ép mọi pixel có cùng độ sáng.

## Kiểm tra khi thay art

Menu `Tools → Fabricated Dawn → Game → Kiểm tra chuẩn art` đối chiếu ART_LOCK và các trạng thái ánh sáng. Nếu được giao sửa một PNG, cập nhật đúng dòng ảnh đó cùng nguồn/prompt; không cập nhật hàng loạt để bỏ qua thay đổi ngoài ý muốn. Giữ meta/GUID và save.

Rà phòng khách ↔ bếp, phòng ngủ ↔ hành lang, tầng 1 ↔ tầng 2; rà cả hai hướng camera ở ban ngày/đêm và không gian ma. Kiểm tra vật phẩm cũng nhận ánh sáng nhưng phụ đề vẫn rõ. Không coi kiểm tra hash là bằng chứng hai góc nhìn đã khớp: phải xem ảnh trong Play.
