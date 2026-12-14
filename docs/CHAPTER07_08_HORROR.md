# Kinh dị phản ứng · Màn 7–8

## Kiểm kê trước triển khai

| Nguồn | Có sẵn | Cần phát triển hoặc xử lý |
| --- | --- | --- |
| Người vợ | `fd-067`, ảnh gia đình `fd-005`, ru xa/gần, giọng gọi giả, dép lê kéo, phản ứng với dao | Đặt bóng vào đúng vùng kính/khung cửa. Hạ tông ru cho đoạn nhiễu cassette, chia nhịp dép để có khoảng dừng. |
| Người chồng | Ảnh gia đình, `father-apparition.png`, ghế gỗ, hắt xì, ho khan và phản ứng với dao | Dáng vest khuất mặt từ sprite gốc và ngăn kéo hé đúng góc tủ. |
| Vong nhi | Tranh bút sáp `fd-006`, bát `fd-004`, dấu chân `fd-069`, tiếng chân, tiếng gọi mẹ, hơi nức trong bản khóc | Làm đoạn ho nhẹ từ âm gốc của bé. Dùng nét có sẵn của tranh để lộ dần. |
| Môi trường | Nền phòng đã khóa, quạt `quat_dien_loop`, điện ù `den_tuyp_u_loop`, đèn chập, lư hương `fd-050` | Tách lớp nền không gian, làm lớp côn trùng, xe xa và hơi thở từ tư liệu âm đã có. Biến thể nhang tàn và ngăn hé dùng lớp PNG riêng. |
| Cassette | Nhiễu và máy chạy, bản chép hiện hành, cue ru/ghế trong ZIP | Bản ZIP không có lời thu của người chồng cho cảnh này. Giữ lời ở bản chép và đặt lớp nhiễu/ru ở đoạn phát lại sau khi đóng đọc. |

## Quy ước triển khai

- Hồ sơ horror chỉ được gắn với manifest của Màn 7–8. Bối cảnh là nhà khép kín và phòng thờ đã vỡ. Mốc preview ghi đúng bối cảnh này, đồng thời giữ giá trị tin tưởng, thái độ và vật hộ thân thực có trong checkpoint.
- Tín hiệu bắt đầu ở thao tác hoặc tiến trình xác định. Trình tự có độ trễ bên trong một sự kiện, quãng báo trước và khoảng thở. Các khoảng này không tự sinh sự kiện mới trong lúc đọc.
- Các cue phụ dùng khoảng cách 45 giây và chỉ được xét lại khi có tương tác hay quay lại đúng phòng. Các tín hiệu cốt truyện và đuổi bắt có nhịp riêng. Cờ một lần dùng bộ sự kiện của checkpoint.
- Chọn một hiệu ứng giao diện. Sổ có một dòng chữ thoáng qua. Trang quan sát ngoài lề chỉ đọc các ghi nhận thực có về phản chiếu, số người và tiếng chó. Trang này không mở nhánh ending.
- Nhánh Good giữ ba neo và nguồn chứng cứ hiện có, thêm kiểm tra bé có bị hại nghiêm trọng. Bad là lựa chọn đánh đổi tại phòng đối diện theo GDD 5.9.3, với kết quả có người bị giữ lại. Thất bại khi chạy trốn chỉ hiện Retry.

## Asset nhập vào Unity

- `Chapter07/HorrorAudio` có 13 WAV từ gói đã cung cấp và sáu WAV xử lý lại. `dep-lua-nhip` giữ ba nhịp dép cách nhau, `ru-lech-cassette` hạ cao độ và pha tiếng nhiễu băng, `ho-nhe-cua-be` dùng hơi nức từ bản khóc. Ba lớp còn lại là `con-trung-xa`, `xe-ngo-xa` và `hoi-tho-xa`, xử lý từ quạt, điện ù và nhiễu. Tiếng ru xa, tiếng ghế kéo ngoài băng và tiếng vong lùi khi thấy dao được lấy lại từ thư mục âm Màn 7 đã có.
- `Chapter07/HorrorArtwork` có ba lớp PNG alpha đặt trên các nền phòng đang dùng. Tư thế người chồng phát triển từ `father-apparition.png`; ngăn hé dùng góc tủ của nền gian bàn giấy; đồ gốm giữ hình và hoa văn của sprite lư hương `fd-050`. Vợ, ảnh gia đình, tranh nét sáp và dấu chân giữ art vault gốc. Phần đổi vị trí ghế trong ký ức là chi tiết dàn dựng cho câu đối chiếu, không đổi thứ tự sự kiện.
- Cassette hiện có bản chép tiếng Việt và lớp âm phản ứng. Gói âm thanh chưa có lời thu của người chồng dùng cho đoạn này.

<details>
<summary>Prompt và đường dẫn ảnh nguồn</summary>

Ảnh được tạo trong `C:/Users/ADMIN/.codex/generated_images/01a27015-54ff-7e43-9716-9f47fb8af8ff/` rồi nhập vào Unity với metadata sprite.

`father-vest.png` · `exec-0e8e6b82-3ff1-4dc9-ad89-0bb1d60c029b.png`

> Make a single transparent sprite layer for the same man in the provided Fabricated Dawn apparition artwork. Preserve his short hair silhouette, adult Vietnamese build, backward-leaning three-quarter pose and sketched, paper-grain matte gouache. Dress him in a faded charcoal 2004 suit jacket over muted shirt and trousers as an unsettling variation of that same apparition. His features should be completely lost in a very dark painted shadow, with no eyes or smile visible. The feet and whole body are visible. Thin broken outlines, desaturated moss and umber, naturally faded edges. True alpha all around, no setting, glass, mirror, blood, text or extra figures. To be composed inside a narrow doorway in the unchanged existing game background.

`drawer-ajar.png` · `exec-a2a814cd-7771-44b8-9c2b-e0a6da87146b.png`

> For a 2D hand-painted Unity scene, create only a small drawer insert as an isolated transparent PNG. It is the second shallow wooden drawer under the shelf of the wardrobe in the reference room. Look at the reference's same eye-level fixed camera. It is a matching brown teak drawer pulled just 3 centimeters toward the viewer, aged dull brass recessed pull, one thin darker opening behind the lip, subtle hand-painted brush and paper grain. Front almost square to camera, see a narrow strip of top. Compact wide horizontal cutout, suitable to composite into the existing 125 px-wide open bay; no wardrobe, separate trim, wall, handles elsewhere, people, papers or room. True alpha around the drawer.

`broken-incense.png` · `exec-4717d9b8-5e35-44a8-92b6-deae4ffb0a44.png`

> Edit this exact Vietnamese blue-and-beige ceramic censer for a hand-painted point-and-click game. Preserve the three feet, size, shape, motif, rim, direction of lighting, palette and camera. Only inside the ash, replace the upright stick with two spent snapped incense stems, one snapped red stem leaning over the rim and one shorter tilted stump in the ash, no ember, no smoke. Add no other object. True transparent PNG outside the censer, matching sprite placement to the original.

</details>

## Sự kiện và bằng chứng Play

**Play xuyên màn** ghi nhận cờ trong đường chơi Màn 7 → Màn 8. **Play riêng** dùng scene Unity và trạng thái cách ly để phát cue, kiểm caption, sprite nếu có và `AudioSource` nếu có clip. Riêng bốn cue cảnh báo chia sẻ cơ chế phát ru và dép của encounter. Hai tiếng này được kiểm lại khi cờ cảnh báo ở sảnh đã được dùng.

| Event ID | Vong | Điều kiện | Kênh giác quan | Asset | Đã chạy |
| --- | --- | --- | --- | --- | --- |
| `H7_FEVER_CHILD` | Nhi | Đóng sổ bệnh sau khi xem ô ngày bị đồ lại | Quạt tắt, tiếng ho, lộ nét sáp | `ho-nhe-cua-be`, tranh `fd-006` | Play xuyên màn |
| `H7_WRAPPER_QUIET` | Nhi | Đóng phần kiểm tra nhãn vỉ thuốc | Côn trùng im, tiếng cọ sáp | `vong_nhi_ve_but_sap` | Play riêng |
| `H7_ARCHIVE_DRAWER` | Chồng | Mở khóa ngăn hồ sơ bằng chìa đã đối chiếu | Đèn đổi, ho khan, ngăn dưới hé để tới cassette | `den_tuyp_chap_chon`, `vong_nam_ho_khan`, `drawer-ajar.png` | Play xuyên màn |
| `H7_WRONG_INFERENCE` | Vợ | Đóng bảng suy luận sau khi trả lời sai, trước lúc suy luận đúng | Dép kéo qua cửa và lời hướng xem lại cột tiếp nhận | `dep-lua-nhip` | Play riêng |
| `H7_FEVER_VERDICT` | Vợ | Nộp kết luận đúng với trích dẫn y tế | Ngắt điện ù, cắt sang nhang gãy | `broken-incense.png`, nền phòng thờ gốc | Play xuyên màn |
| `H7_RETURN_PHOTO` | Vợ | Quay lại phòng khách sau kết luận đúng | Ru sau kính, bóng trong kính, ảnh được chuyển từ chỗ cũ | `vong_vo_tieng_ru_xa`, `fd-067`, `fd-005` | Play riêng |
| `H7_TAPE_CROSSTALK` | Vợ, chồng | Khép bản chép sau khi sửa và phát băng | Ru lệch trong băng, chân ghế kéo sau khi băng dừng | `ru-lech-cassette`, `vong_nam_ghe_tu_dich_chuyen` | Play xuyên màn |
| `H7_LETTER_WARP` | Chồng | Đóng đoạn thư đề cập mẹ ruột và ngoại tình | Hắt xì, bóng vest lùi khỏi mép cửa | `vong_nam_hat_xi`, `father-vest.png` | Play xuyên màn |
| `H7_WALL_FOLDS` | Chồng | Qua cửa phòng hồ sơ lần đầu sau khi đọc thư | Ho khan, cửa trả về cùng phòng trong đúng một lượt | `vong_nam_ho_khan`, nền phòng hồ sơ gốc | Play xuyên màn |
| `H7_TIMELINE_MEMORY` | Gia đình | Xếp đúng các mốc của hai cái chết trong chuỗi ba cái chết | Khung ký ức méo, vị trí ghế lệch lời kể, thứ tự giữ nguyên | Nền phòng kín gốc, lớp ánh sáng | Play xuyên màn |
| `H7_KNIFE_RECOIL` | Chồng, vợ | Nhặt Con dao Ký ức sau khi mở chốt | Ru ngắt, vong nam lùi, mở thao tác luyện dao | `vong_vo_tieng_ru_gan`, `vong_nam_lui_lai_khi_thay_dao`, `father-vest.png` | Play xuyên màn |
| `H7_DAO_LESSON` | Chồng | Chọn dao và thử tại lối bị che | Âm lùi và cửa hết bị che | `vong_nam_lui_lai_khi_thay_dao` | Play xuyên màn |
| `H7_WIFE_MEMORY` | Vợ | Khép ký ức liên hệ người vợ với dao | Dép tắt, bóng và ánh sáng tắt dần | `dep-lua-nhip`, `fd-067` | Play xuyên màn |
| `H7_THRESHOLD` | Vợ | Rời khu án mạng ra ngưỡng cửa nâu | Ru xa, dép dừng, đèn xuống, bóng hiện sau khoảng 3,6 giây | Ru xa/gần, `dep-lua-nhip`, `fd-067` | Play xuyên màn |
| `H7_THRESHOLD_DAO` | Vợ | Dùng đúng dao tại cửa nâu | Ru nghẹn, mở đường sang M8 | `vong_vo_khung_lai_khi_thay_dao` | Play xuyên màn |
| `H7_JOURNAL_HAND` | Nhi | Lần đầu mở sổ sau khi đã thấy nét vẽ thay đổi | Một dòng chữ ngoài lề | Font sổ và style chữ viết riêng | Play xuyên màn |
| `H8_LOOP_HUSBAND` | Chồng | Bước sang đầu bên kia của hành lang lặp | Hắt xì, bóng vest lùi về nẹp cửa | `vong_nam_hat_xi`, `father-vest.png` | Play xuyên màn |
| `H8_UNMASK_HUSBAND` | Chồng | Đối chiếu hai dấu mốc và giơ dao | Dáng vest lùi, nẹp cửa hết lệch | `vong_nam_lui_lai_khi_thay_dao`, nền hành lang gốc | Play xuyên màn |
| `H8_CALL_AT_FOYER` | Vợ | Lần đầu tới sảnh khi qua khoảng nghỉ của cue khám phá | Giọng gọi giả và bóng sau kính | `vong_vo_gia_giong_goi_oi`, `fd-067` | Play riêng |
| `H8_WARNING_FOYER` | Vợ | Tầm phát hiện ở sảnh sau hành động của người chơi | Ru, dép kéo, đèn mờ và đếm ngược | `vong_vo_tieng_ru_xa`, `dep-lua-nhip`, lớp sáng và đếm ngược | Play xuyên màn |
| `H8_WARNING_PHOTO_ROOM` | Vợ | Tầm phát hiện ở phòng ảnh | Ru, dép kéo, đèn mờ và đếm ngược | Cùng bộ âm và hình báo trước ở sảnh | Play xuyên màn |
| `H8_WARNING_CHILD_ROOM` | Vợ | Tầm phát hiện ở phòng trẻ, khi bé chưa đánh lạc hướng | Ru, dép kéo, đèn mờ và đếm ngược | Cùng bộ âm và hình báo trước ở sảnh | Play riêng |
| `H8_WARNING_STUDY` | Vợ | Tầm phát hiện ở phòng giấy tờ | Ru, dép kéo, đèn mờ và đếm ngược | Cùng bộ âm và hình báo trước ở sảnh | Play riêng |
| `H8_PHOTO_PURSUIT` | Vợ | Hết 4 giây báo trước ở phòng ảnh khi Nam còn lộ | Ru sát cửa và bóng áp sát. Jumpscare duy nhất | `vong_vo_tieng_ru_gan`, `fd-067` | Play xuyên màn |
| `H8_DAO_RESPITE` | Vợ | Chọn dao ở ngưỡng cửa khi bà đang áp sát | Dép dừng, bà khựng, hiện giờ khoảng thở | `vong_vo_khung_lai_khi_thay_dao`, đồng hồ HUD | Play xuyên màn |
| `H8_CHILD_DECOY` | Nhi | Tin tưởng đủ, đã xem dấu ở bát và mẹ tới gần | Bước chân và tiếng gọi đổi hướng mẹ; dấu chân hiện trên gạch | `vong_nhi_buoc_chan_chay`, `vong_nhi_goi_me`, `fd-069` | Play riêng |
| `H8_CHARM_USED` | Căn nhà | Dùng vật hộ thân thực có hoặc bị bắt khi còn một lượt cứu | Vật nguội đi, thông báo tiêu hao | `vat_ho_than_kich_hoat`, `M1_AMULET` | Play riêng |
| `H8_FACING` | Vợ | Qua chốt sau ba neo và vào phòng đối diện | Nền im, đổi sang ánh vàng hoặc lạnh theo trạng thái bé | Lớp sáng trên nền gốc | Play xuyên màn |

### 1–4. Tính nhân quả, kênh riêng và báo trước

- Các cờ trong bảng xuất phát từ chứng cứ, suy luận, cửa hoặc chuyển trạng thái encounter. Bộ kiểm thử luật gửi cả tín hiệu khớp và sai, rồi lưu và tải lại sự kiện đã hoàn tất. Không có bộ sinh sự kiện ngẫu nhiên. Khoảng nghỉ 45 giây chặn các cue khám phá phụ từ cue thăm dò gần nhất; cue bắt buộc báo đường, giải đố và cue truy đuổi theo nhịp riêng. Các phản hồi bảo vệ đường tiến không phải chờ 45 giây.
- Vợ dùng tiếng ru, dép kéo, giọng giả và bóng trong kính hoặc cửa. Chồng dùng hắt xì, ho, ghế kéo, vest và ma che mắt. Tiếng ho ở sổ bệnh lấy từ âm gốc của bé và đi cùng nét sáp; bé chỉ chỉ đường hoặc dẫn lệ quỷ lệch hướng. Cassette và lúc cầm dao trộn hai kênh để báo hai vong ở gần nhau. Nhịp đèn và không khí là phản ứng môi trường.
- M7 có 0 jumpscare. Cửa nâu có ru gần dần, dép ngừng, đèn xuống và bóng ở ngưỡng trước khi khóa đường. M8 có 1 jumpscare ở phòng ảnh, chỉ sau cảnh báo 4 giây. Sảnh, phòng ảnh, phòng trẻ và phòng giấy tờ đều có tín hiệu trước khi bị thấy. Ru, dép, đèn và đồng hồ vẫn báo khi chu kỳ truy đuổi lặp; cú hù và cue dàn cảnh từng phòng dùng một lần theo checkpoint.

### 5–7. Đọc, Retry và chơi tắt tiếng

- Trình xem vật chứng và bảng suy luận giữ chữ trên màn hình. Cue chờ người chơi đóng. Trace riêng còn mở sổ trong quãng thở, xác nhận đồng hồ đứng và không hiện caption kinh dị đè lên sổ.
- Lượt Play dùng save tạm trước hai cuộc đuổi. Tải lại sau nhánh lùi M7, lúc bị bắt ở sảnh và khi đã đặt neo ảnh M8 so sánh snapshot, gồm cờ, dread, tuyến đuổi, túi đồ và câu đố. Trong nhánh bị bắt, `ending` giữ nguyên; lựa chọn đánh đổi có màn xác nhận riêng. Fixture kiểm tiếp checkpoint đang báo trước, vật hộ thân chỉ cứu một lần và trust/thái độ được giữ qua save/load.
- Lượt xuyên màn đặt âm lượng chung về 0 và bật giảm nhấp nháy. Vẫn đối chiếu được hồ sơ, tìm lối lặp, giải đủ ba neo và kích hoạt Good. Khung đọc giữ bản chép cassette, cảnh báo có chữ, đèn mờ và đồng hồ. Ở lượt riêng bật âm, Unity chạy lại cả tiếng ru lẫn dép khi cảnh báo lặp trong **4,00 giây**; khoảng thở sau giơ dao chạy **27,99 giây** thời gian chơi. Mức thù địch **20 giây** kiểm bằng state fixture.

### 8. Phạm vi

- Unity 6000.6.6f1 ghi **24/24** kiểm tra tích hợp M7 → M8 → Good, **27/27** cue phát riêng cộng hai kiểm tra thời gian, **30/30** kiểm tra hồ sơ, **11/11** kiểm tra Play Opening–M4, **7/7** kiểm tra cấu trúc, **42/42** kiểm tra gameplay cũ và **4/4** kiểm tra art. Lượt tích hợp cuối ghi cảnh báo tắt tiếng **4,28 giây**.
- Good chỉ hiện khi có ba điểm neo, hồ sơ đã đối chiếu và kết luận về cơn sốt, sự đồng lõa và trình tự tử vong, đồng thời bé không bị hại nghiêm trọng. Lượt Play tháo từng nhóm điều kiện để xác nhận lựa chọn bị khoá. Khi đủ điều kiện, người chơi xác nhận mới chạy lần lượt cảnh hai mẹ con vào khói, sụp đổ, tỉnh lại và hậu truyện.
- Tính nghe rõ từng lớp âm trên loa/tai nghe, mức độ gây sợ với người chơi mới và pacing 15–25/10–15 phút cần buổi chơi thực. Các lượt Play tự động xác nhận đường đi và nhịp được ghi trong log Unity. Chưa đóng gói build phát hành cho hai scene thử.
