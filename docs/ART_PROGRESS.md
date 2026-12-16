# FABRICATED DAWN · Tiến độ art

## Vòng sửa Uncanny (Mục 5 — Kiểm tra trước khi vẽ)

Rút lại hai quy tắc cũ ("bóng chạm sàn" và "đúng tỷ lệ người"). Toàn bộ vong phải dựng thành **lớp riêng trong suốt**, hậu kỳ bằng `tools/ghost_post.py` và chạy qua lớp hiệu ứng `GhostPresentation`.

### Kiểm kê mọi lần vong xuất hiện hiện có

1. **Vong mẹ** — `H7_RETURN_PHOTO` (`M7_LIVING`), `H7_WIFE_MEMORY` (`M7_BEDROOM_2_MEMORY_PAST`), `H7_THRESHOLD` (`M7_CHASE`), `H8_CALL_AT_FOYER` (`M8_FOYER`), `H8_PHOTO_PURSUIT` (`M8_BEDROOM_2_PHOTO_PAST`), `Chapter08.encounter.artwork`, và `M1_MIRROR` (`M1_WC2`, hiện dùng `ShadowFigureElement`, 0.28s): sprite rời `mother-past.png` kiểu Sadako rõ nét/sáng hơn nền (hoặc WIP nhúng nền `mother-distance-far/near.png`), chỉ có fade opacity/scale `.fd-horror-figure`. → **Đổi:** lớp riêng cao +20%, cổ dài, đầu ngả 60–90°, tóc đen che toàn mặt, tay dài kẹp áo hoa nhí của bé, thân khối xám nhòe, từ gối tan vào sương, chỉ bàn tay trắng ngón dài rõ nét đặt mép cửa/khung + `GhostPresentation`.
2. **Vong nam** — `H7_LETTER_WARP` (`M7_BEDROOM_2_PAST`), `H7_KNIFE_RECOIL` (`M7_BEDROOM_2_MEMORY_PAST`), `H8_LOOP_HUSBAND` (`M8_LOOP_B`), và `M4_FATHER_GLIMPSE` (`M4_LOOP_A`, `ShadowFigureElement`, 0.32s): sprite rời `father-vest.png` mặc vest rõ nét chạm sàn (hoặc WIP nhúng nền `ghost-father-vietnam.png` tựa cửa), chưa có animation. → **Đổi:** sơ mi dài tay + quần âu + thắt lưng (bỏ vest/dáng tựa), PA-A (ưu tiên): quay mặt góc tường, vai run, đầu xoay 3 khung quá góc khi dừng/rê chuột ≥3s, mặt nhòe bị xóa; PA-B: hé qua khe cửa một vai + tay dài buông thõng, vệt sẫm hông áo, chân tan bóng + `GhostPresentation`.
3. **Vong nhi** — `H7_FEVER_CHILD` (`M7_BEDROOM_1_PAST`), và dấu chân `H8_CHILD_DECOY` (`M8_BEDROOM_1_PAST` dùng `fd-069`): sprite rời `child-apparition.png` đứng thẳng rõ nét mang giày (hoặc WIP nhúng nền `ghost-child-vietnam.png`), chỉ có `.fd-horror-withdraw`. → **Đổi:** lớp riêng nép sau mép cửa, gầy, tay hơi dài, chỉ một mắt trũng và một bàn tay bám mép cửa rõ hơn, áo cộc hoa nhí, tóc hai chỏm lệch ướt dính trán, chân trần tan vào bóng + `GhostPresentation`.
4. **Người thứ năm (M2)** — `RUSH_STRANGER` (`DEMO_LIVING`, 0.85s): `ShadowFigureElement` tách lớp riêng, tiến tới. → **Giữ nguyên** trong lượt M7–8 này.
5. **Ảnh gia đình (H3)** — `family-photo-obscured.png` / WIP `family-photo-erased.png` (`M4_BEDROOM_2_PAST`, `M7_LIVING`, `M8_BEDROOM_2_PHOTO_PAST`): đang có `family-photo-erased.png` (mặt cha xóa, khung giữ nguyên). → **Đổi (sau đợt duyệt 3 vong):** giữ khung/chất liệu `family-photo-erased.png`, thêm vết xước/ố nặng lên mặt mẹ HOẶC bé. Giữ nguyên ba người.

## Bản duyệt uncanny

Công cụ ImageGen đã hoạt động trở lại. Có hai bản gốc, hai bản hậu kỳ, ảnh kiểm tra nền đen/sáng và GIF mô phỏng cho từng vong. Mỗi mẫu dùng cùng vị trí kiểm tra trong phòng của nó.

| Vong | Chọn | Lý do |
| --- | --- | --- |
| Mẹ, H7_WIFE_MEMORY | A | Cổ gần ngang, đầu sụp sang một bên và bàn tay bám mép vùng cửa. Đọc bằng dáng và độ lệch, phần dưới tan. |
| Nam, H8_LOOP_HUSBAND | B | Chỉ lộ vai và cánh tay kéo dài trong khe. Tách pose khỏi bóng tựa cửa và đủ đọc trong thời lượng cue hiện có. Phương án A quay mặt vào tường có trong bộ art; tuyến ba khung chưa gắn vào cue ngắn này. |
| Nhi, H7_FEVER_CHILD | B | Khe cửa che cằm và thân; mắt khuất hơn, bàn tay giữ mép là phần nhận biết chính. |

Ảnh H3 giữ đúng ba người cũ. Vết xước và ố phủ thêm mặt người mẹ, đồng thời giữ phần mặt cha đã bị mòn. Bản này xuất hiện sau cờ H7_RETURN_PHOTO, tại đúng vị trí ảnh đã đổi trước đó. Không thay các cue người thứ năm và không sửa ending.

Độ sáng trung bình của lớp đã hậu kỳ so với vùng phòng đối chiếu, thang 0–255, lần lượt là mẹ A 20,80 / 23,39, nam B 18,35 / 19,44 và nhi B 17,32 / 19,85. Số đo là theo vùng đặt thử trong công cụ hậu kỳ, không đại diện cho từng điểm sáng của ảnh trong Unity. Xem bộ ảnh xám, nền sáng/tối riêng ở hồ sơ duyệt. Không dùng bóng chạm sàn trong ba mẫu.

GhostPresentation chỉ chạy trên ba lớp alpha có tên uncanny trong các cue đang sửa và lớp encounter M8 đã có hook chờ duyệt. M1–4 không dùng hook mới. Nếu một nút tương tác nằm dưới vùng ảnh thì nút vẫn nhận input; click vùng vong trống chỉ dọn hình và không đặt cờ truyện.

### Unity verification

- Art lock 4/4; Horror Rules 31/31; tour M7–M8 đến Good Ending 29/29; kiểm lớp và giảm hiệu ứng trong Play Mode 6/6. Các lượt cuối đều UNITY_EXIT=0.
- Tour bắt được lỗi Unity bỏ phần dữ liệu YAML sau chú thích giữa danh sách cue. Bỏ chú thích trong YAML sửa lỗi nạp sổ và phục hồi đủ 31 nhóm kiểm cue.
- GIF Unity là các khung chụp từ ba cue thật, kích hoạt trong fixture Play Mode. GIF của hai phương án mỗi vai là mô phỏng hậu kỳ. Chưa kiểm cảm nhận bằng người chơi độc lập.
- Hai khung cú hù xa/gần của vòng trước vẫn là art nháp chưa có minigame M8 nối vào. Các file nháp này để nguyên trong worktree, ngoài commit uncanny.

## Đồng bộ ba vong và cửa bếp PAST trong bản tích hợp

- M7–8 dùng ba sprite Uncanny đã duyệt cho tám cue có hình vong. Phần truy đuổi M8 dùng cùng sprite vong mẹ qua cấu hình finale. Giữ vị trí, thời lượng, trigger và cơ chế của từng cue.
- Bếp PAST dùng chung cho M5 và M7. Cửa giữa đóng kín, ánh sáng ở ngưỡng cửa đã bỏ. Kiểm tra dữ liệu xác nhận chỉ có đường đi giữa các phòng trong nhà. Nền PRESENT và GUID PAST giữ nguyên.
- Đối chiếu GUID và ART_LOCK đạt 24/24. Báo cáo ở Reports/Campaign/ghosts-kitchen-art.txt. Chưa chạy Play Mode sau lượt sửa này.

- Quản lý sprite ba vong tại Game/Assets/FabricatedDawn/Art/Characters/Ghosts. Sprite hiện dùng nằm ở thư mục chính. Ba ảnh đời trước nằm trong Legacy. Cả sáu sprite giữ nguyên GUID.
