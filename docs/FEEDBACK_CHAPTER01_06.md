# Feedback QA · Chapter 01–06

**Bản đối chiếu** `fullgame/integration-review` tại `76321ba`.
**Căn cứ** Phản hồi chơi tay của team, tour Play Mode từ Opening đến Good Ending và đối chiếu trực tiếp dữ liệu scene, hotspot, vật phẩm và checkpoint. Tour 33/33 chạy theo đường biết sẵn. Kết quả đó xác nhận campaign có đường đi qua, chưa phủ được việc người chơi tự tìm lời giải, các thứ tự khám phá khác hoặc lỗi lặp phòng thờ do người chơi báo.

## Quy tắc chung cho mặt bằng

Dùng M7–8 làm mốc cho cùng một căn nhà. Tầng 1 giữ phòng khách, bếp và những lối đã có trong dữ liệu. Tầng 2 gồm hai phòng ngủ, phòng thờ và WC, nối qua hành lang và cầu thang. Phòng cửa xanh là phòng MC ở PRESENT và phòng bé ở PAST. Phòng cửa gỗ cạnh WC là phòng ngủ 2 ở PRESENT, phòng ngủ kiêm chỗ làm việc của vợ chồng ở PAST. Ghi rõ góc nhìn nào thuộc cùng một phòng.

- **Không đi tắt giữa các tầng.** Tuyến chuẩn từ bếp lên tầng 2 là **bếp → phòng khách → cầu thang → hành lang tầng 2 → phòng đích**. Có thể chuyển góc bằng click qua cửa hoặc cầu thang nhìn thấy được. Một hotspot ở bếp đi thẳng đến phòng trên tầng 2 là lỗi. Chiều ngược lại cũng phải có các điểm nối tương ứng.
- **Đã thấy sai tuyến ở M5.** `M5_TO_SHRINE_SAFE` đi thẳng từ khu bàn ăn đến phòng thờ. `M5_SHRINE_BACK_PAST` đi ngược lại thẳng về khu bàn ăn. `M5_CHASE_TO_SHRINE` nhảy từ phòng làm việc đến phòng thờ, bỏ qua hành lang. Đưa ba tuyến về đúng các nút phòng và cửa. Có thể giữ nhịp gấp bằng âm thanh và mốc nhìn trong lúc tháo chạy.
- **Cần rà M1 và M6 bằng sơ đồ.** M1 có liên kết bếp ↔ `M1_WC1` và đã có WC tầng 2. Cần xác định `WC1` là góc nhìn của WC hiện hữu hay một lối/không gian thêm trước khi giữ. M6 cần xác nhận hướng ra từ phòng thờ tới hành lang và cửa phòng bé. Khi chuyển PRESENT/PAST, giữ mặt bằng và điểm quay, thay nội thất và trạng thái môi trường.
- **Tiêu chí nghiệm thu.** Lập bảng phòng, tầng, cửa nối, đích và ảnh góc nhìn. Chơi tay cả chiều đi lẫn về. Thử cửa đóng ở PAST và xác nhận không còn hotspot đi ra vườn hoặc nhảy tầng. Có thể thêm kiểm tra tự động để chỉ cho phép đổi tầng qua cạnh cầu thang đã khai báo.

## Chapter 01 · Sinh hoạt và làm quen căn nhà

- **Gameplay và nhịp kể.** Chìa khóa, tủ và việc dọn đồ dạy chọn vật phẩm và dùng đúng chỗ. Bếp, WC và phòng thờ làm quen đường đi trước khi M2 cần người chơi nhớ chúng. Gương, dấu tay và bóng bay có tác dụng vì xuất hiện ở những nơi vừa quen. Chặng sinh hoạt trở nên khó đọc nếu nhiều việc trông có thể làm ngay nhưng thực tế đang bị khóa theo thứ tự.
- **Điểm kẹt cần tái hiện.** Ghi tên phòng, HUD, vật đang chọn và thao tác cuối. Kiểm tra riêng các mốc cất quần áo rồi dọn sách, bữa cơm rồi WC, và nghe hết chuyện nhóm mới hiện **Chơi Vỗ Vai Ma**. Tour đã qua các mốc này khi biết thứ tự; chưa xác định chính xác người chơi đang kẹt ở mốc nào.
- **Hướng sửa.** Báo điều kiện còn thiếu ngay tại vật hoặc cửa. Sau bữa cơm và cuối thoại, cập nhật nhiệm vụ tức thì. Giữ bài hướng dẫn dùng chìa khóa ngắn, không thêm minigame dài cho việc dọn đồ. So lại đường bếp, WC và cầu thang theo sơ đồ chuẩn.
- **Nghiệm thu.** Người chơi mới phân biệt được vật bắt buộc với công tắc trang trí, dùng được chìa, đi đúng đường và tìm được bước sang M2. Tải lại giữa chừng không yêu cầu làm lại việc đã hoàn tất.

## Chapter 02 · Vỗ Vai Ma và thoát thân

- **Gameplay và kể chuyện.** Chuyển từ trò chơi bốn góc sang truy đuổi là bước tăng áp lực tốt. Cần phản hồi rõ từng lượt đã xong và báo rõ lúc luật đổi. Nếu người chơi phải thử từng cửa mới biết hướng thoát, độ khó đến từ thiếu thông tin.
- **Độ khó và không gian.** Dùng cửa, chân cầu thang và hướng lên phòng thờ đã học ở M1. Báo nguy hiểm bằng âm thanh và tín hiệu nhìn được. Test cả đường đúng, nhầm đường một lần và nhầm tiếp sau khi hết bảo hộ.
- **Code và checkpoint.** Luồng đã kiểm tra rằng sai đường có thể tiêu một lượt bùa và sai tiếp khi hết bảo hộ dẫn đến Bad End. Phản hồi cần nói rõ bùa đã cứu, số lượt còn lại và vị trí vừa quay về. Tải checkpoint phải trả đúng trạng thái đã lưu và không tiêu hao hai lần.
- **Nghiệm thu.** Người chơi có thể chỉ ra hướng mình chọn dựa vào dấu gì, và hiểu vì sao lần sai vừa rồi được cứu hoặc dẫn tới kết thúc.

## Chapter 03 · Điều tra ngoài nhà

- **Gameplay và kể chuyện.** Hợp đồng, điện thoại, hàng xóm và tạp hóa có thể tạo các nguồn chứng cứ khác nhau. Tour đã thử thiếu bằng chứng, chọn sai và đọc hết thoại mới ghi manh mối. Vấn đề cần kiểm tra tay là liệu người chơi có hiểu mình đang kiểm chứng chuyện gì trước khi được yêu cầu đi mua đồ, gọi điện rồi quay lại.
- **Hướng sửa.** Giao cho bảng điều tra một câu hỏi rõ. Cho đối chiếu các nguồn có nội dung đọc lại được, và chỉ ra loại thông tin còn thiếu khi người chơi kết luận sớm. Giữ đồ tùy chọn tách khỏi điều kiện rời nhà. Nếu một món chưa có công dụng sau khi nhặt, cắt yêu cầu nhặt hoặc gắn công dụng thực tế trước khi giữ.
- **Nghiệm thu.** Người chơi biết lý do quay lại căn nhà, biết vật nào cần để mở cửa hông và có thể nhắc lại kết luận của mình mà không đọc lời giải từ HUD.

## Chapter 04 · Hành lang lặp và sang PAST

- **Gameplay và độ khó.** Hai góc hành lang, dấu cố định, chìa cửa hông và trạng thái then là những thay đổi người chơi có thể quan sát. Tour xác nhận đi sai vẫn giữ manh mối. Sau khi đổi thế giới, người chơi còn phải kiểm tra lối ra, cửa sổ và vật đối chiếu. Nếu mục tiêu không đổi ngay, họ dễ tưởng đã hoàn thành khi mở cửa.
- **Không gian.** Giữ đúng hai hướng quay và điểm nối cầu thang giữa hai trạng thái. Dấu mốc cố định phải đọc được ở cả hai góc. Khi vòng lặp trả người chơi về chỗ cũ, cho thấy họ đang đứng trước cùng một dấu; đừng chỉ đổi dòng chữ.
- **Nghiệm thu.** Từ checkpoint, người chơi thử được một đường sai, giải thích được dấu nào không đổi, rồi mở cửa và biết còn thiếu kiểm tra gì trước khi sang M5.

## Chapter 05 · Tách vai trò của màn khỏi M7

- **Trùng chứng cứ và đạo cụ.** M5 đã mở hộp cũ bằng chìa ở phòng bé và có sổ sốt, vỏ thuốc, mảnh ảnh. M5 còn lấy thư và cassette trong ngăn kéo. M7 quay lại phòng bé, có minigame hộp sơn hoa rồi tiếp tục điều tra sổ, thư và băng. Dữ liệu hiện tại chưa giúp người chơi phân biệt hai hộp hay hiểu vì sao phải mở lại. Cần chốt một trong hai hướng: M5 chỉ **mở hộp đồ chơi rõ ràng là một đạo cụ khác**, với phần thưởng là đồ chơi và lựa chọn về vong nhi; hoặc bỏ bước mở hộp ở M5 và dành hộp sơn hoa cùng vật chứng cho M7. Nếu giữ hai hộp, tách tên, sprite, vị trí và phần thưởng. M7 phải cung cấp chứng cứ mới, tránh kể lại nguyên kết luận đã có ở M5.
- **Ghép tranh sáp.** `M5_MERGE_SHARDS` hiện bấm một lần để hệ thống ghép xong. Chuyển thành minigame kéo thả ba mảnh, có hình cắt thật và phản hồi khi khớp; khi ghép xong mới thấy vị trí liên quan. Cho thoát rồi mở lại với trạng thái đang ghép. Nếu vẫn có khóa số, lịch và ảnh phải cho người chơi dữ kiện và ổ khóa phải nhận mã họ nhập. Hiện ngăn kéo tự ghép mã khi bấm.
- **Vong và truy đuổi.** Các điểm `M5_TALK_CHILD` và `M5_HUSBAND_GHOST` đang phụ thuộc việc bấm vào mục dành cho vong; nút nấp và rút về phòng thờ cũng tự xác nhận hành động thoát. Cho vong xuất hiện khi người chơi chạm tới một việc có ý nghĩa, chẳng hạn rời hộp đồ chơi đúng lúc hoặc đóng thư. Tách hình và âm thanh khỏi hotspot; vong nhi không trở thành mục tiêu tấn công trong cảnh xuất hiện. Khi chạy về phòng thờ, qua đúng hành lang và cửa.
- **Nghiệm thu.** Người chơi tự ghép tranh, nhận biết trò chơi nào thuộc M5, hiểu lựa chọn với vong nhi và có thể kể M7 còn điều gì chưa được khám phá.

## Chapter 06 · P0 lỗi kẹt và làm lại nhịp cảnh

- **Triệu chứng từ playtest.** Người chơi bị kẹt trong phòng thờ, các thao tác hoặc diễn biến có cảm giác lặp và không tìm được lối thoát. Chưa có checkpoint và chuỗi thao tác đủ để xác định cờ nào bị thiếu hoặc diễn biến nào chạy lại. Giữ lỗi ở mức chặn tiến trình cần tái hiện, chưa kết luận mọi save đều kẹt.
- **Đường hiện tại trong dữ liệu.** Chỉ thao tác `M6_MAP_WALL` giải `M6_DREAM_GUESSED`. Hai mục tủ và dao chưa giải cờ này. Phá bảo hộ cần cờ trên, rồi nút né đòn đặt `M6_BREACH_ESCAPED`. Sau đó mới có đường ra hành lang và vào phòng bé M7. Tour biết đường đi và qua được, còn người chơi thử các mục hợp lý khác có thể không nhận được chỉ dẫn đủ rõ. Nút “né đòn” hiện xác nhận sẵn một hành động đáng ra người chơi cần thực hiện.
- **Hướng dựng lại.** Chốt một câu hỏi duy nhất cho cảnh giấc mơ; người chơi quan sát dấu hiệu và đối chiếu sơ đồ có thật. Chuyển từ mơ sang tỉnh bằng một thay đổi rõ của cùng căn phòng. Khi bảo hộ vỡ, phát cue một lần, cho thấy cửa đi và một lựa chọn né tránh có thể thực hiện. Qua cửa phòng thờ → hành lang tầng 2 → phòng cửa xanh. Để M7 giữ vai trò tìm và giải cơ chế cất dao; M6 chỉ gợi hướng nếu nội dung này được duyệt.
- **Code và nghiệm thu.** Kiểm tra ba mốc lưu trước biến cố, sau phá bảo hộ và sau thoát. Retry, Continue, chọn sai sơ đồ, quay lại phòng và bấm nhanh lặp đều phải nhất quán. Không phát lại biến cố đã hoàn thành. Luồng đúng phải vào M7 ở phòng bé với trạng thái phòng thờ đã vỡ và lựa chọn M5 còn nguyên. Người chơi mới phải tự tìm được đường ra mà không đọc thứ tự ID.

## Kiểm kê mục đích vật phẩm

| Vật phẩm | Dùng ở đâu trong bản hiện tại | Feedback |
| --- | --- | --- |
| `M1_KEY` | Mở tủ ở M1 | Có công dụng rõ. Rà việc giữ chìa sau khi tủ đã mở nếu không còn lần dùng khác. |
| `M1_AMULET` | Cứu ở nhánh sai M2; có điểm sử dụng ở encounter M8 khi còn lượt | Giữ. Hiển thị lượt còn lại và trạng thái đã tiêu hao. |
| `RUSH_SIDEKEY` | Nhặt M3, rút then cửa hông M4 | Giữ. Giúp người chơi nhận ra cửa tương ứng mà không ghi lời giải vào HUD. |
| `RUSH_WARD` | Được nhặt và kiểm tra trong luồng bàn giao; chưa thấy thao tác sử dụng hợp lệ trong campaign đã rà | Chốt công dụng riêng với bùa M1 và vật trấn M5; nếu chưa làm, bỏ yêu cầu mang theo. |
| `RUSH_INCENSE`, `RUSH_MATCHES`, `RUSH_BATTERIES` | Có điểm mua/bàn giao M3; chưa thấy điểm sử dụng hợp lệ trong luồng M1–8 đã rà | Chỉ giữ khi có hành động cụ thể và phản hồi. Pin cần thiết bị nhận pin; nhang và diêm cần thao tác tương ứng. |
| Ba mảnh sáp M5 | Cấp điều kiện cho nút ghép | Dùng trực tiếp trong minigame, sau ghép lưu bản hoàn chỉnh hoặc manh mối thay vì chất thêm mảnh đã dùng trong túi. |
| `M5_TOY_KEY` | Dùng mở hộp cũ ở M5 | Giữ nếu đội xác nhận đây là hộp đồ chơi riêng. Nếu bỏ bước trùng với M7, bỏ cả chìa khỏi luồng bắt buộc. |
| `M5_WARD_CHARM` | Nhánh dùng vật trấn làm hại vong nhi ở M5 | Có công dụng ở nhánh tùy chọn. Xem lại cách đặt tên và giải thích để phân biệt với hai vật hộ thân còn lại. |
| `M5_HUSBAND_LETTER`, `M5_CASSETTE` | Dùng làm điều kiện đọc/nghe M5 và vẫn có trong inventory khi qua M7. Chưa thấy vật M5 được chọn để phát băng hoặc trình bày tại hotspot M7–8 | Chốt chúng là cùng bản chứng cứ hay hai bản khác nhau. Nếu cùng vật, M7 phải đọc được trạng thái đã lấy và mở ra thông tin mới. Nếu M5 chỉ cần ghi nhận, lưu vào sổ và bỏ vật trùng khỏi inventory. |

**Thứ tự xử lý** P0 tái hiện và mở đường thoát M6. P1 khóa mặt bằng M1–6 theo sơ đồ chuẩn và chốt ranh giới chứng cứ M5/M7. P1 đổi thao tác ghép tranh sáp, xuất hiện vong và thoát phòng thờ thành hành động người chơi có thể thực hiện. Sau đó rà vật phẩm dư và chạy thử tay từ M1 đến M7 trước khi cập nhật kết quả.

Đây là feedback và tiêu chí nghiệm thu. Chưa thay đổi gameplay trong lượt rà soát này.
