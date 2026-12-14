# Kiểm thử tích hợp Màn 7–8 và Good Ending

14/12/2026 · `man7-8` · Unity 6000.6.6f1 · Windows

**Đạt kiểm thử gameplay cho tuyến thử Màn 7→8→Good Ending trong Unity Editor.** Ba điểm neo và một phần chuỗi chứng cứ còn chờ duyệt. Màn 5–6 và lối nối từ campaign chính còn thiếu.

## A. Đã hoàn thành và kiểm thử được

| Tuyến | Kết quả | Nội dung đã kiểm |
| --- | --- | --- |
| Mở đầu và Màn 1–4 | 7/7 cấu trúc, 42/42 gameplay, 11/11 Unity Play | Scene tải đúng thứ tự. Túi đồ, manh mối, hội thoại, puzzle, sự kiện, trạng thái oán niệm và đường dẫn checkpoint giữ qua chuyển scene. Continue và backup về đúng chương, New Game về Mở đầu. Kiểm tra legacy được chạy trên bản sao với một mệnh đề gọi True Ending được bỏ qua. |
| Hộp gỗ P7.1 | 7/7 Unity Play | Kiểm giữ vị trí thanh trượt, cánh hoa đang ấn và cờ kinh dị qua checkpoint. |
| Màn 7 riêng | 17/17 Unity Play | Reopen scene và Continue được. New Game sau Continue trở lại đúng điểm bắt đầu của Màn 7, với túi trống. |
| Màn 8 riêng | 12/12 Unity Play | Kiểm đường đi, truy đuổi, Retry và Good Ending trong preview. |
| Màn 7→8→Good Ending | 29/29 Unity Play | Bắt đầu Màn 7 từ đầu, kiếm chứng cứ và dao qua HUD, tải lại scene Màn 7, Continue rồi mở scene Màn 8 thật. So sánh toàn bộ checkpoint nhận được với checkpoint vừa chơi. Sai khác đúng theo chuyển phòng, chương, phòng được mở và event chuyển màn. |
| Kiểm tra art gốc | 4/4 | Bộ nền và GUID theo khóa art. Palette ngày, đêm và oán niệm giữ theo tuyến cũ. |
| Build Windows x64 Development | Thành công, 0 lỗi, 1 cảnh báo | Cấu hình hiện tại đóng gói Mở đầu và Màn 1–4. Player khởi động headless và chạy qua cửa sổ quan sát 8 giây. Đối chiếu SHA-256 cho 6 tệp checkpoint trước và sau thấy khớp. Màn 7–8 nằm trong manifest preview Editor. |

### Các ca chính của Màn 7–8

| Ca | Kết quả trong Unity Play |
| --- | --- |
| 7.1 — Sốt và lần đi viện | Thu đủ sổ sốt, bao thuốc, lời kể và giấy lần khám mới mở bảng đối chiếu. Chọn sai giữ nguyên tiến độ. Chọn đúng cấp kết luận, ghi checkpoint và phát cue bóng. Con số, lời kể và hồ sơ trong lượt này là dữ liệu thử. |
| 7.2 — Cassette, thư và ghi chép | Lấy băng và bút chì từ scene. Chọn nhầm vật phẩm giữ nguyên đồ. Dùng bút chì mở bản chép cassette. Đóng khi chưa đọc hết chưa cấp clue. Đọc đủ để đối chiếu với thư và ghi chép ly hôn rồi mở lối tiếp. Có kiểm thứ tự thoại và trigger sau bản chép. |
| 7.3–7.4 — Trình tự, ký ức và dao | Timeline sai bị từ chối. Đọc dấu hốc và xem ký ức mới mở được bảng hốc. Chọn dấu sai không lấy được dao. Lấy dao, chọn từ túi, tập dùng rồi xem đoạn ký ức dao đủ mới rời phòng. |
| 7.5 — Cửa nâu và checkpoint | Cảnh báo chặn tương tác. Load lúc cue đang chạy giữ event ở trạng thái chưa xong. Sai đường lui được. Reload giữ chính xác checkpoint và xóa lựa chọn item còn treo. Qua ngưỡng đúng cách giữ dao. Continue và backup lần lượt về mốc cuối và trước ngưỡng. |
| 8.1 — Vòng hành lang và vong nam | Thử lối cũ quay về điểm trước. Vong nam xuất hiện một lần. Thiếu dấu thứ hai vẫn khóa lối. Đủ hai dấu và chọn dao mở đường, dao còn trong túi. |
| 8.2 — Lệ quỷ người mẹ | Tạo tiếng khiến mẹ đổi sang lần theo. Lộ diện chuyển sang truy đuổi rồi bị bắt nếu tiếp tục chờ. Nấp đúng lượt khiến bà rà tìm, mất dấu rồi tuần tra. Đổi phòng khi bị thấy cắt tầm nhìn. Giơ dao khi áp sát tạo đúng một lượt an toàn. |
| 8.3 — Ba neo và thất bại | Ảnh, bát và hồ sơ mở qua các bước quan sát, đối chiếu và dùng đúng vật phẩm. Thử sai tại khung ảnh hoặc chốt sớm giữ tiến độ. Bị bắt trước hoặc sau khi đặt neo ảnh đều tải lại toàn bộ checkpoint an toàn. Sau khi tải lại, người chơi lấy lại ảnh, giải đủ ba neo và vào khu kết an toàn. |

Hai scene được kiểm `UIDocument`, template, panel settings, background sprite, icon, script thiếu và liên kết prefab bị mất. Scene dựng bằng các đối tượng và UI dùng chung. Không có file prefab riêng trong phạm vi đã rà.

### Ca riêng Good Ending

1. **Điều kiện nội dung đã xác nhận.** Tuyến gia đình cần có chứng cứ về trách nhiệm của bà nội và trình tự bi kịch, giữ được liên hệ với vong nhi, rồi giúp hai mẹ con siêu thoát. Trở về thực tại thì bỏ vật chỉ thuộc ký ức và giữ thông tin để kiểm chứng. Đối chiếu *BTL Game Nhóm 1*, mục 3.7, 3.11, 3.13.5, 4.6 và 5.9.3–5.9.4. Nguồn chứng cứ thật và liên hệ vong nhi còn cần tích hợp.
2. **Cổng đang dùng trong preview.** Qua Màn 7, dùng dao vượt vòng vong nam, hoàn thành ba neo, mở chốt, rồi bấm trao ký ức tại `M8_RELEASE`. Lúc vào phòng, dù đã đủ điều kiện, trạng thái vẫn là `None` và `PastEnclosed`. Bỏ riêng từng neo trong 3 neo, từng clue trong 4 clue bắt buộc trên bản sao checkpoint vừa kiếm được đều khiến lựa chọn bị từ chối và giữ nguyên trạng thái, đạt **7/7 ca âm tính**. Lượt dương tính dùng nút HUD với các điều kiện đã kiếm trong gameplay.
3. **World, kho đồ và save.** Lựa chọn đưa phiên hiện tại sang phòng `M8_PRESENT` trong scene Chapter08, đặt `Good` và `Present`, dừng encounter, bỏ dao và các đồ `pastOnly`, giữ vật phẩm hiện tại, các clue và tiến trình puzzle. Lưu trạng thái đã kết thúc vào tệp test riêng rồi load thấy khớp. Trong luồng chơi, nút chơi lại dùng checkpoint trước lựa chọn và trả lại dao.
4. **Trình tự hiển thị.** Unity hiển thị hai silhouette lùi dần cùng các lớp khói, tự chuyển sang nhịp sụp đổ, rồi tới nền nhà thực tại và hậu truyện đưa chứng cứ, ghi chép tới cơ quan có thẩm quyền. Đã thử cả chuyển theo thời gian và nút Tiếp. Nhịp sụp đổ đang là màn tối với lời dẫn. Cảnh hóa người, dắt tay và nhóm thức dậy hiện được kể qua caption, nền và silhouette tạm.

## B. Đã triển khai, cần nhóm duyệt

- **Màn 7.** Chuỗi mâu thuẫn về việc đưa trẻ đi viện, đối chiếu vai trò người chồng, dựng lại bi kịch và công dụng của dao bám các mốc trong tài liệu. `PROVISIONAL - CẦN NHÓM DUYỆT` áp dụng cho chi tiết 40°C, câu chữ lời kể và giấy lần khám, bản chép cassette, thư, ghi chép ly hôn, vị trí và dấu mở hốc. Màn 3 hiện chưa chứa lời bà nói đã đưa bé đi viện.
- **Màn 8.** `PROVISIONAL - CẦN NHÓM DUYỆT` áp dụng cho vật phẩm và đáp án ba neo, vị trí/hướng camera, chỗ nấp, tuyến mẹ di chuyển và hồ sơ Nam mang ra. `M8_CHECKABLE_RECORD` là clue thử, `M8_RECORD` mang ghi chép thử. Cần duyệt nguồn giấy tờ thật trước khi dùng chúng như chứng cứ chính thức.
- **Art và horror.** So với Màn 1–4, các nền vẽ tay, hướng hành lang và lớp màu oán niệm vẫn nhất quán. Cửa nâu có dẫn dắt bằng cảnh báo và lớp tối trước bóng. Vòng Màn 8 dùng hai góc nhìn và vong nam lùi một lần. Người mẹ đổi hành vi theo thao tác người chơi. Độ căng đến từ chọn lượt nấp, lùi hay giơ dao, trong khi cảm giác bị săn vẫn phụ thuộc nhiều vào HUD. Ở phòng ảnh, HUD báo bà ngay lối vào nhưng silhouette chồng lên tủ giữa phòng, thiếu điểm tiếp xúc với sàn và bị nút che một phần. Màn 1–4 vẫn dùng người que. Chưa có mẫu nhân vật chạy trong Màn 7–8 để đối chiếu mặt, tóc, trang phục và chất liệu của bản cuối. Cảnh Good cần duyệt pose, tỷ lệ, mức che khuất của đồ đạc và chuyển động dắt tay. Hình thức kinh dị và cutscene cuối còn chờ nghiệm thu.
- **Hậu truyện.** Một đoạn mô tả trong tài liệu nêu hậu quả pháp lý cụ thể, còn mục nhân vật đặt trách nhiệm pháp lý theo đường chứng cứ. Build hiện tại diễn đến bước chuyển chứng cứ và ghi chép cho cơ quan có thẩm quyền. Nhóm cần thống nhất dùng đến mốc nào trong hậu truyện.

## C. Chưa triển khai, chờ quyết định hoặc dữ liệu

- **Nối Màn 4→5→6→7.** Cần checkpoint thật từ Màn 6 và mapping rõ các nguồn lời kể, hồ sơ và tín hiệu báo mộng vào Màn 7. Cần xác nhận mốc vào Màn 7, vật trấn, phòng thờ, lựa chọn với vong nhi, cách biểu diễn liên hệ với bé và dữ liệu nào thực sự được dùng trong Good Ending. Lượt preview không dựng dữ liệu thay thế cho tiến độ hai màn này. Khi có dữ liệu, kiểm tiếp lưu và tải trên tuyến liền mạch và tình huống Good bị khóa do thiếu điều kiện đã duyệt.
- **True Ending.** Trước khi triển khai cần duyệt danh tính người thứ năm, thời điểm biến cố, cách người bạn tiếp tục hiện diện, ý nghĩa và thứ tự các dấu hiệu tiếng chó, phản chiếu, số người và lần chạm vai. Sau đó mới chốt chuỗi chứng cứ và điều kiện nhánh. Lượt này không chạy test True Ending. Thất bại trong cuộc săn Màn 8 tải checkpoint, không đưa sang một nhánh Bad Ending mới.

## D. Chưa kiểm thử được trên bản cuối

- **Âm thanh.** Hai scene thử có 0 `AudioSource`; chưa có bản thu cassette, cue vong nam, tiếng động/nhịp truy đuổi hoặc cue kết được gắn. Đã kiểm sự kiện tiếng động và phản hồi HUD của người mẹ. Chưa thể chấm đồng bộ âm thanh với hành động.
- **Hiệu năng và video.** Editor batch Direct3D 11, Intel Iris Xe, RenderTexture 1600×900. Màn 7 có P95 5,09 ms trên 1.593 frame, Màn 8 có P95 2,78 ms trên 5.525 frame. Bộ nhớ Unity cấp phát tối đa của hai chặng lần lượt là 396,1 và 402,2 MiB. Lượt đo có chụp ảnh và có frame dài nhất 1.715,53 ms ở Màn 7, 323,11 ms ở Màn 8. Cần lượt đo riêng để quy nguyên nhân các frame dài. FPS bản phát hành, hiệu năng trên máy đích, cảm nhận nhịp độ khi chơi tay và đồng bộ âm thanh còn chờ kiểm.
- **Màn 7–8 trong Player build.** Build Settings hiện chỉ bật Mở đầu đến Màn 4. Màn 7–8 đã chạy trong Editor với chuyển scene thật; hai màn chưa được kiểm trong Windows Player.

## Scene, asset, lỗi và Git

- **Scene kiểm thử.** `Opening.unity`, `Chapter01.unity`, `Chapter02.unity`, `Chapter03.unity`, `Chapter04.unity`, `Chapter07.unity`, `Chapter08.unity`. Chúng nằm trong từng thư mục tương ứng tại `Game/Assets/FabricatedDawn/Chapters`.
- **Thay đổi lượt QA.** `Chapter07PlayVerification.cs` thêm lượt kiểm từ đầu Màn 7. `Chapter08PlayVerification.cs` nhận checkpoint thực, so sánh trạng thái đầy đủ, kiểm retry sau khi đặt neo, chọn đồ từ HUD, quyền bấm khi truy đuổi và các điều kiện từ chối Good. Sửa khoảng trống ở bài test cũ vốn chỉ chạy từ fixture ở mốc cuối Màn 7. Lượt này không phát hiện lỗi Critical hoặc Major cản tiến độ trên đường thử và không sửa runtime, scene, prefab, art hay thoại.
- **Asset cũ đã dùng.** Trong `Art/RushFour/` có `hidden-room.png`, `living-past.png`, `hall-past.png`, `hall-reverse-past.png`, `living.png`, `family-photo-obscured.png`. Trong `Art/AssetVault/` có icon bút chì, cassette, dao, bát nhỏ và phong bì dùng làm icon hồ sơ. Các bóng dùng `ShadowFigureElement` và chuyển động UI Toolkit. Còn thiếu asset diễn xuất nhân vật, hơi khói/sụp đổ bản cuối, đạo cụ cận cảnh và cue âm thanh đã duyệt.
- **Lỗi còn lại.** `UnityEditor.Search.SearchDatabase.GetDefaultSearchDatabase` báo `ArgumentOutOfRangeException` trong startup Play cả tuyến cũ và mới. Các lượt kiểm vẫn qua. Windows Player build có cảnh báo `CS0414` cho `chapterPreview`, một field đã có ở HEAD và chỉ được đọc trong Editor. Giới hạn art, audio và nội dung được ghi tại B–D.
- **Bảo toàn Git.** HEAD `69777c1` trên `man7-8`. Đối chiếu 44 file đang sửa hoặc mới ở đầu lượt, 42 file byte-for-byte giữ nguyên, chỉ hai script test trên thay đổi. Báo cáo này là file mới. `git diff --check` sạch. Toàn bộ thay đổi còn ở working tree, không commit, không merge. Lượt Unity dùng bản sao và checkpoint cách ly khỏi save đang chơi.
- **Trạng thái ngoài phạm vi QA.** Lần đối chiếu cuối thấy `.vsconfig`, `Packages/` và `ProjectSettings/` ở gốc repo chưa được theo dõi. Chúng nằm ngoài project Unity đang chạy ở `Game/` và được giữ nguyên. Git cũng cảnh báo xuống dòng ở `Game/ProjectSettings/ProjectAuditorSettings.asset`. Hash Git của nội dung tệp vẫn khớp HEAD.

Chạy lại trong Editor bằng **Tools → Fabricated Dawn → Game → Kiểm tra tích hợp Màn 7–8 và Good Ending**. JSON xuất vào thư mục checkpoint tạm và đường dẫn được in trong Unity Console.
