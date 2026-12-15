# Art bible · FABRICATED DAWN

Hà Nội năm 2004. Tranh gouache hoặc sơn dầu bán 2D với camera tĩnh ngang tầm mắt. Phối cảnh, chất liệu và ánh sáng nhất quán giữa các góc nhìn của căn nhà. Nguồn chính là [ảnh phòng ngủ](art-reference/style-reference.png). Hai góc hành lang, bếp và phòng khách trong bộ tham chiếu bổ sung giúp đối chiếu gạch, gỗ và ánh sáng giữa phòng.

## Màu và nguồn sáng

Các mã là mẫu điểm từ ảnh phòng ngủ PRESENT và ảnh tham chiếu chiếu nghỉ PAST. Chúng định hướng từng chất liệu và vùng sáng. Màu đỏ của quả bóng trong phòng bé lấy từ mẫu vật phẩm của dự án khi đối chiếu cặp ảnh.

| Chất liệu hoặc vùng sáng | PRESENT | PAST |
| --- | --- | --- |
| Tường rêu ở vùng trung gian | `#606443` | `#384236` |
| Ánh sáng trên tường hoặc sàn | `#B58638` | `#524A2F` |
| Gỗ nâu ở vùng giữa | `#65330E` | `#362B19` |
| Lối đi và bóng sâu | `#303F42` | `#202B23` |
| Gạch và nền chuyển tiếp | `#4B5147` | `#484935` |
| Viền tối | `#5E300F` ở gỗ | `#1F251C` ở sàn |

- PRESENT phòng MC. Đèn bàn phía phải tạo quầng vàng trên mặt bàn và tường. Hành lang qua cửa xanh nhận ánh lạnh. Bóng các vật trên bàn hướng ra xa chân đèn.
- PAST phòng bé. Giữ ánh lạnh ở ngưỡng cửa. Ánh vàng yếu trong phòng lướt qua mặt tủ và vùng tranh để người chơi nhận ra điểm cần quan sát. Giữ bóng xanh rêu ở chân tường và gầm giường. So ảnh nguồn với ảnh render thực tế vì runtime đã có lớp phủ PAST.
- Vùng sáng và bóng có nét cọ ở biên. Tránh tô một lớp màu đồng đều lên cả khung. Hạt vải mịn và kích cỡ tương đương ảnh tham chiếu khi xem 100%. Nét sơn to hơn ở tường và nền, nhỏ hơn ở vân gỗ, giấy, hoa vải và mép đồ vật. Vân gạch thu nhỏ theo độ sâu.

## Kết cấu và tỷ lệ

| Không gian tầng 2 | PRESENT | PAST |
| --- | --- | --- |
| Cửa xanh, góc đối diện phòng thờ | Phòng ngủ 1 của MC, giường tầng | Phòng ngủ 1 của bé, giường gỗ thấp có thành chắn |
| Cửa gỗ cạnh WC | Phòng ngủ 2 của nhóm sinh viên | Phòng ngủ 2 kiêm nơi làm việc của vợ chồng, gồm hiện trường và góc ký ức |
| WC | Cùng một phòng vệ sinh | Giữ kết cấu và công năng, đổi nội thất |
| Phòng thờ | Cùng một phòng thờ | Giữ kết cấu và công năng, đổi nội thất |

Hành lang giữ hai điểm nhìn đã có. Một mặt có cửa gỗ phòng 2 bên trái WC và đầu cầu thang. Mặt ngược có cửa phòng thờ bên trái cửa xanh phòng 1. Giữ bản lề, hướng mở, ngưỡng, viền cửa, tay vịn, dây điện, công tắc, tường và đường ghép sàn khi chuyển thời kỳ. Tầng 1 giữ các lối hiện có nối phòng khách, bếp, cửa ra vào và cầu thang.

- Dùng cửa và mặt phẳng gạch của ảnh gốc để đo. Tỷ lệ tham khảo ở cùng độ sâu gồm bàn người lớn cao khoảng 35–38% chiều cao cửa, bàn bé 25–30%, nóc tủ khoảng 85–100%, giường tầng khoảng 75–90%. Căn lại theo điểm tụ và độ sâu thực tế trước khi xuất.
- Hộp sơn hoa chỉ chiếm khoảng một phần tư đến một phần ba chiều rộng nóc tủ khi nhìn từ camera. Chân hộp nằm trên mặt tủ, dùng bóng tiếp xúc ngắn và mép sáng theo hướng đèn. Tranh bút sáp nằm phẳng trên lớp tường bong. Đồ chơi dùng vân cọ và cạnh mềm như đồ gỗ, không dựng theo kích thước icon.
- Bản nền chính phòng MC và phòng bé dùng `1672 × 941`. Các trạng thái cũ có thể lệch một pixel về chiều rộng, cần đo từng file trước khi thay. Hotspot dùng phần trăm ngang/dọc. Kiểm tra vị trí sprite, bóng, che khuất và vùng bấm độc lập ở độ phân giải gốc và trong Unity. Giữ tỷ lệ vật thể theo nội thất, không phóng vật chỉ để làm hotspot dễ bấm.
- Khóa khung bằng vùng bảo vệ lấy từ ảnh PRESENT đã duyệt khi chỉnh sang PAST. Chồng hai ảnh để kiểm mép ngưỡng, viền cửa, công tắc, đường sàn và vị trí tủ trước khi vào Unity. Chừa vùng sạch cho vật phẩm tương tác và sprite sự kiện. Các lớp nền và sprite cần tiếp tục dùng đúng GUID hoặc ghi lại tham chiếu đã đổi.

## Mẫu chỉ dẫn vẽ

**PRESENT phòng ngủ 1.** Dùng ảnh nguồn làm khung chính diện, giữ cửa xanh mở và phần hành lang qua cửa, tủ, công tắc, dây và đường chân tường. Thay giường cũ bằng giường tầng hai chỗ ngủ trong cùng vùng bên trái, không che tủ. Mảng tường nhạt dán băng keo vẫn ở bên phải cửa. Cho hai chỗ ngủ có đồ dùng phân biệt. Giữ ánh đèn bàn hơi hổ phách, gỗ nâu đỏ, tường rêu và gạch hành lang xanh lạnh. Thể hiện trạng thái đồ trên giường, đồ trong tủ và sách trên bàn theo từng nền của puzzle M1.

**PAST phòng ngủ 1.** Chỉnh ảnh PRESENT đã duyệt với vùng kiến trúc được khóa. Trong vùng được chỉnh, đổi giường tầng thành giường trẻ em có thanh chắn, chăn hoa nhỏ bạc, thỏ bông và khung màn cũ. Dùng bàn nhỏ, bút sáp, giấy vẽ và truyện tranh. Trên sàn có đồ chơi vải, khối gỗ và vùng sàn rõ để đặt bóng đỏ cùng bát nhỏ theo đúng dữ liệu gameplay. Chừa nóc tủ cho sprite hộp có bóng tiếp xúc. Giữ tủ cùng vị trí và chỉnh cánh hé đủ thấy vạt váy nhỏ. Dùng mảng tường nhạt làm chỗ tranh bút sáp liền tường lộ ra dưới sơn bong, khớp lớp sự kiện của game. Ưu tiên bụi trên bề mặt ngang, ố ẩm lan từ góc trần, sơn bong, mốc chân tường và bóng góc phòng.

## Giới hạn hình ảnh

- Không vector phẳng, viền đen cứng, 3D render, ảnh chụp, đổi góc máy, giãn ảnh để ép khớp hotspot hoặc mất điểm tựa của vật thể.
- Không để lại đồ sinh viên trong PAST. Không vẽ sẵn vong, bóng người, đồ sự kiện một lần hoặc dấu hiệu gợi đáp án twist vào nền.
- Chỉ phòng ngủ 2 PAST là hiện trường có dấu máu khô gợi tả. Để cặp ảnh của phòng này qua cổng duyệt riêng. Các phòng còn lại giữ dấu cũ theo công năng của chúng.

## Quy ước ID phòng

Dùng `BEDROOM_1` cho cửa xanh, `BEDROOM_2` cho cửa gỗ cạnh WC. Tiền tố chương và tên biến thể dùng để phân biệt các phiên bản dữ liệu cùng phòng. Chỉ thêm `_PAST` ở cảnh quá khứ. Checkpoint trên đĩa tiếp tục ghi ID cũ.

| Chương | ID dữ liệu sau đổi tên | Vị trí |
| --- | --- | --- |
| M1 | `M1_DAY_BEDROOM_1`, `M1_BEDROOM_1`, `M1_BEDROOM_1_NIGHT` | Phòng 1 hiện tại, cùng cửa xanh |
| M3 | `M3_BEDROOM_1` | Phòng 1 hiện tại, góc thu xếp hành lý |
| M4 | `M4_BEDROOM_2_PAST` | Phòng 2 quá khứ, cửa gỗ |
| M5 | `M5_BEDROOM_1_PAST`, `M5_BEDROOM_2_PAST` | Phòng bé và phòng vợ chồng trong generator ở ngoài project Unity |
| M7 | `M7_BEDROOM_1_PAST` | Phòng bé, cửa xanh |
| M7 | `M7_BEDROOM_2_PAST`, `M7_BEDROOM_2_MEMORY_PAST` | Cùng cửa gỗ. Hành lang dùng chung ô tương tác và đổi đích sau đối chiếu |
| M8 | `M8_BEDROOM_1_PAST`, `M8_BEDROOM_2_PHOTO_PAST` | Phòng bé và góc ảnh dùng nền phòng 2. Nền phòng bé M8 hiện vẫn mượn ảnh hành lang, cần sửa ở nhóm art M8 |

Dữ liệu M2 và generator M6 không có scene phòng ngủ để đổi. Phòng 2 PRESENT hiện chưa có scene riêng. `M8_STUDY` dùng nền phòng khách PAST và có điểm neo riêng. Giữ ID đó đến khi xác định lớp không gian M8 của điểm neo.
