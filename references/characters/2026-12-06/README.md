# Bộ nhân vật FABRICATED DAWN — bản chuẩn bị

Cập nhật 13/12/2026: đã nhập 21 PNG Bia/Băng/Bảo vào Unity theo yêu cầu người dùng; Nam vẫn là nguồn xem trước cho POV/cutscene. Mẫu người dùng xác nhận: NV02=Bia, NV03=Băng, NV04=Bảo; Nhân vật chính=Nam. Giữ nguyên bản gốc ở originals/; PNG tạo thêm ở thư mục từng nhân vật. Bia/Băng/Bảo đã thay người que ở các hotspot của ba nhân vật và POV Vỗ Vai Ma.

Mỗi người có 7 trạng thái: đứng bình thường, nói chuyện, lo lắng/nghi ngờ, giật mình, quay lưng trong Vỗ Vai Ma, chạy thoát và ngồi ăn/trò chuyện. Mỗi PNG chỉ có một nhân vật, alpha thật, 1024×1536. Ánh sáng trung tính để nhận cùng bảng ngày/đêm/không gian ma trong game; không tạo riêng bản sáng/tối.

## Ngữ cảnh và giới hạn

- GDD mục 4.5: Nam tò mò/thông minh; Bia thông minh và tưng tửng; Băng nghiêm túc; Bảo nhẹ dạ, hay theo ý bạn. Biểu cảm được triển khai tiết chế, không thêm thoại hoặc sự kiện.
- M1: sinh hoạt, bữa cơm và trò chuyện. Sau vài ngày mới dùng nét nghi ngờ/lo lắng ở các dấu hiệu lạ; không ghép mặt hoảng sợ vào ngày đầu.
- M2: quay lưng đứng ở góc trong Vỗ Vai Ma; giật mình khi phát hiện người thứ năm; tư thế chạy thoát đến phòng thờ. Ảnh chạy chỉ là key pose tĩnh, chưa phải clip animation.
- M3: nói chuyện/lo lắng khi điều tra và bàn chuyển đi. M4: lo lắng/giật mình theo hiện tượng mắc kẹt, không tự thêm jumpscare.
- Nam là nhân vật người chơi ở góc nhìn thứ nhất. Bộ toàn thân Nam là nguồn cho chân dung/cutscene hoặc chuẩn bị về sau; không tự chèn một Nam toàn thân trước camera trong gameplay.
- Tư thế ngồi không chứa ghế/bát/chopsticks. Khi tích hợp phải khớp điểm đặt hông, chiều cao ghế và chân với cảnh. Bảo bỏ túi đeo ở tư thế ngồi và quay lưng làm nghi thức; giữ trang phục, kính, tóc. Những tư thế khác giữ túi theo ảnh gốc.
- Ảnh nguồn chỉ có chân dung/nửa người. Phần quần, giày được bổ sung tối giản, cùng mẫu cho các biến thể, phù hợp thời kỳ; đây là phần triển khai cần duyệt. Không tự sửa ngoại hình theo mô tả cũ nếu khác ảnh mới và cách gán người dùng vừa xác nhận.
- Năm ảnh ma gốc giữ nguyên ở originals/. Người dùng chọn Ma cười 1.jpg cho M2; bản tách nền ở Art/Characters/Spirits. Bốn mẫu còn lại chưa gán vai.

[Mở gallery](index.html). manifest.json ghi đường dẫn, kích thước, hash và ngữ cảnh. prompts.json ghi toàn bộ prompt và nguồn tạo bằng built-in image_gen. Nguồn thiết kế đọc lại: https://docs.google.com/document/d/1AlE5j8_13of6geX94sKJDvszqVpkJn0DIIvbFeWY168/edit?tab=t.0 (mục 4.5, 5.2–5.5); nguồn ảnh là Drive được ghi trong sources.json. Không sửa GDD hay Drive.
