# Màn 7 — Sự thật bị chôn giấu

Luồng rework, sơ đồ phụ thuộc và cách chạy hiện tại nằm ở [Màn 7–8 · Sơ đồ điều tra](CHAPTER07_08_INVESTIGATION.md). Mô tả gameplay bên dưới ghi lại bản preview trước rework.

Mở `Game/` bằng Unity 6000.6.6f1. Chọn **Tools → Fabricated Dawn → Game → Mở Màn 7 (bản thử)**, bấm Play rồi chọn **Bắt đầu**. Scene nằm ở `Assets/FabricatedDawn/Chapters/Chapter07/Chapter07.unity`.

Bản thử chạy riêng trong Editor. Nó vào căn nhà oán niệm với túi và sổ trống, rồi đưa vật chứng cần thiết vào chính các phòng của Màn 7. Checkpoint nằm dưới `Application.persistentDataPath/ChapterPreviews/Chapter07/` với cùng định danh nội dung. Scene chưa được nối vào manifest chính hoặc Build Settings. Mở đầu và Màn 1–4 vẫn dùng đúng manifest, scene và checkpoint hiện có.

## Chơi thử

| Phân đoạn | Tương tác và tiến độ |
| --- | --- |
| Cơn sốt 40 độ | Đọc sổ, bao thuốc, lời kể và giấy lần khám. Đối chiếu bốn nguồn để ghi kết luận và mở bàn làm việc. Sau khi chốt kết luận có một bóng lướt qua mép phòng. |
| Sự đồng lõa im lặng | Lấy băng và bút chì. Chọn bút chì tại điểm sửa băng. Đọc hết bản chép, rồi đối chiếu với thư và ghi chép. Bóng thoáng qua sau khi băng kết thúc. |
| Trình tự bi kịch | Đọc dấu vết. Sắp bốn thẻ về hai người lớn sau mốc bé qua đời, xem ký ức rồi đọc dấu hốc. Chọn miếng chốt khớp với dấu đã quan sát để lấy dao. Chọn dao và thử tại lối vong nam cản, rồi xem phần ký ức về con dao. |
| Rà lại hồ sơ | Có thể xem lại ghi chép gia đình trước khi rời phòng. Hướng điều tra người thứ năm, danh tính và điều kiện True Ending chưa được triển khai. |
| Truy đuổi | Đợi cảnh báo và bóng ở cửa nâu. Khi các nút hiện lại, chọn dao rồi bấm **Giơ dao ở cửa nâu**. Nếu cố bước qua sớm, Nam lùi về chỗ chuẩn bị và có thể thử lại hoặc dùng **Tạm dừng → Tải checkpoint**. Qua ngưỡng thành công mở mốc dừng Màn 7. |

Chọn sai không ghi tiến độ hoặc tiêu hao vật phẩm. Checkpoint dùng lại trạng thái phòng, vật phẩm, manh mối, puzzle và sự kiện đã có. Bản chơi thử dùng các lượt tương tác ở ngưỡng giống cách chọn lối trong Màn 2. Tải khi cảnh báo đang diễn ra giữ sự kiện ở trạng thái chưa hoàn thành. Tải sau khi đã thấy hết bóng trở về đúng ngưỡng và không phát lại cảnh báo.

## Nguồn và mức duyệt

Luồng xác nhận dựa trên bản *BTL Game Nhóm 1*, mục 4 và 5.8. Bé mất trước hai người lớn. Bà nội che giấu việc bỏ bê chữa trị. Người chồng biết và bênh mẹ. Người vợ phát hiện sự thật trước cuộc đối đầu. Hai vong trưởng thành bị con dao ký ức làm khựng. Dao còn trong túi sau khi dùng.

Các đề xuất dưới đây có nhãn **PROVISIONAL - CẦN NHÓM DUYỆT** trong nội dung hiển thị hoặc thuộc bản chơi thử được ghi rõ bên dưới. Câu chữ, danh sách đáp án, vật chứng, vị trí bấm, điều kiện và trình tự nằm trong `Chapter07.asset`. `PreviewSettings.asset` giữ mục tiêu và danh mục item của lượt thử. C# chỉ kiểm điều kiện và đáp án lấy từ asset.

| Đề xuất | Lý do và phần cần duyệt |
| --- | --- |
| Một mục 40°C trong sổ, bao thuốc và giấy ghi lần khám chưa diễn ra | Tạo mâu thuẫn trực tiếp có thể kiểm bằng nhiều nguồn. Chốt ngày, nguồn hồ sơ, nội dung và căn cứ đối chiếu. Phiên bản M3 hiện chưa có lời bà nói đã đưa bé đi viện. Đây là bản tóm lược trong hồ sơ thử và chưa có nguồn thu thập chính thức. |
| Bản chép băng, tóm tắt thư và ghi chép ly hôn | Cho phép thử luồng và lưu mốc đã đọc hết. Nhóm cần duyệt nội dung chính xác, nơi tìm các vật và bản thu nếu dùng giọng. Bản thử phát nội dung bằng chữ. |
| Chia ký ức thành phần xác nhận trình tự và phần lý giải tác dụng dao | Cho phép giải timeline trước, tìm dao rồi học kỹ năng. Cần chốt điểm phát đầy đủ của từng đoạn theo các mục 3.9, 5.8.4 và 5.8.5. |
| Hốc ở mép tủ, dấu hình vuông khuyết một góc | Đáp án có vật chứng quan sát được, gợi cách dò dấu kiến trúc đã học ở M4. Cần duyệt vị trí thật, dấu trên hốc và cách nối tín hiệu từ M6 sau này. |
| Truy đuổi theo lượt, lùi lại khi chọn đường sớm | Tạo một lần thử sai và phục hồi bằng thao tác đúng. Bản thử dùng con dao tìm được trong màn. Vật trấn chỉ có thể nối sau khi M5 có dữ liệu thực. |
| Nền và hình thử | Dùng `hidden-room.png`, `living-past.png` và `hall-past.png` của RushFour, bóng dựng bằng code và icon bút chì, cassette, dao trong Vault. Các điểm tương tác có nhãn là placeholder để kiểm tuyến. Vị trí đạo cụ, sprite nhân vật, pose, nhịp và sound cue cuối cần duyệt trước khi thay art. |

## Khi nối tuyến chính

Giữ nguyên ID phòng, puzzle, hội thoại và item đã có. `Chapter07.asset` chứa dữ liệu chapter để đăng ký vào campaign sau khi có lối vào thật. Chuyển các vật chứng có nguồn ở màn trước sang nguồn được duyệt, rồi dùng điều kiện bằng clue hoặc event thực. Không đọc giá trị tạm của vong nhi, phòng thờ, vật trấn hoặc báo mộng từ checkpoint thử để xác định diễn biến ở tuyến chính.

Dùng **Tools → Fabricated Dawn → Game → Kiểm tra Màn 7 trong Play** để chạy lượt kiểm tra UI với checkpoint cách ly. Dùng hai lệnh kiểm tra campaign hiện có để kiểm lại Màn 1–4.

Xem [báo cáo kiểm thử Màn 7](CHAPTER07_QA.md) để đối chiếu các ca nghiệm thu.

Trong bản thử ngày 14/12/2026, mốc cuối Màn 7 có nút **Tiếp tục sang Màn 8**. Lối này mở scene Chapter08 trong Editor và dùng lại checkpoint đang chơi. Xem [hướng dẫn và điều kiện Good Ending của Màn 8](CHAPTER08.md).

## Chơi thử ổ khóa tủ giấy P7.2

Tìm kẹp tóc dưới giấy lót hộp thiếc ở bếp, sau đó bấm ổ khóa tủ giấy. Kéo cán đồng để giữ lực. Kéo trực tiếp từng chốt và thả khi thấy vành chốt sáng khớp vạch ngang. Chốt kẹt hoặc nhấc quá sẽ rơi về, còn các chốt đã đặt giữ nguyên. Quay lại cảnh sẽ lưu các chốt đã đặt. Khi mở lại, kéo cán để giữ lực một lần nữa.

Tủ mở ra xấp hồ sơ đã có. Cue đèn và ngăn kéo chỉ bắt đầu khi rời màn cận. Dùng **Tools → Fabricated Dawn → Game → Kiểm tra ổ khóa P7.2 trong Play** để chạy bộ kiểm tra có checkpoint cách ly.
