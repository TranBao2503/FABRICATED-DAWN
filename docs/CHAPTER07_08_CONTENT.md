# Màn 7–8 · Nội dung, nhiệm vụ và đạo cụ

## Kết quả rà soát

Kiểm kê bản đầu có 18 phòng, 28 manh mối, 8 loại vật phẩm và 614 trường chữ hoặc hình cần đối chiếu. Các bảng kiểm kèm theo định vị theo ID Unity để nhóm tìm đúng trường và sửa tiếp. Bản này chỉnh phần trình bày của tuyến đang chơi trong Editor. Tên bé Mai, ngày 18–19/9, phòng khám, bác sĩ và các chi tiết sinh hoạt là nội dung đạo cụ được viết cho lần triển khai này. Logic của hồ sơ tiếp nhận, vai trò người chồng, thứ tự các cái chết và điều kiện Good dùng các mốc của thiết kế hiện hành.

## 1–3. Nhiệm vụ và chữ trong cảnh

- Các mốc nhiệm vụ trong `Chapter07/PreviewSettings.asset` dùng một câu ngắn về việc cần làm. Nhiệm vụ cập nhật khi ghi được nguồn, giải xong câu đố, đổi phòng hoặc qua ngưỡng. Sổ có mục **Nhiệm vụ** ghi mục tiêu hiện tại, **Đã biết** và **Chưa biết**, với mục đã biết dựa trên tiến trình.
- Chín bảng suy luận có ba mức gợi ý do người chơi tự mở. Số tập, đầu rãnh của khóa và nguồn phải gắn nằm trong vật chứng hoặc gợi ý được mở chủ động. Phụ đề ở ngưỡng cửa báo âm thanh và bóng đang xuất hiện. Lời thoại Nam ở phòng ký ức nói về chiếc ghế nhìn thấy và lời bà đã ghi.
- Đã đối chiếu câu, nhãn, phụ đề kinh dị, lựa chọn và phản hồi qua bảng trước/sau. Bộ kiểm Play kiểm việc đọc toàn trang, tăng cỡ chữ, ghi manh mối riêng, đổi trang cassette và mở nhiệm vụ trong sổ.

## 4–5. Các tài liệu đọc được trong Unity

Nguồn chữ đặt tại [InvestigationDocuments.json](../Game/Assets/FabricatedDawn/Chapters/Chapter07/InvestigationDocuments.json). Giao diện mở gần kín màn hình, có ba cỡ chữ, cuộn và xem các mặt có dữ liệu. Nội dung hiển thị bằng chữ Unity để giữ dấu và cho phép sửa mà không xử lý ảnh. Dấu vật chứng trong sổ lưu đoạn đã chọn hoặc tên nguồn, giữ nội dung kết luận riêng khỏi bản ghi gốc.

| Tài liệu | Số chữ | Vai trò |
| --- | ---: | --- |
| Sổ ghi bệnh | 216 | Tám lần đo qua hai ngày, giờ, nhiệt độ, tình trạng thuốc và ô đi khám bỏ trống |
| Mẩu giấy kẹp bìa | 55 | Tờ lịch và số tập ở chỗ người mẹ để lại |
| Mặt bạc vỉ thuốc | 64 | Tên, hàm lượng còn đọc được, ngày viết chì, phần cấp thuốc và lượng dùng bị mất |
| Giấy lót hộp | 41 | Góc giấy cộm và dấu chìa |
| Lời bà nội | 106 | Lời kể sáng 18/9 và câu riêng về chiếc ghế |
| Phiếu hẹn | 76 | Tên bé, tuổi, ngày giờ, bác sĩ, dặn lúc hẹn, ô xác nhận |
| Sổ tiếp nhận | 75 | Lượt đến, ô chữ ký, đơn thuốc và biên lai |
| Thư người chồng | 193 | Điện thoại bàn, đầu VCD, tờ hẹn và chiếc chìa; ngày và chữ ký |
| Thư người mẹ | 193 | Hai vợ chồng nói về sổ y bạ, bát men thỏ và chuyện trong ngõ; ngày và chữ ký |
| Dòng ghi bên thư | 40 | Dấu sử dụng của hộp gỗ và chỗ cất tờ rời |
| Tờ ghi ly hôn | 115 | Giấy tờ nhà, tiền tháng, cuộc hẹn và cách người chồng tránh nhắc tới con |
| Bản chép cassette | 247 | Kịch bản 1 phút 40 giây, chia hai trang, có tiếng ho, mô-tơ và quãng ngắt |
| Tờ rời ở căn phòng | 79 | Lá thư và chiếc ghế để người chơi tự xếp các cảnh |
| Trang Nam ghi | 92 | Nhật ký nguồn đã xem, giữ riêng giấy thật và ghi chép từ căn nhà |
| Mặt sau mảnh ảnh | 45 | Vết ép trên mảnh rời để đối chiếu với khung |
| Bìa hồ sơ | 99 | Lời kể, nơi cần tìm lại giấy và phần chép từ ký ức |

Hai thư phân biệt nét chữ và cách xưng hô. Phiếu khám và cassette dùng dạng chữ đánh máy. Chữ viết tay dùng Patrick Hand có dấu tiếng Việt, kèm giấy phép OFL trong thư mục art. [Nguồn font và giấy phép](https://github.com/google/fonts/tree/main/ofl/patrickhand)

## 6–8. Đạo cụ, bố cục và HUD

| Nhóm | Vấn đề ở bản đầu | Đã làm trong Unity |
| --- | --- | --- |
| Sổ, phiếu, thư và bảng giấy | Hình sơ đồ `fd-085` bị dùng lặp như vật thật; giấy dựng đứng trên bàn | Bìa sổ và tập giấy có mặt mở, phong bì có mặt rời, giấy đặt nằm thấp. Bỏ tham chiếu sơ đồ lặp khỏi các hotspot của hai màn |
| Hộp thiếc, vỉ thuốc, băng và máy cassette | Trạng thái khó phân biệt; nhãn vỏ băng cũ mang ngày lệch với bộ giấy | Hộp và máy có sprite mở/đóng. Băng có hai mặt, vỉ có mép cắt và nhãn giấy rời. Sprite của băng trong cảnh và túi dùng cùng nguồn |
| Khóa tủ, ngăn kéo, hộp gỗ | Ngăn kéo nhẹ như treo giữa tủ; hình hộp và chỗ bấm trùng lẫn | Ngăn nằm sát tầng tủ. Hộp có lớp đóng và mở theo trạng thái, tách chỗ xem rãnh khóa khỏi chỗ dùng khóa |
| Ảnh, thỏ và đồ sứ | Khung thiếu góc khó nhìn, mảnh ảnh trong túi từng là cả khung; vết đặt bát chưa hiện trực tiếp | Giữ chân dung gốc làm chuẩn, vẽ khung hở góc và mảnh rời. Có đáy bát, đĩa, cốc, cùng vết nhạt trên gạch biến mất khi đặt bát |
| Cảnh và HUD | Một số ảnh thiếu tiếp xúc mặt bàn; nút lùi từng che thỏ | Thu tỷ lệ và chỉnh phối cảnh giấy, thêm bóng tiếp xúc ở các vật đặt xuống, sửa vùng nút. HUD dùng nền giấy ố và chữ đậm, túi dùng ô sáng hơn, icon lớn và tên hiện khi rê chuột |

Các lớp mới đặt trong [InvestigationArt](../Game/Assets/FabricatedDawn/Chapters/Chapter07/InvestigationArt). Dùng công cụ ImageGen tích hợp để vẽ lại hoặc bổ sung đạo cụ từ Vault và nền phòng. Nền phòng khóa, ảnh người, âm thanh và art Vault gốc vẫn được dùng như nguồn. Các ảnh dựng thử không được gắn vào scene.

## 9. Phạm vi nghiệm thu

Unity 6000.6.6f1 đã chạy tuyến M7 → M8 → Good, thử thiếu nguồn trước Good và cố tình bị bắt sau khi đặt ảnh. Retry tải lại đồng thời vật phẩm, manh mối, neo và trạng thái encounter, rồi đặt lại ảnh để đi tiếp. Bộ ảnh Play Mode dùng độ phân giải 1280×720. Kiểm trực quan phát hiện và sửa khung xem vật bị trắng, lớp giấy còn dính mép ở sprite bên cạnh và nút lùi che thỏ.

Đo nhịp theo đồng hồ Unity của lượt điều khiển tự động, gồm thời gian chờ cảnh báo, đoạn dựng cảnh và Retry. Số đo này dùng để đối chiếu thứ tự và thời gian cưỡng bức. Thời lượng lần đầu và khả năng nhận ra các điểm cần xem trong ba giây còn cần người chơi chưa biết lời giải. Bản thu luồng âm Unity có các cue phát theo tiến trình. Kịch bản cassette còn chờ giọng thu tiếng Việt của người chồng.

- Lượt cuối đạt **24/24** kiểm tra M7–8 và Good, **51/51** kiểm tra cấu hình và chữ, **31** khung Play Mode ở 18 phòng, **11/11** kiểm tra Play Mở đầu–M4, **7/7** kiểm tra cấu trúc, **42/42** kiểm tra logic cũ và **4/4** kiểm tra art. 19 file runtime và dữ liệu được so lại với bản Unity đã kiểm, trùng khớp theo SHA-256.
- Lượt tự động đi M7 trong **15,23 giây**, phần M8 tới xác nhận Good thêm **15,40 giây**, các cảnh kết thúc tới hậu truyện thêm **5,62 giây**. Các thao tác đọc và suy luận của lượt này dùng đáp án đã biết.
- Luồng âm được thu riêng khi bật âm lượng. Các đoạn cassette, cửa nâu và phòng ảnh có tín hiệu và đỉnh dưới ngưỡng cắt. Chất lượng nghe cảm quan và tương quan âm lượng trên thiết bị của người chơi còn cần nghe thử.
