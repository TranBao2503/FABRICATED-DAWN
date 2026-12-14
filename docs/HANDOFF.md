# Bàn giao phát triển Fabricated Dawn

Cập nhật ngày **13/12/2026**, múi giờ Việt Nam. Đã điều chỉnh theo cấu trúc mới; xem [bản đồ thư mục](STRUCTURE.md) khi đọc bản này trong docs của repo. Dành cho tài khoản/agent tiếp tục dự án mà không cần đọc lại toàn bộ lịch sử chat hoặc toàn bộ code.

**Trạng thái chính:** bản chơi hiện tại là campaign `Chapters/Game.asset`, có mở đầu và Màn 1–6. Mục tiêu demo cuối cùng vẫn là **đủ 8 màn**, có Bad End và ending thường. Màn 7–8 chưa được triển khai thành luồng chơi hoàn chỉnh trong bản hiện tại. Việc gần nhất là sửa luồng nghe chuyện bị kẹt, các chi tiết art/hitbox, thống nhất ánh sáng hai tầng và cân màu nền phòng ngủ. Xem ART_DIRECTION.md; 19 PNG nền hiện tại được khóa bằng ART_LOCK.json.


## Đã ghép sound vào phần chơi — 13/12/2026

Mở đầu và Màn 1–4 đã nối sound UI, đồ vật, bước chân/cầu thang, quạt/phố và các hiện tượng có sẵn. Sound bank ở `Audio/Settings/CaseFileSounds.asset`; runtime gồm `CaseFileAdventureUI.Audio.cs`, `CaseFileSoundLibrary`, `CaseFileSoundRules` và `CaseFileAudioPlayer`. Tạm dừng → Âm thanh có ba mức âm lượng, lưu riêng qua PlayerPrefs. Ngày đầu không có tiếng ma; các cue dọa/chuyển không gian một lần dựa trên sự kiện hiện có, không đổi ID hoặc schema save. Xem [SOUND.md](SOUND.md) để tra cue/binding và cách kiểm tra.

Chỉ ghép âm thanh vào nội dung hiện tại, không thêm cốt truyện, art, thoại lồng tiếng hay sự kiện mới. Các bản `New` được chọn nhất quán cho mix đầu tiên; Original/Bundle vẫn giữ nguyên. **Có 8 màn; không tự chia thành 2 màn/chương.** Các tên `Chapter01–04` trong code/thư mục tương ứng Màn 1–4, không phải bốn chương cốt truyện. Bia/Băng/Bảo đã nhập vào Art/Characters và nối qua thư viện nhân vật; Nam vẫn là POV. Xem cập nhật nhân vật/POV bên dưới.

## Thư viện sound — 10/12/2026

Đã nhập **240 AudioClip riêng biệt** vào `Game/Assets/FabricatedDawn/Audio`: Ambience, UI, Items, Story, Spirits và một clip Unassigned. Giữ riêng Original/New; 22 bản vong khác trong ZIP ở Spirits/Bundle. 88 file ZIP trùng chính xác dùng chung asset; không nhân bản theo tên nguồn. `Audio/README.md`, `sound-manifest.json` và `sound-catalog.csv` ghi nguồn Drive, hash, phiên bản và đường dẫn. Unity 6000.6.6f1 đã tải đủ 240 clip, kiểm tra thời lượng, số kênh và sample rate.

Tại mốc nhập ngày 10/12 mới chỉ **thêm asset**; việc ghép vào gameplay đã thực hiện ở cập nhật 13/12 phía trên. Các PNG biểu cảm ở `references/characters/2026-12-06` vẫn là bản xem trước ngoài Unity. Việc chọn cue và phiên bản cho phần chơi hiện tại được ghi trong SOUND.md; không tự thêm sự kiện khi gắn âm thanh về sau. File gốc/ZIP và kiểm tra import lưu ở workspace chat `worklogs/2026-12-10-sound-import`; source Drive được ghi trong manifest để tải lại.

## Cập nhật tách chapter ngày 05/12/2026

**Nguồn phát triển hiện tại:** `Assets/FabricatedDawn/Chapters/Opening/Opening.asset` và `Chapter01/Chapter01.asset` đến `Chapter04/Chapter04.asset`. Mỗi phần có scene riêng trong cùng thư mục. Mở `Opening/Opening.unity` để chơi nối tiếp; menu **Tools → Fabricated Dawn → Game** để mở từng màn. Xem [CHAPTERS.md](CHAPTERS.md).

`Chapters/Game.asset` là manifest campaign; `Shared/GameSettings.asset` giữ thiết lập dùng chung. `AdventureChapterDefinition`, `AdventureCampaignDefinition` và `CaseFileAdventureUI.Chapters.cs` nối các dữ liệu/scene với runtime cũ. `CampaignVerification` và `CampaignPlayVerification` kiểm tra cấu trúc và chuyển scene. Trong Editor, mở riêng màn rồi Bắt đầu dùng checkpoint preview được tạo từ đúng luồng cũ; khi chơi nối tiếp, trạng thái hiện tại được truyền nguyên sang scene kế.

**RushFourSetup và các mô tả generator bên dưới là tham khảo lịch sử.** Không chạy chúng để ghi lại nội dung chapter đang sửa. Source demo gộp giữ ở Data/DemoFour để đối chiếu; scene cũ ở Development/LegacyScenes và không bật trong build. ID save vẫn giữ nguyên để đọc checkpoint cũ. Không có nội dung, art hay âm thanh mới trong lượt tách này. Đợt tách chapter và các sửa lỗi tiếp theo được gom trong commit **Sửa 1 tỷ bug** ngày 06/12/2026.

## 1. Mở đúng dự án trước

| Thành phần | Địa chỉ hiện tại |
| --- | --- |
| GitHub | https://github.com/TranBao2503/FABRICATED-DAWN |
| Nhánh đang dùng | `main` |
| Commit đã đối chiếu với GitHub ngày 05/12/2026 | `6f7f79566622d30d5659c908135d798278c7c3f3` |
| Tên commit | `Fix chapter one pacing, house layout, and persistent room interactions` |
| Repo làm việc thực tế trên máy | `F:\Ổ D\Project Dawn` |
| Thư mục Unity cần mở | `F:\Ổ D\Project Dawn\Game` |
| Unity | **6000.6.6f1**, revision `d20c9ac777da` |
| Unity Editor trên máy | `C:\Program Files\Unity\Hub\Editor\6000.6.6f1\Editor\Unity.exe` |
| Git trên máy | `F:\Ổ D\Git\cmd\git.exe` |
| Scene hiện tại | `Assets/FabricatedDawn/Chapters/Opening/Opening.unity` tính từ thư mục Unity |
| Dữ liệu game hiện tại | `Assets/FabricatedDawn/Chapters/Game.asset` |
| Content ID | `fabricated-dawn-rush-four-v1` |

Commit trên là mốc trước khi tổ chức thư mục. Đợt tổ chức ngày 05/12/2026 chuyển project chính sang `Game` và cập nhật đường dẫn; các thay đổi tổ chức được gom cùng các bản sửa trong commit **Sửa 1 tỷ bug** ngày 06/12/2026. Commit này gồm 44 file cập nhật. Tài khoản tiếp nhận vẫn cần kiểm tra `git status` trước khi sửa vì người dùng hoặc bạn cùng nhóm có thể tiếp tục làm việc sau thời điểm này.

**Dễ mở nhầm:**

- `archive/toolkit-prototype` trong repo là scaffold toolkit ban đầu, không phải bản game đang chơi.
- Các scene `ChapterOne`, `StoryDemo`, `RushDemo` là các bản thử cũ, đã chuyển vào `Development/LegacyScenes`. Mở Opening hoặc Chapter01–04 trong Chapters.
- `C:\Users\Admin\Documents\ChatGPT\Fabricated dawn` là workspace trao đổi; bản dự án cũ và bằng chứng đã chuyển vào `archive/previous-workspace`. Không mặc định sửa code ở đây rồi cho rằng Unity tại ổ F sẽ nhận.
- Các đường dẫn ổ đĩa trong bàn giao dành cho máy hiện tại. Nếu chuyển máy, clone repo rồi mở thư mục con `Game`.

### Chạy nhanh

1. Unity Hub → Add project from disk → chọn `F:\Ổ D\Project Dawn\Game`.
2. Mở `Assets/FabricatedDawn/Chapters/Opening/Opening.unity`.
3. Bấm Play → **Bắt đầu** để kiểm tra luồng mới, hoặc **Tiếp tục** để dùng checkpoint hiện có.
4. Mở game từ menu Editor: dừng Play → **Tools → Fabricated Dawn → Game → Mở game**.

Tab mở túi đồ; Esc tạm dừng. Chọn vật phẩm trong túi/khay rồi bấm nơi dùng. Các góc nhìn hành lang có nút **Quay người**.

## 2. Quyền và các yêu cầu người dùng đã chốt

- Chỉ thực hiện thay đổi đúng việc người dùng giao. Khi họ hỏi một chi tiết có trong tài liệu không, đối chiếu và trả lời trước; không tự sửa cốt truyện trong lúc trả lời.
- Google Docs gốc **chỉ đọc**. Không sửa, bình luận hoặc đổi quyền chia sẻ.
- Không tự thêm cảnh dọa, nhiệm vụ, cửa, cửa sổ hay thay bố cục nhà để lấp chỗ trống.
- Bỏ qua Prologue dài trong phạm vi hiện tại, nhưng **phải có mở đầu**: Nam và nhóm sinh viên Đại học Thủy Lợi thuê chung nhà ở Hà Nội, năm 2004.
- Cập nhật 13/12: dùng bộ Bia/Băng/Bảo người dùng vừa yêu cầu nhập, NV02=Bia, NV03=Băng, NV04=Bảo. Nam giữ góc nhìn thứ nhất; các NPC chưa có mẫu còn tạm. Các ảnh thử trước bộ tháng 12 không dùng lại.
- **Đã ghép sound vào Mở đầu và Màn 1–4 ngày 13/12/2026.** Luồng chơi và lời dẫn vẫn cần đủ hiểu khi không có audio.
- Không hiện nhãn tên nổi dưới đồ vật/nhân vật, tooltip hoặc banner tên màn che cảnh. Giữ lời thoại, phản hồi dưới màn hình, mục tiêu cần thiết và các nút thao tác rõ ràng.
- Thoại phải dễ hiểu, hơi phù hợp thời kỳ; không viết rườm rà hoặc dùng lời nhắn vô lý để ép tutorial.
- Mỗi thao tác phải khớp hình: đồ biến mất phải mất cả hitbox; đồ đã cất phải đổi vị trí; tủ mở phải hiện cánh mở; số đồ trước/sau phải bằng nhau.
- Không tự push khi chỉ được giao sửa hoặc xem. Lần push gần nhất đã hoàn thành theo yêu cầu riêng của người dùng.

**Phân biệt GDD và phần triển khai:** GDD 5.2.2 có gợi ý tìm chìa khóa tủ, sửa công tắc **hoặc** sắp lại đồ sinh hoạt để tập tương tác. Chuỗi bắt buộc tìm chìa → mở tủ → cất quần áo → xếp sách là phương án triển khai đã được chỉnh qua phản hồi của người dùng, không phải một đoạn kịch bản chi tiết chép nguyên từ GDD. Câu chữ hội thoại hiện tại cũng là bản triển khai cần tiếp tục được duyệt.

## 3. Bản đồ code để đọc có mục tiêu

Đường dẫn trong hai bảng dưới tính từ **thư mục Unity `Game`**, không phải root repo. Chỉ cần mở nhóm file tương ứng với việc được giao.

| File | Vai trò và điểm cần nhớ |
| --- | --- |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/Editor/RushFourSetup.cs` | Generator của bản demo gộp cũ, giữ làm đối chiếu. Nội dung hiện tại nằm trong các chapter .asset, không còn được sinh lại từ file này. |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/CaseFileAdventureUI.cs` | Runtime UI Toolkit: menu, HUD, inventory, journal, hội thoại, hai góc nhìn, chỉ dẫn theo phòng và các bóng ma thoáng qua. |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/CaseFileOverrides.uss` | Chữ tiếng Việt, khung thoại, nút, khay đồ, hotspot không nhãn, lớp tối ban đêm/tắt đèn. |
| `Packages/com.4koq.fabricated-dawn/Runtime/AdventureDefinition.cs` | Schema nội dung: room/hotspot/dialogue/clue/objective và các trường điều kiện hiển thị, góc nhìn, background milestones. |
| `Packages/com.4koq.fabricated-dawn/Runtime/AdventureSession.cs` | Đường xử lý tương tác dùng chung cho UI và test; chọn đồ, điều kiện, travel, thoại, visibility, background resolver, restore. |
| `Packages/com.4koq.fabricated-dawn/Runtime/StoryState.cs` | Trạng thái serializable và luật cốt lõi: thế giới, bảo hộ, inventory, clues, solved puzzles, events, choices, ending. Có cả `StorySession` và `CheckpointCodec`. |
| `Packages/com.4koq.fabricated-dawn/Runtime/CheckpointStore.cs` | Lưu envelope có content ID/checksum, ghi `.tmp`, thay file nguyên tử và giữ `.bak`; kiểm tra trước khi load. |
| `Packages/com.4koq.fabricated-dawn/Editor/AdventureValidator.cs` | Kiểm tra nội dung, ID, tham chiếu, bounds, điều kiện puzzle và sự kiện hiện hình một lần. |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/Editor/RushFourVerification.cs` | Kiểm tra logic và helper đưa session đến từng đoạn mà không phải tự chơi lại từ đầu. |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/Editor/RushFourUiSmoke.cs` | Tour UI trong Play; có cả lượt riêng cho cất quần áo/xếp sách. |
| `Assets/FabricatedDawn/Integrations/HorrorCaseFile/StickFigureElement.cs` | Người que và hình bóng tạm. |
| `Assets/FabricatedDawn/Art/RushFour/` | Nền game hiện tại, ảnh gia đình và JSON ghi nguồn/prompt các lần sửa. |

### Các hàm của bản gộp cũ để đối chiếu

- `RushFourSetup.Open()` (khoảng dòng 28): nạp dữ liệu ChapterOne làm nền, copy vào RushDemo, áp các thay đổi M1–4, layout, bedroom fixtures rồi `BuildOrdinaryDays()`, lưu và verify. **Chạy lại có thể ghi đè các sửa tay chỉ làm trong `RushDemo.asset`.**
- `ApplyOpeningAndM1()` (~103), `BuildOrdinaryDays()` (~148), `AddBedroomFixtures()` (~234), `ApplyM2()` (~254), `BuildM3()` (~283), `BuildM4()` (~339), `ApplyPlanLayout()` (~392).
- UI: `BuildHud()` (~172), `ObjectiveForView()` (~309), `SceneBackground()` (~366), `TurnView()` (~368), `Interact()` (~375), `TryPlayApparition()` (~395).
- Session: `BackgroundForView()` (~27), `IsVisible()` (~78), `Interact()` (~89), `Restore()` (~182), `ValidateContentState()` (~190).
- Số dòng là mốc tại commit bàn giao; ưu tiên tìm bằng tên hàm khi code đổi.

### Cách hệ thống chạy

```text
Chapters/Game.asset → Opening + Chapter01–04 → CaseFileAdventureUI
                                      ↓
                             AdventureSession.Interact
                                      ↓
                               StorySession/StoryState
                                      ↓
                    UI dựng lại hình, hitbox, mục tiêu và phản hồi
```

`AdventureHotspot.bounds` và `artworkBounds` dùng tọa độ chuẩn hóa 0..1 trong cảnh, gốc trên trái. Vùng bấm và hình có thể khác nhau; phải kiểm tra cả hai. UI có canvas tham chiếu 1920×1080 rồi scale theo cửa sổ.

Room có `reverseBackground` thì hotspot chỉ hiện ở góc khớp `hotspot.reverseView`. Đừng sửa một hướng rồi quên hướng còn lại. Trạng thái `reverseView` là góc camera UI, khác `StoryState.world` là thế giới hiện tại/oán niệm.

`visibleAfterPuzzles` yêu cầu tất cả puzzle trong mảng. `hiddenAfterPuzzle`, `hiddenAfterEvent` và sự kiện pickup giúp đồ không xuất hiện lại. Các hành động như quay lại nhìn sau lưng/ngủ dùng `visualClass="action"` để thành nút nhìn thấy được, trong khi hotspot đồ vật vẫn không có nhãn nổi.

## 4. Bố cục nhà đã được người dùng chốt

Đây vốn là **nhà dân dụng bình thường**, sau cho nhóm thuê ở chung; không tự biến thành dãy phòng trọ có hành lang ngoài hoặc thêm ban công/cột/lan can gỗ.

Quy ước: phía trên sơ đồ là sau nhà, phía dưới là mặt nhà hướng ra ngõ. Cửa các phòng dẫn vào lối đi/hành lang. Vị trí ô cầu thang phải khớp giữa hai tầng.

```text
TẦNG 1
                 SÂN SAU
             cửa phụ từ bếp
┌─────────────────────────┬─────────────┐
│        BẾP + ĂN         │    WC 1     │
├─────────────────┬───────┼─────────────┤
│    PHÒNG NGỦ 1  │ LỐI ĐI│  CẦU THANG │
│                 │       │             │
├─────────────────┴───────┴─────────────┤
│              PHÒNG KHÁCH             │
└────────────────cửa chính─────────────┘
                     NGÕ

TẦNG 2
┌─────────────────────────┬─────────────┐
│        PHÒNG NGỦ 3      │    WC 2     │
├─────────────────────────┼─────────────┤
│          HÀNH LANG      │  CẦU THANG │
├──────────────────┬──────┴─────────────┤
│    PHÒNG NGỦ 2    │     PHÒNG THỜ     │
│    phòng nhóm    │     phòng riêng   │
└──────────────────┴────────────────────┘
                  PHÍA MẶT NHÀ
```

- Nhìn qua cửa phòng ngủ phải khớp với nền hành lang đã duyệt; không tự vẽ thêm một hành lang/lan can phía bên kia cửa.
- Hai hướng hành lang: phía trước dẫn phòng ngủ 2/phòng thờ; phía sau dẫn phòng ngủ 3/WC 2.
- Không tự thêm cửa sổ trên tường ngăn hai phòng. Nếu cần thêm/mở cửa sổ phải chốt vị trí trên mặt bằng trước.
- Hitbox đi lên phải bao cả cầu thang. Hitbox đi xuống nằm trên mảng thành cầu thang dễ bấm, không phải ô sàn nhỏ xa cầu thang.
- WC phải tiếp cận được từ sàn/hành lang, không có cửa như nằm giữa khoảng không cầu thang.
- Không gian ma giữ nguyên cấu trúc nhà; cả tầng 1 và tầng 2 phải có sắc độ u ám/cũ phù hợp, gồm cả hai hướng nhìn.

## 5. Luồng chơi hiện tại và ID quan trọng

### Mở đầu và sinh hoạt bình thường

`RUSH_INTRO` giới thiệu Nam, Bia, Băng, Bảo, sinh viên Thủy Lợi thuê nhà. `RUSH_INTRO_NEXT` đưa vào **`M1_DAY_BEDROOM`**.

1. `M1_DAY_KEY_PICK`: nhặt chìa trên bàn, chọn `M1_KEY` trong túi.
2. `M1_DAY_CABINET_USE`: dùng chìa mở tủ, giải `M1_CABINET`. Chưa được tự cho quần áo xuất hiện trong tủ ở bước này.
3. `M1_DAY_PUT_CLOTHES`: bấm chồng quần áo trên giường, giải `M1_DAY_CLOTHES`. Quần áo chuyển vào tủ, giường trống, hitbox chồng quần áo biến mất.
4. `M1_DAY_PACK`: bấm sách đang mở trên bàn, giải `M1_DAY_UNPACK`. Sách đóng và xếp gọn **trên bàn**, hitbox nhiệm vụ xếp sách biến mất.
5. `M1_DAY_BED_OUT` → hành lang → xuống phòng khách. Chưa xong dọn đồ thì chưa đi tiếp.
6. Nói chuyện đủ ba bạn `M1_DAY_BIA/BANG/BAO`, rồi bấm bát cơm/mâm để giải `M1_DAY_MEAL`.
7. Ăn xong mới đi tiếp phần WC: lên tầng 2 → `M1_DAY_HALL_WC` → `M1_DAY_WASH`.
8. Ghé phòng thờ, xem ký hiệu để biết đường (`M1_ROUTE`), về phòng và chọn `M1_DAY_REST`.
9. Chuyển qua thẻ **Vài ngày sau** (`M1_DAYS_LATER`); bấm tiếp mới sang giai đoạn điềm lạ.

Giai đoạn `M1_DAY_*` không có bát thứ năm, bóng gương, dấu tay hay cảnh dọa. Đã bỏ lời nhắn vô lý trong tủ (`M1_NOTE_READ` và bản day). Định nghĩa `M1_NOTE_CLUE` cũ chỉ giữ để checkpoint cũ không bị từ chối; UI journal không hiện nó trong RushFour.

### Màn 1 sau vài ngày

- Gặp ba bạn qua các hội thoại `M1_SIGNS_*_TALK` rồi mới quan sát chiếc bát nhỏ thứ năm.
- `M1_BOWL_LOOK` ghi hoa văn, giải `M1_BOWL`; bát nhỏ biến mất. Cả hình, hitbox và gợi ý mâm cũ phải mất; bốn bát thường vẫn còn.
- WC theo GDD 5.2.1: `M1_WASH` → bóng phụ nữ thoáng qua gương (`M1_MIRROR`) → nút `M1_TURN` để nhìn phía sau trống → `M1_HAND` xem dấu tay nhỏ.
- Bóng gương chỉ khoảng **0,28 giây**, một lần; không để một người que đứng mãi trong gương. Không thêm scare khác ngoài tài liệu.
- Khi đủ bát/dấu tay/đường phòng thờ, hiện nút `M1_SLEEP` **Nghỉ tới khuya**; trước đó không hiện sẵn để bấm bừa.
- Nửa đêm: ra hành lang, thấy bóng đỏ, đi WC, trở về thấy bóng trước phòng. Các beat này không lặp lại tùy tiện khi quay lại hoặc load.
- `M1_LATER` là thẻ **Tối hôm sau** → `M1_READY`: nhóm nhắc chuyện lạ rồi đề nghị Vỗ Vai Ma. Không dồn mọi việc vào ngày chuyển đến nhà.

`ObjectiveForView()` đang bổ sung chỉ dẫn theo phòng, góc camera và bước còn thiếu để tránh tình trạng người chơi chỉ bấm bừa.

### Màn 2

Vỗ Vai Ma diễn ra ở phòng khách trong tối, đi theo bốn góc; góc cuối đáng lẽ trống nhưng có bờ vai. `RUSH_STRANGER` tiến tới trong khoảng **0,85 giây**, tự chuyển vào thoát thân, không phải NPC đứng để inspect. Chạy theo đường tới **phòng thờ riêng trên tầng 2**. Sau đó hỏi bác quản lý và đợi sáng để sang M3.

Lưu ý hành vi đang có: vật hộ thân cứu **một lần** khi chọn sai đường; lần sai tiếp theo gây Bad End. Đây là behavior cần giữ hoặc bàn lại theo yêu cầu mới, không tự thay chỉ vì định nghĩa ending tổng quát.

### Màn 3

Đọc giấy thuê, gọi người nhà/bà, hỏi hàng xóm và người biết việc thờ cúng ở hàng đầu ngõ; đối chiếu chứng cứ, nhận vật trấn, lấy chìa cửa phụ và thu xếp rời nhà. Các bước do `BuildM3()` dựng.

**Không đưa ảnh gia đình ma vào M3/đời thường.** Người dùng đã yêu cầu chỉ hiện khi vào không gian ma. Luồng đối chiếu M3 hiện không buộc phải đọc ảnh.

### Màn 4

- Cầu thang lặp → quan sát dấu mốc → đối chiếu → tìm cửa phụ.
- Dùng `RUSH_SIDEKEY`, giải `M4_SIDE_DOOR` sau `M4_LOOP`; `M4_OPEN_DOOR` chuyển toàn bộ thế giới **một lần** sang `WorldPhase.PastEnclosed`.
- Không biến thành cơ chế bật/tắt du hành thời gian; đi lại thông thường không đưa về hiện tại.
- Bóng cha trên cầu thang là glimpse khoảng **0,32 giây**, một lần.
- Kiểm tra cửa ra, cửa sổ, phòng vừa hiện và vật bên trong. `M4_CONFIRM` chỉ hiện khi đủ `M4_EXIT`, `M4_WINDOW`, `M4_OBJECT`, rồi ẩn sau `M4_COMPLETE`.
- Bản hiện tại dừng phát triển cuối M4, **không coi đây là ending thường của demo 8 màn**.

## 6. Trạng thái hình phòng ngủ và số lượng vật phẩm

Các nền dưới nằm tại `Assets/FabricatedDawn/Art/RushFour/` và đã được commit. Đây là các ảnh toàn cảnh theo milestone, không phải mô hình tủ 3D.

| Điều kiện | Nền | Những gì phải thấy |
| --- | --- | --- |
| Chưa mở tủ | `bedroom.png` | Tủ đóng có khóa chìm dưới tay nắm cánh phải; 2 áo + 2 quần trên giường; sách đang mở trên bàn. |
| `M1_CABINET` | `bedroom-open.png` | Cánh phải mở, thấy hộp khóa/lẫy phía trong; khoang phải còn trống; 2 áo + 2 quần vẫn trên giường. |
| `M1_DAY_CLOTHES` | `bedroom-clothes-stored.png` | Giường trống; đúng **2 áo treo** màu kem/xám xanh và **2 quần gấp** màu rêu/be trong tủ; ngăn giữa trống; sách trên bàn còn mở. |
| `M1_DAY_UNPACK` | `bedroom-tidy.png` | Quần áo giữ đúng 2 áo + 2 quần như trên; sách đóng, xếp gọn trên bàn. |

Lỗi vừa sửa: ảnh cất đồ trước đây tự sinh cả tủ đầy quần áo từ một chồng nhỏ. **Không tái tạo ảnh bằng prompt chung kiểu “tủ đầy quần áo”.** Giữ số lượng, màu, vị trí đồ nhất quán giữa các state. Giáo trình không cất vào tủ quần áo và không để trên giường.

`AdventureSession.BackgroundForView()` chọn `reverseBackground` cho góc đảo; ở thế giới hiện tại áp `backgroundAfterPuzzle/changedBackground`, rồi duyệt `backgroundStates` theo thứ tự. Milestone hoàn thành sau cùng trong mảng được ưu tiên. Nhờ vậy save cũ có `M1_DAY_UNPACK` vẫn hiện phòng gọn dù chưa có flag `M1_DAY_CLOTHES` mới thêm.

### Công tắc, ảnh ma và đồ khác

- Công tắc trên tường **bên phải cửa xanh phòng ngủ**, có dây chạy lên. Event bật/tắt: `light-off:bedroom-2`. Hotspot day là `M1_DAY_BEDROOM_LIGHT_SWITCH`; đây là việc tùy chọn, không thành nhiệm vụ bắt buộc.
- UI dùng lớp `fd-room-lights-off`; tắt đèn không chặn click, không thay thế trạng thái thế giới ma.
- Khóa tủ là khóa tích hợp vào cánh, **không dùng ổ khóa rời treo ngoài**. Mặt trong khi mở phải thấy hộp khóa/lẫy đúng vị trí.
- Ảnh gia đình chỉ ở không gian ma M4, **treo trên tường**, các khuôn mặt bị bôi đen. Asset `family-photo-obscured.png`. Nội dung inspect đúng: `1 bức ảnh gia đình (?) nhưng tất cả các thành viên đều bị bôi đen mặt nhìn không rõ`.
- Thỏ bông ở phòng ma đã thu nhỏ, đặt trên mặt tủ thấp; không to bằng tủ, không lơ lửng.
- Hành lang hiện tại có `hall.png`, `hall-reverse.png`; không gian ma có `hall-past.png`, `hall-reverse-past.png`. `hidden-room.png` đã bỏ cửa sổ/lối hành lang không đúng sơ đồ.

Prompt và lịch sử sửa art: `plan-layout-prompts.json`, `upstairs-ghost-art.provenance.json`, `family-photo-obscured.provenance.json`, `m1-pacing.provenance.json`, `book-desk-guidance.provenance.json`, `cabinet-lock-switch.provenance.json`, `unpack-visible-states.provenance.json`, `clothes-count-match.provenance.json`.

Giữ phong cách minh họa 2D vẽ tay, nét/cọ/giấy đồng nhất, màu tự nhiên hơi trầm, đồ Việt Nam giai đoạn 2000–2004. Không ảnh thật/3D bóng, không tự làm mọi đồ bẩn/hỏng/dính máu. Vật phẩm rời cần PNG alpha thật, một vật mỗi ảnh. Khóa camera và bố cục khi sửa nền; kiểm tra các vật thấy qua cửa. Giữ `.meta` và GUID khi thay ảnh.

## 7. Checkpoint và trạng thái không được làm mất

- Save chính hiện tại: `%USERPROFILE%\AppData\LocalLow\4KoQ\Fabricated Dawn\fabricated-dawn-rush-four-v1-checkpoint.json` và `.bak`.
- Code dùng `Application.persistentDataPath`; xác nhận lại trên máy khác hoặc khi đổi company/product. Trên máy này còn có save prototype ở `DefaultCompany\FabricatedDawn`, đừng nhầm rồi ghi đè.
- State lưu chapter, room, world, sanctuary, inventory/uses, clues, solved puzzles, completed events, unlocked rooms, choices, mức tin tưởng/thái độ, bảo hộ và ending. Không chỉ lưu room ID.
- `AdventureSession.Restore()` kiểm tra nội dung trước khi thay state. Không tự đổi `contentId`, ID vật phẩm/phòng hoặc xóa clue definition cũ mà chưa tính đến checkpoint hiện có.
- Dùng sai vật không tiêu hao; đồ nhặt/sự kiện một lần không được tái sinh khi revisit/load.
- Không gian ma M4 và bảo hộ phòng thờ là hai trạng thái riêng. Bảo hộ chỉ bị phá ở M6 sau dream theo thiết kế đang giữ. Dao ký ức chỉ tác động hai vong người lớn trong thế giới ma, không dùng hại bé gái. Luật ending trong toolkit còn có phần mẫu/chưa chốt; không tự bật True Ending.

## 8. Kiểm tra và bằng chứng hiện có

Ngày 05/12/2026 đã đọc lại các báo cáo dưới đây và kiểm tra commit GitHub, **không chạy lại game/test trong lượt viết bàn giao**.

| Kiểm tra | Kết quả đã lưu | Vị trí |
| --- | --- | --- |
| Mạch chơi RushFour và các kiểm tra dùng chung | **42 đạt, 0 lỗi**, báo cáo 02/12/2026 | Trong repo: `Assets/FabricatedDawn/Reports/rush-four-checks.json` từ Unity root |
| UI riêng cất quần áo/xếp sách sau sửa số lượng | **8 bước đạt, 0 lỗi**, 02/12/2026 | Workspace chat: `archive/previous-workspace/verification/clothes-count-match/verified/ui-checks.json` |
| Đối chiếu hình thực tế trong Play | 2 áo/2 quần trước và sau khớp; 9 file save giữ nguyên; GUID hai ảnh giữ nguyên | `archive/previous-workspace/verification/clothes-count-match/verified/result.json` và ảnh `43`, `44`, `46`, `47` trong cùng thư mục |

Các thư mục `archive/previous-workspace/verification/...` của lượt sửa nằm ở **`C:\Users\Admin\Documents\ChatGPT\Fabricated dawn`**, không phải toàn bộ đều nằm trong repo GitHub. Nếu tài khoản/máy mới không có các file này, chạy lại test; không coi đường dẫn local là artifact đã được push.

### Các menu sẵn có

Tất cả trong **Tools → Fabricated Dawn → Demo Màn 1–4**:

1. **Chuẩn bị và mở**: dựng lại dữ liệu/scene, sau đó chạy verify.
2. **Kiểm tra mạch chơi**: verify luồng, checkpoint, nhánh sai, điều kiện/ending; gọi kèm các bộ ChapterOne/StoryDemo cũ.
3. **Kiểm tra giao diện trong Play**: tour đầy đủ trong Editor, source hiện có các phase 0–82. **Không được báo 83 phase đạt chỉ vì source có 83 phase**; lượt full cuối trước bản sửa driver dừng ở nhánh mở màn kiểm tra mới. Sau sửa driver chỉ chạy lại lượt riêng 8 bước thành công.
4. **Kiểm tra riêng cất quần áo và sách**: `RunUnpacking()`, khoảng vài chục giây, có kiểm tra background, vùng bấm, câu phản hồi, revisit, restore và công tắc.

UI tour ghi ảnh/report vào `%TEMP%\FabricatedDawn-RushUI`; report được ghi đè theo lượt, cần xem thời gian sửa và danh sách fail. Helper session trong `RushFourVerification` gồm `DayAtMeal`, `OrdinaryDay`, `AtMeal`, `AtBathroom`, `AtEvening`, `BeforeChase`, `Morning`, `Loop`, `Side`, `Past`; dùng chúng để tái hiện đúng đoạn cần kiểm tra.

**Bảo vệ save thật:** UI tour gọi `UseVerificationCheckpointDirectory(...)` để dùng checkpoint trong thư mục test. Sau tour phải **Stop Play rồi Play lại** để UI quay về save thật trước khi giao máy cho người dùng. Không để người dùng bấm Tiếp tục khi instance vẫn trỏ vào checkpoint test.

Chạy test phù hợp với thay đổi. Với sửa nhỏ chỉ ở ảnh, ưu tiên đối chiếu hình và lượt kiểm tra liên quan, không tự chạy lại toàn bộ các chương không đổi. Kiểm tra Editor/Play không đồng nghĩa đã xác nhận bản build phát hành.

## 9. Những điểm cần giữ để không lặp lại lỗi

- Không chỉ sửa lời dẫn: kiểm tra cả đồ nhìn thấy, vị trí, số lượng, vùng bấm, điều kiện hiện/ẩn và trạng thái sau load.
- Đồ đã xong nhiệm vụ không còn hitbox cũ. Riêng sách sau xếp vẫn nhìn thấy trên bàn, chỉ tắt tương tác xếp lại; bát ma đã biến mất thì cả hình cũng phải mất.
- Chỉ dẫn theo tiến độ phải chỉ đúng việc còn thiếu và góc camera. Nói chuyện/ăn cơm xong mới sang WC; không ghi cùng lúc nhiều việc khiến người chơi chạy loạn.
- Không kéo một nhãn hoặc một collider bé xíu vào mảng cầu thang rồi coi là xong. Tour UI có kiểm tra vùng bấm thật qua panel picking.
- Không sửa asset đã sinh mà quên cập nhật `RushFourSetup.cs`; lần **Chuẩn bị và mở** sau sẽ làm mất sửa tay.
- Không thay toàn bộ art hoặc đổi cửa sổ, cầu thang, hành lang khi chỉ được yêu cầu chỉnh một vật.
- Không xóa `.meta`, Library hay Unity lockfile để xử lý thiếu hình. Không kill Unity khi project đang mở chỉ để chạy batch test.
- Không ghi đè checkpoint thật bằng trạng thái tour; nếu cần khôi phục, giữ bản sao cả hai phía và xác minh nội dung/hash.

## 10. Việc còn lại và phạm vi chưa chốt

1. **Phản hồi chưa được chẩn đoán:** sau lần push, người dùng nói “sao ko thấy gì?”. Chưa có ảnh hoặc thông tin xác định họ nói GitHub hay Unity; không kết luận là lỗi push. Commit trên `origin/main` đã được đối chiếu thành công cả sau push và ngày viết bàn giao.
2. Nếu tiếp tục câu hỏi đó, kiểm tra họ đang ở nhánh `main`, đúng thư mục con `Game`, đúng scene `RushDemo`, đã pull bản mới và đã vào Play. Đây là các khả năng cần kiểm tra, không phải nguyên nhân đã chứng minh.
3. Chưa có nhiệm vụ code mới nào được chốt sau yêu cầu làm file bàn giao. Chờ người dùng giao phần tiếp theo; không tự triển khai M5–8 trong lúc chỉ đang bàn giao.
4. Lộ trình lớn còn lại: M5 đồ chơi/ngăn tủ; M6 báo mộng và phòng thờ bị xâm nhập; M7 ba cái chết/dao ký ức; M8 đối đầu và ending. Cần đọc mục GDD tương ứng trước khi dựng, xác nhận các luật còn mâu thuẫn.
5. Sound đã ghép; Bia/Băng/Bảo đã nhập theo yêu cầu 13/12. Các NPC khác và bốn mẫu ma chưa được gán vai còn chờ; art/thoại tiếp tục được người dùng duyệt từng phần. Normal Ending và True Ending không được coi là đã hoàn thiện chỉ vì toolkit có enum/handler.
6. Chưa có xác nhận chất lượng bản build phát hành trong các lượt gần nhất. Không tự đóng scope “đủ 8 màn” ở cuối M4.

## 11. Tài liệu và kho asset

- **GDD nguồn:** https://docs.google.com/document/d/1AlE5j8_13of6geX94sKJDvszqVpkJn0DIIvbFeWY168/edit?tab=t.0
- Mục **5.2.1** (diễn biến M1, gương/dấu tay): https://docs.google.com/document/d/1AlE5j8_13of6geX94sKJDvszqVpkJn0DIIvbFeWY168/edit#heading=h.wojrn8psqlar
- Mục **5.2.2** (gợi ý hướng dẫn tương tác): https://docs.google.com/document/d/1AlE5j8_13of6geX94sKJDvszqVpkJn0DIIvbFeWY168/edit#heading=h.k4gkf09jtk7j
- Drive asset nhóm: https://drive.google.com/drive/folders/14NNU8fzyWqCO6mIu7tU8-m2bybMW_Gle
- Drive ảnh tham khảo môi trường để vẽ lại: https://drive.google.com/drive/folders/1D5-xH6wwMffoILFc9nQRoahZ3U4PM0kC?usp=drive_link
- Kho HTML trên máy, đã xác nhận còn tồn tại: `C:\Users\Admin\Downloads\Fabricated_Dawn_Asset_Vault_V2_Standalone.html`.
- Trong repo có plugin trợ lý: `tools/fabricated-dawn-assistant/skills/document-reader/SKILL.md`, `tools/fabricated-dawn-assistant/skills/unity-workflow/SKILL.md`; bản tóm tắt cũ ở `tools/fabricated-dawn-assistant/skills/unity-workflow/references/project-brief.md`.
- `README.md` và `docs/DEMO_1_4.md` giúp mở dự án nhưng có phần mô tả/kiểm tra cũ hơn các sửa sinh hoạt mới nhất. Ưu tiên code ở commit bàn giao và các quyết định cụ thể trong file này khi đọc lịch sử triển khai.

GDD có thể đổi sau các lượt đối chiếu trước đây. Các đoạn bàn giao về diễn biến dựa trên nội dung đã được đọc và các quyết định trong chat; ngày 05/12 chỉ đối chiếu repo, không đọc lại toàn bộ Google Docs. Khi chuẩn bị sửa kịch bản, đọc lại **đúng mục liên quan** và phân biệt yêu cầu GDD, bản triển khai và điều chưa chốt.

## 12. Đoạn gửi kèm cho tài khoản tiếp nhận

> Hãy đọc hết file bàn giao này trước. Dự án đang dùng là Game/RushDemo trong repo TranBao2503/FABRICATED-DAWN, không phải archive/toolkit-prototype hay scene prototype cũ. Kiểm tra branch, commit và git status hiện tại rồi chỉ đọc các file được chỉ đến cho nhiệm vụ tôi giao. Giữ nguyên các quyết định về bố cục nhà, nhịp Màn 1, số lượng đồ, save và phạm vi 8 màn. Google Docs chỉ đọc; không tự thêm scare, cửa, cửa sổ hoặc viết lại cốt truyện. Khi tôi hỏi thiết kế có trong tài liệu không thì đối chiếu và trả lời trước khi sửa. Chỉ sửa phần tôi giao, kiểm tra hình thực tế khi ảnh hưởng art/hitbox, rồi báo rõ phần đã kiểm tra và phần còn thiếu.

### Chặn đường Play vào bản cũ

`LegacySceneEntry.cs` trong Integration/Editor chuyển Play từ ChapterOne cũ sang Chapter01; RushDemo/StoryDemo cũ sang Opening. Khôi phục `playModeStartScene` sau khi vào Play, giữ preview từng chapter và các tour regression tường minh. `LegacySceneEntryVerification` đã chạy trực tiếp từ scene ChapterOne cũ, kiểm tra scene đang chạy và hai nền được gán lên HUD. Không sửa/vẽ lại art.

## Sửa các lỗi hình ảnh và đoạn nghe chuyện — 05/12/2026

- Ở M1_READY, nghe hết M1_END_TALK sẽ hiện nút **Chơi Vỗ Vai Ma** và đổi hướng dẫn. Nút dùng sự kiện `dialogue:M1_END_TALK` đã có trong checkpoint, nên save đã nghe xong không phải nghe lại. `AdventureHotspot.visibleAfterEvent` là điều kiện hiển thị tùy chọn, không thêm puzzle hay thay schema save.
- M4_SIDE dùng `Art/RushFour/kitchen-side-locked.png` và `kitchen-side-unlocked.png`: đóng/cài chốt → dùng chìa rút chốt → bấm cửa để đổi không gian. M1 vẫn dùng nền bếp mở cửa cũ; bố cục giữ nguyên.
- Biển 203/302 chỉ dựng ở camera nhìn đúng cửa phòng phía sau. Bác quản lý ở DEMO_M2_SHRINE được đặt chân lên sàn và dịch hitbox đi cùng.
- Các đoạn narration thường dùng class `fd-scene-narration` có nền đỡ chữ. Nội dung thoại và màn 5–8 không được thêm trong lượt sửa này.
- Kiểm tra: 42 gameplay + 7 cấu trúc + 5 hành vi sửa lỗi đạt; tour Play riêng 9 nhóm đạt, chuyển chapter/save 11 nhóm đạt. Công cụ kiểm tra trong Tools → Fabricated Dawn → Game; report tương ứng ở Assets/FabricatedDawn/Reports và thư mục test tạm.
- CampaignVerification giữ kiểm tra ID/route/save và nội dung thoại/manh mối; không còn bắt dữ liệu các phòng phải giống nguyên byte bản demo cũ, vì chapter hiện tại đã tiếp tục phát triển.

## Khóa chuẩn art và ánh sáng — 06/12/2026

Đọc [ART_DIRECTION.md](ART_DIRECTION.md) trước khi sửa art. [ART_LOCK.json](ART_LOCK.json) ghi hash 19 PNG nền hiện tại và meta/GUID; lượt này không thay ảnh nào. Mẫu nét/màu là living.png; hành lang theo hall/hall-reverse, không gian ma theo các nền -past đã duyệt. Sửa vật không được làm đổi cả nền, đổi kích thước ghế, cửa hoặc đồ nhìn xuyên phòng.

`CaseFileAdventureUI.Art.cs` chọn chung Day/Night/Past: ban ngày giữ nguyên ảnh, ban đêm phủ xanh xám alpha 0.48, không gian ma phủ xanh xám alpha 0.28 và ưu tiên WorldPhase.PastEnclosed. Lớp này phủ cả nền lẫn props, ở dưới lời dẫn/UI; hai tầng, hai hướng camera và Pause dùng cùng quy tắc. Đèn phòng ngủ vẫn là công tắc cục bộ riêng. Không sinh lại PNG để đổi ánh sáng.

`SceneArtVerification` kiểm tra khóa ảnh/GUID và đi cầu thang thật ở đêm/không gian ma, có restore checkpoint. Menu Game → Kiểm tra chuẩn art. Đã đạt: 4 kiểm tra art + 42 gameplay + 7 cấu trúc + 11 nhóm chuyển chapter/save; Play chụp/kiểm tra lớp màu ở 15 trạng thái gồm Pause. Tour hình dùng checkpoint riêng, không phải tự chơi liên tục toàn bộ. File chụp tạm đã đưa ra ngoài Game. Worklog tại workspace chat: worklogs/2026-12-06-art-direction. Chưa commit/push.

### Hiệu chỉnh nền phòng ngủ vàng gắt — 06/12/2026

Lớp sáng chung ở lượt trước chưa xử lý sắc vàng/cam trong PNG phòng ngủ. Nay `ArtworkCorrectionFor`/`AddArtworkCorrection` trong CaseFileAdventureUI.Art.cs cân cùng màu RGB 100/124/170 alpha 0.28 cho cả bốn sprite bedroom*, trước props và trước Day/Night/Past. Áp cả HUD/Pause, giữ công tắc cục bộ; phòng khác không nhận lớp cân màu này. Không vẽ lại PNG hoặc thay ART_LOCK. Đã kiểm tra 11 ảnh Play, 42 gameplay + 7 cấu trúc + 4 art và 11 nhóm chuyển chapter/save, giữ nguyên 19 PNG/meta và 9 checkpoint người chơi. Xem worklogs/2026-12-06-bedroom-tone ở workspace chat. Không commit/push.


## Mốc Git ngày 06/12/2026

Bản bàn giao này đi kèm commit **Sửa 1 tỷ bug**, gồm tổ chức thư mục Game/tools/references/archive, tách Opening và Chapter 1–4, sửa lỗi gameplay/hình và hiệu chỉnh ánh sáng/màu phòng ngủ. Các ghi chú “chưa commit/push” trong báo cáo từng lượt phía trên mô tả thời điểm kiểm tra của lượt đó; xem git log/status để xác định trạng thái hiện tại. Mốc hash ngày 05/12 trong bảng đầu là mốc lịch sử trước các thay đổi này.

## POV Vỗ Vai Ma và nhân vật — 13/12/2026

`CaseFileAdventureUI.Ritual.cs` trình bày Màn 2 bằng pan/zoom UI Toolkit 2D trên nền living đã duyệt. Không đổi camera Unity, không thêm mesh hay scene 3D. Nghe bước chân và nhận vỗ vai → Nam rời góc tiến tới người trước mặt → hai lựa chọn **Vỗ vai / Không vỗ**. Ba lượt bạn bè: Không vỗ đứng chờ rồi chọn lại. Lượt ma: Không vỗ hiện “Một tấm lưng xa lạ.”, chờ 3 giây trong gameplay rồi ma tự quay lại và tan đi; không Bad End. Vỗ dùng lại bốn hotspot/puzzle đã có. Cả bốn người đều quay lưng trước lựa chọn. Ba lượt đầu có phản ứng vai nhẹ. Ma lộ mặt sau vỗ, hoặc tự quay sau 3 giây nếu chọn Không vỗ. Cả hai nhánh đều tan đi tại POV rồi nối nháy đèn/đường chạy cũ; đã bỏ lần hiện mặt bên trái RUSH_STRANGER. Pause giữ nhịp; load tái lập lượt từ puzzle cũ, không thêm field save.

`Art/Characters/CharacterLibrary.asset` nối 21 sprite Bia/Băng/Bảo vào năm scene hiện hành. `CaseFileAdventureUI.Characters.cs` dùng neutral/nói chuyện/lo lắng theo cảnh, và đúng ba ảnh ritual-back trong POV. Nháy đèn sau lượt cuối thấy ba người bạn (Nam là POV). Những tư thế còn lại sẵn trong bank, chưa phải animation toàn thân. NPC quản lý/hàng xóm chưa có mẫu riêng vẫn tạm; không gán nhầm asset bạn học cho họ.

Người dùng chọn **Ma cười 1.jpg** cho bóng ma Màn 2. `Spirits/smiling-ghost.png` là bản tách nền bằng built-in imagegen, giữ chân dung đã chọn; `smiling-ghost-back.png` là pose nhìn sau đầu/vai theo phản hồi người dùng. Trước lựa chọn dùng back. Nhánh vỗ dùng mặt sau chạm; nhánh không vỗ dùng mặt khi tự quay sau 3 giây. RUSH_STRANGER không còn hiển thị lại bên trái trong campaign POV. Không tự vẽ thêm thân người. Nguồn và hash trong `Art/Characters/import-manifest.json`; ảnh gốc trong references giữ nguyên. Bốn mẫu ma còn lại chưa gán vai.

Dùng CharacterSetup để nhập/wire sprite, không dùng RushFourSetup hay tái tạo nội dung chapter. RitualPovVerification kiểm tra lựa chọn, pan/zoom thực, pause, không skip lượt, checkpoint, đúng sprite lưng/ma và đường chạy tiếp. SoundPlayVerification có kiểm tra ba sprite ngày đầu; các tour dùng checkpoint riêng. Nhân vật có nhịp thở 2D nhẹ, gốc scale ở chân để không trượt sàn; vị trí chân và hitbox cảnh phòng khách được căn lại khi chuyển từ người que sang PNG. Nền/GUID trong ART_LOCK và các chapter content asset giữ nguyên.

Kiểm tra cuối 13/12: 42 gameplay + 7 cấu trúc + 4 khóa art + 11 chuyển chapter/save + 13 sound/nhân vật/click thực + 9 POV đạt, không lỗi. 19 PNG nền/meta, 7 content asset và checkpoint người chơi giữ nguyên. Bằng chứng tại workspace chat worklogs/2026-12-13-ritual-pov/completed-verification.json. Chưa commit/push. Các PNG người chép nguyên byte, hai pose ma dùng built-in imagegen có ghi nguồn; không đổi schema save hoặc camera/mesh 3D.

### Điều chỉnh Không vỗ ở lượt ma — 13/12/2026

`UnfamiliarBack` giữ pose lưng và mô tả “Một tấm lưng xa lạ.” trong 3 giây, sau đó Reveal → Vanish → Lights → đường chạy. Pause giữ timer; ba lượt bạn bè giữ kiểu chờ/chọn lại cũ. Nhánh không vỗ không gọi DEMO_CORNER_HOTSPOT_4, không phát cold-shoulder, không ghi event chạm; cuối lúc tan đi ghi choice ritual:declined-fifth-shoulder và giải mốc DEMO_CORNER_4 để đi tiếp. Dùng lại marker interaction:RUSH_STRANGER để checkpoint cũ/mới không phát lại lần hiện hình đã bỏ, không thêm field save. Nhánh vỗ vẫn ghi thao tác chạm thật.

Cue stranger chỉ phát một lần lúc quay/lộ mặt tại POV. Cả hai nhánh không gọi lại clip hiện hình bên trái hoặc sound lần hai. Không đổi PNG, meta, asset nội dung hoặc nguồn Google Docs.

Kiểm tra riêng lần sửa Không vỗ: 12 kiểm tra POV (cả hai lựa chọn, mốc 3 giây, pause, fade, không ghi nhầm chạm, checkpoint và không hiện lại bên trái) + 13 sound/nhân vật đạt; PNG nền/meta, 7 content asset và 23 PNG nhân vật không đổi. Bằng chứng worklogs/2026-12-13-ghost-refusal ở workspace chat. Giữ nguyên save thật, chưa commit/push.

Tour chuyển chapter/save cho lần sửa này cũng đạt 11/11. Kết quả tổng hợp: worklogs/2026-12-13-ghost-refusal/completed-verification.json (workspace chat).

## Sửa branch Chapter5 và tích hợp Màn 5–6 — 14/12/2026

Quy trình Git: lưu toàn bộ sửa Màn 1–4/sound/nhân vật/POV thành commit mốc 2816589; tạo fix/chapter5-6 từ origin/Chapter5 (801a95e), merge mốc main vào nhánh sửa (7155e43), sửa và kiểm tra native ở worktree riêng rồi mới ghép về main. Không push GitHub trong lượt này.

Bảy scene thuộc Opening + Màn 1–6. Hai generator độc lập cũ đã được đưa vào Integration/Editor và thay bằng cơ chế Chapter56Setup, không còn tạo scene legacy, đổi contentId hay chèn scene lên đầu build. Màn 4 chỉ thêm M4_TO_CHAPTER5 sau milestone; toàn bộ hotspot/nội dung cũ được đối chiếu bảo toàn. Không đổi PNG, ánh sáng, tủ/quần áo, nhịp Màn 1 hoặc POV Không vỗ của Màn 2.

Runtime có hai field tùy chọn trên hotspot: childDisposition và breaksSanctuary; mặc định không tác động dữ liệu cũ. Lựa chọn trả/để yên/làm hại lưu hậu quả, khóa lựa chọn còn lại và giữ được sau load. M5 dùng vật trấn RUSH_WARD đã nhận ở M3, không tự cấp thêm. Item mới chỉ thuộc thế giới ký ức. M6 phải nghe xong giấc mơ, đoán sai được thử lại; khi biến cố xảy ra thì sanctuary=Broken được lưu thật. M6 kết ở lối chờ M7, không phải ending thường hoặc True Ending.

Giữ save contentId fabricated-dawn-rush-four-v1/schema 1. Lối mới dùng unlocksRoom cho phòng đích sau khi qua điều kiện để checkpoint từ bản Màn 1–4 vẫn đi tiếp. Preview Chapter05/06 có state kiếm được qua đúng đường trước đó, không phải session mới trắng.

Native Unity 6000.6.6f1 trên nhánh riêng đạt 10 logic M5–6, 42 gameplay cũ, 7 cấu trúc, 4 art, kiểm tra đủ shared sound/character library và 8 nhóm UI/scene/save M5–6. Đã đối chiếu dữ liệu Màn 1–4 (chỉ thêm exit M4), nguyên byte 19 PNG/meta, cùng code POV/ánh sáng/nhân vật và sound bank. Worklog ở workspace chat worklogs/2026-12-14-integrate-chapters56. Native batch có một lỗi khởi động UnityEditor.Search indexer trước tour; không nằm trong code game, tour game vẫn đạt. Không gọi đây là xác nhận chất lượng build phát hành.

Các ảnh riêng của M5–6 chưa có được giữ tạm bằng bộ ảnh hiện tại. Không tự gán bốn mẫu ma chưa được người dùng chỉ định. Nội dung gốc GDD chỉ đọc; tên Chapter05/06 tương ứng Màn 5/6, không suy ra cách chia chương cốt truyện.
