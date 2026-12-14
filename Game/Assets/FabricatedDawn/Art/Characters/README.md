# Nhân vật dùng trong game

Bia/Bang/Bao: 7 PNG/người chép nguyên byte từ references/characters/2026-12-06 theo yêu cầu 13/12. Neutral/talk/uneasy cho cảnh thường; ritual-back cho Vỗ Vai Ma. Nam là góc nhìn người chơi. Không gán các ảnh này cho bác quản lý hay hàng xóm.

Spirits/smiling-ghost.png: Ma cười 1.jpg do người dùng chọn cho M2. Dùng built-in imagegen để tách nền alpha, giữ mặt, tóc, nụ cười và chân dung vai; không tạo thiết kế vong mới hay thân người ngoài ảnh gốc. Prompt: Remove only the gray backdrop; preserve exact approved grayscale face, wide smile, eyes, black bob, original texture/clothing/pose; one transparent PNG, clean alpha silhouette, no scenery/text/redesign/additional limbs; shoulders softly end at bottom edge. File gốc không sửa. Hash và nguồn ở import-manifest.json.

Library được gắn qua CharacterSetup vào Opening + Màn 1–4. Sprite dùng chung bảng Day/Night/Past. Không chỉnh nền phòng hay ART_LOCK khi sửa nhân vật.


Theo phản hồi tiếp theo ngày 13/12, tất cả người đứng trước Nam phải quay lưng trước khi vỗ. smiling-ghost-back.png là biến thể pose bằng built-in imagegen từ Ma cười 1.jpg: trực diện từ sau, cùng tóc bob đen dài ngang cằm, cổ/vai áo đen, cùng nét than chì thang xám, alpha thật; không mặt/mắt/miệng, không thêm thân dưới/cảnh nền. Ở lượt 4, vỗ thì đổi sang mặt cười sau chạm; Không vỗ giữ lưng 3 giây rồi tự quay/tan đi. Đã bỏ lần hiện mặt cười bên trái sau đó. Runtime thêm thở nhẹ, phản ứng vai và chuyển pose 2D; đây chưa phải animation khung xương.
