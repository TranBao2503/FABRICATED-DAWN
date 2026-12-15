# Báo cáo kiểm thử Màn 7

Nhánh `man7-8`, Unity `6000.6.6f1`, 13/12/2026. Tour chơi từ đầu đến mốc dừng bằng các nút của HUD, kiểm điểm bấm bằng UI Toolkit và kết xuất khung cảnh bằng Direct3D 11 ở 1600×900. Kiểm thử chạy trên bản sao và thư mục checkpoint riêng. Hướng dẫn mở scene nằm ở [CHAPTER07.md](CHAPTER07.md).

## Ca kiểm thử

| Ca | Kết quả |
| --- | --- |
| Biên dịch và tham chiếu Unity | **Đạt.** Scene mở trong Play. Controller, UI Document, Panel Settings, các template, manifest preview, nền của sáu phòng và ba icon vật phẩm đều resolve. Không phát hiện script thiếu hoặc instance prefab mất asset. |
| Vào Chương 7 | **Đạt.** Bắt đầu ở góc chăm bé trong trạng thái quá khứ. Không có item, lựa chọn hoặc manh mối giả định từ Màn 5–6. Preview dùng đường dẫn save riêng và nằm ngoài Build Settings. |
| Hồ sơ sốt và lời kể đi viện | **Đạt với dữ liệu tạm.** Thử mở bảng khi chưa có vật chứng và khi thiếu riêng giấy lần khám. Cả hai đều bị chặn. Đáp án sai có phản hồi và không ghi dấu đã giải. Đáp án đúng ghi manh mối, lưu và mở đường tới bàn làm việc. |
| Nhặt và sửa cassette | **Đạt.** Băng và bút tách nhau trên mặt bàn, cả hai vùng bấm đều nhận input. Không chọn vật hoặc chọn băng thay bút không sửa được. Dùng bút đúng thì băng phát được, cả hai vật vẫn còn. Hướng dẫn đổi sau khi nhặt và sau khi sửa. |
| Bản chép, thư và ly hôn | **Đạt với dữ liệu tạm.** Dừng giữa các dòng chưa ghi manh mối và chưa mở bảng đối chiếu. Phải đọc hết bản chép và có thư, ghi chép ly hôn. Kết luận sai chưa mở phòng ký ức. |
| Trình tự ký ức và hốc | **Đạt với dữ liệu tạm.** Thứ tự sai bị từ chối. Mở hốc bị chặn khi chưa xem ký ức hoặc chưa xem riêng dấu vành hốc. Dấu sai không mở hốc. Dấu đúng mở điểm nhặt dao. Các manh mối cần thiết có trong tuyến đang chơi. |
| Dao và chuyển sang ngưỡng | **Đạt.** Nhặt dao một lần và hiện đúng trong khay. Chưa chọn dao thì thao tác thử không hoàn thành. Sau khi dùng đúng, vẫn phải xem phần ký ức về dao mới rời được phòng. Có thể bỏ qua mục rà hồ sơ gia đình và tới cuối màn. |
| Thứ tự apparition | **Đạt.** Bốn sự kiện gắn với chốt hồ sơ, đọc hết cassette, nhặt dao và tới ngưỡng. Trong cảnh báo, thử đi sớm không thay đổi trạng thái. Tải checkpoint trước khi cảnh báo kết thúc vẫn phải xem cảnh báo trước khi qua. |
| Sai lối và tải lại | **Đạt.** Cố lách cửa trước khi dùng dao đưa Nam về chỗ lùi. Dùng **Tạm dừng → Tải checkpoint** khôi phục đúng toàn bộ snapshot đã đối chiếu, gồm phòng, ba vật phẩm, số lượt, clue, puzzle và event. Lựa chọn item đang cầm được xóa. |
| Sai vật và thoát | **Đạt.** Quay lại ngưỡng sau khi lùi không phát cảnh báo lần nữa. Dùng cassette không mở cửa và không làm mất cassette hoặc dao. Dùng dao mở được đường qua, dao còn trong túi và chưa gán ending. |
| Continue, backup và nạp lại scene | **Đạt.** Continue phục hồi mốc kết thúc. Backup phục hồi checkpoint ngưỡng với đúng dao và event. Unity nạp lại scene rồi Continue được. Bắt đầu mới quay về phòng đầu với túi trống. |
| Hồi quy Màn 1–4 | **Đạt.** 7 kiểm tra cấu trúc, 42 kiểm tra logic và 11 kiểm tra Play về điều hướng scene, Continue, backup và preview Editor. Kiểm art đạt 4/4 trong bản sao dùng meta LF của Git. Checkout CRLF có thể vẫn báo sai hash meta dù GUID và nội dung nhất quán. |

Mốc bàn giao `292b709` đạt **17/17** nhóm kiểm tra tự động Màn 7 và **7/7** nhóm riêng cho hộp gỗ. Các ca nhỏ trong bảng mô tả lượt kiểm tra cũ. Xem [báo cáo Play Màn 7](../Game/Assets/FabricatedDawn/Reports/chapter07-play-checks.json).

## Kinh dị và art consistency

| Event | Quan sát trong Unity | Phần còn tạm |
| --- | --- | --- |
| Bóng khi chốt hồ sơ | Cảnh báo ở chân màn hình xuất hiện trước. Phòng tối thoáng qua, bóng nhỏ lướt qua mép cửa rồi mất. Nút và khay đồ được ẩn trong nhịp hiện bóng. | Cue còn dựa vào chữ và ánh sáng. Chưa thử xem một người mới có phát hiện bóng ở mép ngoài khung ngay lần đầu. |
| Bóng sau cassette | Chỉ hiện sau dòng cuối. Bóng lướt trong khung cửa nâu. Hình nền đậm lên và trả lại thao tác sau khi bóng lui. | Cassette vẫn trình bày bằng chữ. Chưa có âm khớp thời điểm dừng băng để kiểm. |
| Vong nam khi nhặt dao | Bóng thu lại về lối bên phải sau khi dao xuất hiện. Lời hướng dẫn và điểm bấm cùng chỉ lối bị che. | Silhouette vẫn là hình tạm, chưa có diễn xuất động của nhân vật, vật che khuất và bóng đổ chi tiết đã duyệt. |
| Bóng cản ở cửa nâu | Có nhịp đợi trước khi bóng tiến lên, cảnh mờ theo nhịp, góc nhìn giữ nguyên. Sau khi bóng khuất, hành động bám đúng cửa vừa có tín hiệu. Người chơi phân biệt được nhịp nguy hiểm và nhịp được dùng đồ. | Truy đuổi vẫn theo lượt. Chưa có âm thanh đã duyệt. Với hình bóng giản lược, cảnh tạo căng thẳng từ việc chắn đường, nhưng chưa đủ căn cứ để nghiệm thu mức độ sợ hãi. |

Ảnh Play ở phòng ngủ và phòng khách M1, phòng khách M2–3, chiếu nghỉ M4 cùng PNG `hall-past.png` cho thấy M7 dùng lại khung phối cảnh, nền vẽ tay, texture và quy tắc ánh sáng của game. Hình bóng đã được căn theo khung cửa và độ sâu, giảm độ đục để còn thấy chất liệu nền. Hình học silhouette vẫn đơn giản và thiếu chất liệu ở viền. Khuôn mặt, tóc, trang phục, tỷ lệ cơ thể chi tiết và bóng đổ của model cuối chưa có trong scene để chấm. Không sửa PNG nền, GUID, thiết kế hoặc mẫu nhân vật. Cassette và dao dùng lại hình Vault dưới dạng icon thử.

## Phân loại và nghiệm thu

| Mức | Kết quả |
| --- | --- |
| Critical | Không ghi nhận mất save, bế tắc hoặc thiếu đích di chuyển trong các tuyến đã thử. |
| Major đã sửa | Hướng dẫn truy đuổi chỉ vào bóng đã biến mất và nút xuất hiện khi người chơi chưa lấy lại điều khiển. Đã đổi mục tiêu sang cửa nâu, thêm nhịp báo, khóa input và ghi event ở cuối nhịp. Mốc hướng dẫn giờ cập nhật sau nhặt băng, đọc hết bản chép và xem ký ức dao. |
| Minor đã sửa | Các nhãn ở phòng ký ức và cặp vật trên bàn chồng nhau. Đã tách vùng bấm và kiểm lại bằng panel picking. Hai thumbnail cassette và dao khuyết đã được gắn icon Vault có sẵn. |
| Minor còn tồn tại | Unity Search ghi ngoại lệ về chỉ mục khi khởi động batch, tái hiện trên baseline. Các tour đã hoàn thành. Bản chơi chưa có cue âm thanh của M7 để đánh giá đồng bộ. |
| Polish và phê duyệt | Bố cục đạo cụ chữ còn là placeholder. Cần duyệt biểu hiện cuối của các bóng, độ dài cảnh và cue âm thanh. Cần người chơi mới kiểm mức dễ đọc và cảm giác sợ. |

**Dữ liệu chờ nhóm duyệt.** Giữ nhãn `PROVISIONAL - CẦN NHÓM DUYỆT` cho mốc 40°C, nguồn lời kể đi viện, giấy lần khám, bản chép cassette, thư và các ghi chép. Vị trí/dấu trên hốc và cách chia đoạn ký ức vẫn là phương án thử. Không thay đổi sự kiện, quan hệ nhân vật hoặc twist.

**Cổng chuyển Màn 8.** Màn 7 đạt tiêu chí kỹ thuật trong preview và không còn lỗi Critical/Major trong các đường đã kiểm. Chưa xác nhận đủ điều kiện chuyển Màn 8 theo nghiệm thu đầy đủ vì horror, âm thanh và dữ liệu tạm chưa được duyệt. Chưa kiểm tuyến M6→M7→M8 hoặc bản build phát hành vì preview đứng riêng và chưa có hai điểm nối đó.
