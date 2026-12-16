# Art Bible · FABRICATED DAWN

Hà Nội năm 2004. Tranh gouache hoặc sơn dầu bán 2D với camera tĩnh ngang tầm mắt. Giữ góc nhìn ngay tầm người, chiều sâu từ các mặt phẳng kiến trúc, nét cọ mềm và hạt vải nhỏ. [Ảnh phòng ngủ tham chiếu](art-reference/style-reference.png) vẫn là nguồn về kết cấu, chất liệu gỗ, tường và gạch. Quy tắc ánh sáng và dàn đồ dưới đây áp dụng cho vòng sửa mới.

## Mặt bằng và kết cấu

| Không gian tầng 2 | PRESENT | PAST |
| --- | --- | --- |
| Phòng ngủ 1, cửa xanh | Phòng MC, giường tầng | Phòng bé |
| Phòng ngủ 2, cửa gỗ cạnh WC | Phòng sinh viên thứ hai, hai chỗ ngủ | Phòng ngủ kiêm chỗ làm việc của vợ chồng, cùng hiện trường và cảnh ký ức |
| WC | WC | Cùng công năng, nội thất cũ của gia đình |
| Phòng thờ | Phòng thờ | Cùng công năng, nội thất cũ của gia đình |

Giữ vị trí camera, điểm tụ, thước ảnh, tường, sàn, trần, gờ, cửa ra vào và cửa sổ đã có, tay nắm, hướng mở, tủ cố định, công tắc và ống dây. Một mặt hành lang vẫn có cửa gỗ phòng 2 bên trái WC và đầu cầu thang. Mặt ngược có cửa phòng thờ bên trái cửa xanh phòng 1. Tầng 1 theo các lối đi đang có.

Mỗi bản PAST đi từ chính ảnh PRESENT của cùng góc quay. Khóa mép tường, ngưỡng, khuôn cửa, mặt ngoài tủ cố định và công tắc bằng mặt nạ. Đo chênh tọa độ trên ảnh chồng trước và sau, kiểm toàn bộ đường biên và những chỗ tủ/cửa bị đồ nội thất che. Chi tiết bẩn có thể đổi độ sáng của cạnh, còn vị trí của cạnh phải khớp. Không vẽ thêm cửa sổ vào khung khi cảnh gốc không có cửa sổ nhìn thấy. Nếu cần, diễn tả khe sáng phát từ cửa sổ ngoài khuôn hình hoặc hành lang đã có.

Giữ kích thước PNG theo từng nguồn. Hai nền chính phòng 1 và 2 dùng `1672 × 941`. Các biến thể M1 giữ kích thước gốc của từng file. Hotspot dùng phần trăm khung hình. So vị trí hình, bóng và vùng bấm riêng. Phối cảnh đúng trước, vùng bấm dễ dùng sau. Không đổi script, văn bản, audio, ID, thời điểm tương tác hoặc cấu trúc nhà trong vòng sửa art.

## Ánh sáng và màu sắc

| Chất liệu | PRESENT | PAST |
| --- | --- | --- |
| Bóng sâu | Xanh lạnh, xám rêu sẫm | Xanh đen hoặc xám gần đen |
| Tường | Rêu đục, ố nước và lớp sơn cũ | Rêu xám, mốc đen, vữa tróc, vệt nước |
| Gỗ | Nâu trầm, cạnh sáng theo nguồn đèn thật | Nâu gỉ xỉn, bụi xám, cong vênh |
| Vùng sáng | Một vũng đèn vàng yếu, phần còn lại xanh tối | Ánh xám xanh yếu và lệch từ khe cửa sổ hoặc hành lang |
| Hiện trường | Mảng sơn sửa lệch màu | Máu khô nâu đen trầm trong riêng phòng 2, làm việc như sắc độ vật liệu |

PAST tắt toàn bộ đèn điện. Ánh vàng chỉ xuất hiện rất cục bộ từ nến hoặc nhang nhỏ ở phòng thờ. Không có ánh vàng bên trong hai phòng ngủ. Hành lang qua cửa phải tối sâu. Tách rõ một dải sáng lệch khỏi phần nền gần đen. Bóng đổ dài theo nguồn duy nhất. Để các điểm tương tác đọc được qua cạnh sáng lạnh mỏng và tương phản cục bộ. Tránh phủ màu tối đều, tăng bão hòa, thêm nguồn sáng phụ, dùng đen phẳng hoặc làm cả phòng sáng vì một món đồ.

PRESENT vẫn có người ở. Vũng sáng của đèn bàn hoặc đèn tuýp nhỏ, phần xa chìm trong xanh lạnh. Gầm giường tầng và lối ra sâu tối. Dùng sơn sửa vá, tường nứt và vệt ẩm để gợi cảm giác căn nhà có lịch sử. Không vẽ vong, vật lạ rõ ràng hoặc vết máu.

PRESENT NIGHT dùng cùng nền PRESENT, cùng đồ sinh hoạt và kiến trúc. Renderer áp dụng lớp tối Night và giữ nguồn đèn cục bộ có sẵn trong nền. PAST dùng nền riêng đã thay vật dụng, chất liệu và dấu ẩm của ký ức.

### Cách đo tối và khả năng nhìn

- Quy ước gần đen của bản thử là `Y′ ≤ 32/255` với `Y′ = 0.2126 R′ + 0.7152 G′ + 0.0722 B′`, từ màu sRGB 8 bit. Tính trên toàn bộ vùng hình cảnh, loại HUD và viền màn hình. Báo riêng nền xuất và khung render Unity sau lớp PAST, lấy bản trong game làm kết quả cần duyệt. Tỷ lệ trong game phải ít nhất 55%.
- Kiểm ảnh xám ở kích thước đầy đủ và thu nhỏ. Trong ba giây, phải định vị được cửa ra và các silhouette bắt buộc của lượt chơi tương ứng. Kiểm thêm sổ và bút chì sau khi mở hộp, cả trạng thái đóng và mở của sprite hộp. Không dùng màu duy nhất để phân biệt vật.
- Giữ nguyên lớp PAST hiện tại trong `CaseFileAdventureUI.Art.cs`. Ghi phần trăm thay đổi và vật nào mất tương phản sau lớp phủ. Không sửa code trong vòng art.
- Mỗi bản có bảng đếm riêng. Một dấu hiệu cần nhìn ra trên ảnh, cùng một vết ẩm không tính thành ba mục. Một cụm là nhóm đồ cùng công dụng, ví dụ cụm thuốc bên giường. Đếm tối thiểu 6 dấu hiệu bỏ hoang thực tế và tối đa 3 cụm đồ có chủ ý.

## PAST · quy tắc bỏ hoang

Ưu tiên tường còn nguyên mảng. Tạo cảm giác cũ vừa phải bằng mốc tụ ở chân tường và góc khuất, vệt ẩm có hướng, bụi mỏng, gỗ mất bóng, kim loại xỉn và gạch mòn. Chỉ dùng giấy rách hoặc bong sơn nổi bật khi chi tiết đó đã có lý do riêng trong cảnh. Giữ các bề mặt quanh vật tương tác đủ trống để người chơi đọc được hình.

Dùng ít nhất sáu dấu hiệu có hướng và trọng lực. Bụi xám bám dày trên mặt ngang, mạng nhện nối các góc hoặc chân đồ, mốc đen ở chân tường và góc trần, vệt nước dọc, sơn phồng tróc lộ vữa, gỗ cong nứt và vải mục rách. Dùng kính bẩn/nứt, lá khô hoặc côn trùng chết chỉ khi vị trí cửa sổ hiện có cho phép. Vật liệu cũ cả ở vùng đón sáng, không trông vừa lau.

Bố cục bất đối xứng. Chừa một khoảng tối sâu sát mép, đọc được khe cửa nhưng không đọc hết phía sau, một vật lệch nhẹ với lý do vật lý. Mỗi phòng có hai hoặc ba cụm đồ gắn với người từng ở. Bóng đỏ, bát nhỏ của sự kiện, dấu tay và bóng người không nằm trong nền. Chừa vị trí và phối cảnh cho sprite tương ứng. Không tự thêm lệnh xuất hiện vật phẩm hoặc tạo hiệu ứng kinh dị bằng code.

## Cặp phòng 1

**PRESENT.** Giữ giường tầng, đồ của hai sinh viên theo bốn trạng thái tủ và sách. Gỗ, giường và tủ còn sử dụng được. Vệt sáng bàn nhỏ hơn bản đầu. Có mốc trần, sơn sửa, cánh tủ hơi lệch, khoảng tối sâu dưới giường và hành lang tối quanh cửa xanh.

**PAST.** Giường gỗ trẻ em có thành chắn, đầu nệm lõm, chăn xô, ga loang nâu cũ và màn muỗi rách. Ghế đẩu kê sát giường đỡ chén sứ sắc thuốc mẻ và cặn khô, thìa, gói giấy thuốc nhàu và khăn khô trên thành. Giữ một món đồ chơi mềm độc lập dựa chân giường, hướng ra cửa. Có thể chừa bàn nhỏ phủ vải ố ở vị trí cũ để đặt sổ và bút chì khi cần. Không còn bàn học đầy đồ, thảm hoa đẹp, sách sinh viên hay đồ chơi rải sàn. Tranh thấp và nhỏ, vẽ trực tiếp lên tường. Ba người que nét đã phai, hình bé giữa bị gạch bằng nét đen, chỉ lộ một phần dưới chỗ sơn và mốc. Tủ cùng vị trí, hé khe tối thấy vạt váy.

**Hộp sơn hoa.** Dùng lại dáng và hoa văn gốc. Vẽ lại hai sprite đóng/mở từ góc mắt thấp hơn nóc tủ, ưu tiên công sức vào mặt trước và cạnh nhìn lên, giấu bớt dưới vải mục nhưng thấy điểm chạm và bóng dài trên tường. Giữ điểm tựa trên mép. Nếu góc này vẫn trông lép hoặc lơ lửng, nộp hai đề xuất gầm giường hoặc khoang dưới tủ cùng trích dòng nhiệm vụ đang nói “trên tủ” để nhóm duyệt. Không tự đổi lời hoặc địa điểm.

**Ba bản PAST để duyệt.** A nhấn dải sáng lạnh cắt qua ghế thuốc, cửa tối sâu. B để viền sáng từ mép cửa rơi lên hộp và đường sàn, cụm thuốc chỉ đủ thấy. C ưu tiên ánh xiên thấp lên bức vẽ và thành giường. Cả ba dùng cùng kiến trúc, đồ, gameplay và số cụm. Mục đích là so khả năng đọc và cảm giác vào phòng, không thêm biến thể sự kiện.

## Cặp phòng 2

**PRESENT.** Hai chỗ ngủ giữ theo cùng quy ước của nhà, bàn và tủ thấp đúng footprint hiện tại. Đèn yếu trong một vũng nhỏ, góc buồng và hành lang xanh tối. Cùng tọa độ với vết tường PAST có một mảng sơn lệch tông. Mọi bề mặt không có máu.

**PAST.** Phòng ngủ kiêm nơi làm việc của vợ chồng, chỉ nơi này có máu khô. Tủ thấp cố định và bàn giấy giữ được mặt kê chứng cứ. Tường có mảng vết ngang vai–đầu người cỡ khoảng một mét, hướng lệch nhất quán, giọt đuôi nhọn và vài vệt chảy bên dưới. Chèn mảng sơn đè đã phồng và tróc, dấu chà sáng bạc, một quầng nâu quanh vết sẫm. Sàn gạch bông có mạch vữa thấm đen, một đường kéo về phía cửa và vài viên bị tẩy bạc màu. Vết dừng bên trong ngưỡng. Nệm trần bị loang tối và còn một gối. Ghế đã dựng lệch, ngăn hé, tranh Hồ Gươm nghiêng kính nứt có vệt nhỏ. Giấy niêm phong rách nửa dấu nằm ngay khung cửa về phía trong. Cụm thờ nhỏ trong góc dùng bát hương mẻ, nhang tàn, hoa khô và tro vàng mã, không phát ánh. Vẽ gợi tả, không người, xác, vũ khí hay máu tươi.

**Ba bản PAST để duyệt.** A hướng khe sáng vào mảng tường bị sơn đè và vệt chà. B đặt dải xám lên mạch gạch và mép giấy niêm phong, bức tường đọc qua tương phản thấp. C dùng ánh lướt từ mép khung qua nệm và cạnh bàn, mảng máu vẫn nằm cùng vị trí. Cả ba giữ tọa độ hiện trường và kết cấu.

## Tích hợp và duyệt

1. Đối chiếu tài sản đã có, vẽ lại những sprite không còn bám đúng phối cảnh, rồi ghép vào Unity theo GUID và hotspot hiện hữu. Giữ vật phẩm tương tác và mốc xuất hiện sổ, bút chì, reveal tranh và trạng thái nắp hộp. Cất âm thanh, thoại và các cuộc gặp ngoài phạm vi sửa.
2. Với mỗi phương án PAST, lưu hình scene, ảnh xám, tỷ lệ pixel gần đen, sáu dấu hiệu bỏ hoang, cụm đồ, ảnh chồng kiến trúc và checklist tự chấm. Ảnh chồng rà riêng ngưỡng cửa, tủ, mép sàn, khuôn tường và công tắc. Với phòng 2 kiểm đủ hướng bắn, vệt chảy, thấm, dấu chà/sơn và vệt sàn. Với phòng 1 kiểm đúng góc nhìn, bụi và bóng của hộp.
3. Tích hợp một đề xuất tốt nhất của mỗi phòng để chụp Play Mode cạnh PRESENT. Nộp cả ba phương án mỗi phòng cùng lý do chọn, trong khi chờ người dùng duyệt. Phòng 2 PRESENT hiện chỉ có thể kiểm góc nhìn qua preview art, vì campaign chưa có lối vào trạng thái đó. Không tự thêm lối.
4. Chạy SceneArtVerification và các kiểm tra vùng bấm trên bản sao cách ly. Chỉ một tiến trình Unity batchmode mỗi lượt. Nộp ảnh, commit riêng theo nhóm và dừng trước khi triển khai phòng khác.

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
| M8 | `M8_BEDROOM_1_PAST`, `M8_BEDROOM_2_PHOTO_PAST` | Phòng bé dùng lại nền M7. Góc ảnh dùng nền phòng 2 |

Dữ liệu M2 và generator M6 không có scene phòng ngủ để đổi. Phòng 2 PRESENT hiện chưa có scene riêng. `M8_STUDY` dùng nền phòng khách PAST và có điểm neo riêng. Giữ ID đó đến khi xác định lớp không gian M8 của điểm neo.

## Bốn sinh viên

Nam dùng mẫu 2 trong ZIP. Giữ kính chữ nhật, tóc rẽ và sơ mi ngà tay ngắn với quần tối ống thẳng. Bia dùng mẫu 4, đeo kính tròn, mặc áo polo sọc rêu–kem và đứng thấp hơn nhóm. Băng dùng mẫu 3, dáng gầy, vai hẹp và da sáng với áo thun cổ tròn cùng cardigan xanh xám. Bảo dùng ảnh mang tên “Nhân vật chính”, giữ tóc mái và gile len chàm với áo thun ngà.

Trang phục bám phom sinh viên Việt Nam đầu những năm 2000 trong ảnh tham chiếu. Bốn sprite dựng toàn thân bằng chất vẽ tay dịu, giữ gấu quần và giày dép giản dị. Nam là góc nhìn của người chơi. Bia, Băng và Bảo dùng sprite cùng bộ khi hiện ở Màn 1–2. Khi đặt vào cảnh, căn chiều cao theo mặt sàn và vị trí camera. Bóng tiếp xúc và vùng bấm bám theo sprite.

## Ma Việt trong không gian PAST (Nguyên tắc Uncanny — thay thế quy tắc cũ)

> **Rút lại hai quy tắc cũ:** "bóng chạm sàn" và "đúng tỷ lệ người" cho vong — chúng làm vong trông như người sống đứng làm mẫu.

**Câu thử 1 giây:** Nhìn vào cảnh trong **1 giây**; nếu người xem nghĩ *"một người đang đứng / đang tựa"* thì **HỎNG** — phải thấy *"có gì đó sai"*.

1. **NHÒE/MỜ CÓ CHỦ Ý:** Vong có độ phân giải hiệu dụng thấp hơn nền (≈50%), Gaussian blur nhẹ (2–4 px ở 1080p), cạnh tan vào bóng tối, double exposure (bản chồng thứ hai lệch 6–12 px, độ đục 20–30%), hạt phim nặng hơn nền. Nhìn như ảnh chụp phơi sáng dài / ảnh hỏng.
2. **GIẢI PHẪU SAI NHẸ:** Người lớn cao hơn chuẩn ~15–20%; cổ dài; đầu nghiêng 60–90° so với trục vai; cánh tay dài chạm gối; bàn tay dài; vai không đối xứng. Sai đủ để thấy "không đúng", không đến mức quái vật.
3. **KHÔNG TIẾP XÚC THẬT:** Từ đầu gối trở xuống tan vào sương/bóng tối; KHÔNG bóng chạm sàn (hoặc bóng đổ sai hướng, hoặc không có bóng).
4. **BỊ CHE BẰNG MÔI TRƯỜNG:** Thấy qua khe cửa, sau khung ảnh, sau tấm vải/màn muỗi, trong góc tối. KHÔNG vong nào hiện đủ toàn thân ở độ nét cao.
5. **CHÌM, KHÔNG SÁNG:** Vong luôn tối hơn hoặc bằng nền xung quanh. Quần áo không có nếp rõ, là khối xám nhòe. Chỉ MỘT bộ phận được rõ hơn (bàn tay hoặc một mắt).
6. **MẶT VÀ TẠO HÌNH VIỆT:** Mặt không bao giờ rõ (che bằng tóc/bóng/vệt xóa). Người Việt: tóc đen thẳng. Cấm nét Tây, cấm photoreal, cấm tư thế model, cấm Sadako đứng sáng giữa khung.
7. **CHUYỂN ĐỘNG LÀ BẮT BUỘC:** Mọi lớp vong dùng `GhostPresentation` (rung nhẹ ±1–2 px, stutter 2–3 khung mỗi 4–8 giây, nhấp nháy độ đục 55–80%, trôi lệch double exposure; riêng vong nam PA-A có vai run và xoay đầu 3 khung khi dừng/rê chuột ≥3 giây; biến mất khi chuyển cảnh hoặc click vào vong; tôn trọng tùy chọn *Giảm nhấp nháy / rung*).

### Đặc tả từng vong & Ảnh gia đình

- **Vong mẹ:** Cao hơn người thật ~20%, cổ dài, đầu ngả hẳn 60–90° sang một vai, tóc đen thẳng dài chạm sàn thành khối đen liền che toàn bộ mặt, hai tay dài buông tới gối. Thân là khối xám nhạt nhòe (áo sơ mi cotton bạc màu không nếp rõ), vệt khô sẫm ở bụng chỉ gợi. Chân từ gối trở xuống tan vào sương/bóng. Chỉ bàn tay rõ hơn: trắng bệch, ngón dài, đặt lên mép cửa/khung ảnh; một tay kẹp chiếc áo cộc hoa nhí nhỏ của bé.
- **Vong nam:** Không dùng dáng tựa cửa/tựa tường. Mặc sơ mi dài tay + quần âu + thắt lưng (không gile/vest). Nhòe, double exposure, chân tan trong bóng. *Phương án A (ưu tiên):* quay mặt vào góc tường, vai run nhẹ; đầu xoay chậm một góc quá lớn ra phía sau về phía người chơi (3 khung), mặt là vùng nhòe như bị cọ/xóa. *Phương án B:* chỉ thấy qua khe cửa hé (một vai, một cánh tay dài buông thõng, vệt khô sẫm ở hông áo, chân tan trong bóng).
- **Vong nhi:** Nép sau mép cửa, nhòe hơn, hai tay hơi dài và gầy, chỉ thấy một mắt trũng và một bàn tay bám cạnh cửa rõ hơn, chân trần tan vào bóng; áo cộc hoa nhí, tóc đen hai chỏm lệch ướt dính trán.
- **Ảnh gia đình (H3):** Giữ khung và chất liệu của `family-photo-erased.png` (mặt người cha đã bị xóa); thêm vết hỏng chủ ý (xước/ố nặng) lên mặt người mẹ hoặc bé. Giữ đúng ba thành viên của gia đình trong ảnh.
