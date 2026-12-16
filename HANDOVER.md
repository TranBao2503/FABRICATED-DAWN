# BÀN GIAO DỰ ÁN — FABRICATED DAWN (Unity, branch man7-8)

Người viết: phiên AI ngày 2026-12-14 (kiểm toán read-only → Giai đoạn 1 bảo toàn & hòa giải).
Quy ước trung thực: "xong" = đã tích hợp + đã chạy thử có kết quả; chưa chạy thử ghi rõ; không biết ghi KHÔNG CHẮC.

## 1. TRẠNG THÁI KỸ THUẬT KHẨN CẤP

### 1.1 Lệnh đã chạy và kết quả (2026-12-14, phiên này)

- `git branch --show-current` → `man7-8` (main ở `69777c1`).
- `git stash list` → rỗng.
- `git log --oneline -15` (4 commit đầu là của chuỗi phiên gần đây):
  ```
  292b709 Fix wood box cue pacing and USS scale syntax; refresh verification reports
  a277bd9 Reconcile wood box P7.1 from temp
  1588b16 WIP: M7-M8 preview snapshot (uncommitted work, pre-reconcile)
  69777c1 Sửa 1 tỷ bug
  6f7f795 Fix chapter one pacing, house layout, and persistent room interactions
  c9395fc Add playable chapters 1-4 demo with opening and unified placeholder art
  ```
- `git status --short` → 19 file ` M Game/Assets/FabricatedDawn/Art/RushFour/*.png.meta`. **Đây là stat-dirty, KHÔNG phải thay đổi nội dung**: `git diff --stat` cho 0 dòng diff. Nguyên nhân: commit WIP `1588b16` khiến git (core.autocrlf=true) viết lại working tree sang CRLF; tôi đã khôi phục LF cho 19 meta này để khớp hash LF trong `docs/ART_LOCK.json` (bắt buộc vì `SceneArtVerification` băm byte thô). Nội dung giống hệt HEAD.
- `git diff > HANDOVER_UNCOMMITTED.patch` → **0 byte** (không có thay đổi nội dung chưa commit). File patch vẫn được tạo theo yêu cầu nhưng rỗng.

### 1.2 Thay đổi CHƯA COMMIT

Không có thay đổi nội dung nào chưa commit. 19 meta RushFour chỉ khác stat/line-ending trong working tree (LF, trùng khớp ART_LOCK 19/19 — đã xác minh bằng SHA-256 từng file). **Đừng `git checkout`/`restore` chúng** — sẽ bị viết lại CRLF và làm hỏng kiểm tra art lock (xem bẫy 6.1).

### 1.3 Compile

CÓ. Unity 6000.6.6f1 batchmode chạy thành công 8 lượt trong phiên này (compile + import + Play tour). Bằng chứng: các log `C:/Users/ADMIN/AppData/Local/Temp/FD-Phase1-*.log` (static/static2/static3, woodbox, m7/m7b/m7c, m8/m8b/m8diag, integration, campaign) — không có `error CS`. Cảnh báo `CS0414` (trường chỉ dùng trong Editor) có từ trước, vô hại. Không có thay đổi dở dang nào làm game lỗi khi chạy ngay.

### 1.4 Việc đang làm dở đúng lúc bị ngắt

**Bước 4 của Giai đoạn 1: dọn thư mục Unity boilerplate đi lạc — ĐÃ LÊN DANH SÁCH, CHỜ USER XÁC NHẬN, CHƯA XÓA GÌ.** Danh sách 16 mục (8 ở thư mục gốc repo + 8 trong `Game/Assets/FabricatedDawn/`): Assets rỗng, Library (103MB + 104MB, gitignore), Logs, UserSettings, Packages (manifest giống hệt `Game/Packages/manifest.json`), ProjectSettings boilerplate, `.vsconfig`, `FABRICATED-DAWN.sln` / `FabricatedDawn.sln` (+ các `.meta` tracked). 83 file tracked trong số đó đã nằm trong commit `1588b16` + backup zip. Bước kế tiếp: user xác nhận → xóa đúng danh sách → chạy Unity recompile, xác nhận asset DB sạch → commit riêng. Chi tiết danh sách đầy đủ nằm trong hội thoại phiên này; tóm tắt ở mục 8 bước 1.

Ngoài ra KHÔNG còn việc gì dở dang: mọi sửa đổi của Giai đoạn 1 đã commit (`a277bd9`, `292b709`) và mọi suite verification đã chạy lại xanh (mục 2).

### 1.5 Backup đã xác minh (an toàn để thao tác tiếp)

- `D:\FD_BACKUP_20261214\temp-reactive\` — bản copy thư mục temp Codex (`%TEMP%\FD-ReactiveHorror-20261214-043114`), 3460 file, 742.994.351 byte, `diff -rq` = 0 khác biệt.
- `D:\FD_BACKUP_20261214\project.zip` — 384.708.752 byte, 2097 entry (toàn repo kể cả `.git`, LOẠI TRỪ Library), đã kiểm đếm.
- Nhánh `backup/man7-8-wip-20261214` trỏ tới `1588b16` (snapshot trước hòa giải). KHÔNG push.

## 2. NHỮNG GÌ ĐÃ HOÀN THÀNH THẬT (đã tích hợp + đã chạy thử)

Tất cả kết quả dưới đây chạy trong project thật `Game/` bằng Unity batchmode ngày 2026-12-14, report lưu tại `Game/Assets/FabricatedDawn/Reports/` (commit `292b709`). Lưu ý quan trọng: **M7–M8 là Editor preview độc lập** (`Preview.asset`, `standaloneChapterPreview: 1`, checkpoint cách ly trong `persistentDataPath/ChapterPreviews`), CHƯA nối vào campaign `Game.asset` và CHƯA có trong Build Settings.

| Nhóm | Hạng mục | File/scene/commit | Tích hợp scene? | Chạy thử (kết quả) | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| A | Bố cục nhà M1–4 (phòng thờ, hành lang, điểm xoay, 2 phòng khôi phục) | `Chapters/Chapter01–04/*.asset`, commit `6f7f795`; docs/HANDOFF.md | Có (campaign chính) | Cấu trúc 7/7 + gameplay cũ 42/42 + Play Opening–M4 11/11 (`chapter-structure-checks.json`, `gameplay-checks.json`, `chapter-play-checks.json`) | Phiên này KHÔNG sửa M1–4; chỉ xác minh không hồi quy |
| A | Kiểm tra đồ thị/nội dung scene | `AdventureValidator` (Runtime), `CampaignVerification.cs`, `SceneArtVerification.cs` (Editor) | Công cụ Editor | 7/7 cấu trúc, 4/4 art lock | Không có class tên "HouseMap" riêng — phòng là dữ liệu trong AdventureDefinition; nếu yêu cầu gốc nhắc "HouseMap" thì đó là tên gọi khác của hệ room graph này (KHÔNG CHẮC ý định gốc) |
| B | PRESENT/PAST + cửa M4 | `StoryState.cs:7,146-156` (`WorldPhase`, `OpenPastDoor`), `AdventureSession.cs`; M7/8 vào thẳng PastEnclosed + sanctuary Broken (`AdventureHorror.cs:22-28`) | Có | Tour M7/M8/integration xác nhận trạng thái đầu vào | Cửa M4 thuộc campaign chính, đã kiểm trong Play Opening–M4 |
| C | Hộp gỗ P7.1 (minigame 3 giai đoạn: ray trượt → cánh hoa → nắp) | `Chapter07/P7.1_WoodBox.asset` (GUID 8635bfeb…), `WoodBoxDefinition.cs`, `AdventureWoodBox.cs`, `CaseFileAdventureUI.WoodBox.cs`, hotspot `M7_WOOD_BOX` kind 10 trong `Chapter07.asset`; commit `a277bd9`+`292b709` | Có (scene Chapter07.unity qua dữ liệu chapter) | **WoodBox Play 7/7** (`wood-box-play-checks.json`): inspect đáy, ghi chú riêng, ray chặn đúng, checkpoint giữ vị trí ray/cánh, nắp mở 1 lần, cue bé, tương thích save cũ | Không có class "MinigameBase" chung — hộp gỗ là partial class UI riêng + runtime `AdventureWoodBox`. Nếu yêu cầu gốc muốn khung MinigameBase tổng quát: CHƯA LÀM |
| C | Puzzle M7 (khóa tủ/chìa, băng cassette, trình tự 3 cái chết, dao) + M8 (hành lang lặp, 3 neo ảnh/bát/hồ sơ) | `Chapter07.asset`, `Chapter08.asset`, `AdventureSession.cs`, `CaseFileAdventureUI.Evidence.cs` | Có | M7 Play **17/17**, M8 Play **12/12**, tích hợp M7→M8→Good **29/29** | Puzzle suy luận là bảng chọn nguồn + đáp án (evidence board), không phải bấm nút chữ suông |
| D | 16 tài liệu đọc được, nhiệm vụ, phụ đề | `Chapter07/InvestigationDocuments.json`, `PreviewSettings.asset` (initialObjective + objectiveUpdates + woodBox), caption trong `HorrorProfile.asset` | Có | Tour kiểm đọc toàn trang, 3 cỡ chữ, zoom, ghi manh mối riêng, đổi trang cassette, mục Nhiệm vụ trong sổ | Chữ Unity (không ảnh chữ); font Patrick Hand OFL |
| E | Suy luận + sổ manh mối | 9 bảng suy luận (evidencePuzzle trong chapter asset), `CaseFileAdventureUI.Evidence.cs`, journal (Đã biết/Chưa biết/Nhiệm vụ, marginalia 1 lần) | Có | 17/17 + 29/29 gồm ca nộp sai nguồn bị từ chối, gợi ý 3 mức tự mở | Kết luận chỉ hiện sau khi nộp đúng |
| F | Kinh dị dữ liệu + truy đuổi M8 | `AdventureHorror.cs`, `AdventureHorrorProfile.cs`, `AdventureEncounter.cs` (Patrol/Investigate/Warning 4s/Pursue/Search/Staggered/Caught), `Chapter07/HorrorProfile.asset` (27 event), `CaseFileAdventureUI.Horror.cs` | Có | Hồ sơ kinh dị **31/31** (`horror-rules.json`); tour: cảnh báo 4s, dao 28s, bị bắt→Retry khôi phục toàn checkpoint, jumpscare duy nhất phòng ảnh | Tên hệ thống là AdventureHorror/AdventureEncounter, KHÔNG phải "HorrorDirector" |
| G | Asset tích hợp | Vault ZIP (fd-005/006/067/069/073…), âm ZIP thư mục `new` (13 WAV + 6 WAV xử lý lại trong `Chapter07/HorrorAudio`), lớp ImageGen tự tạo: `father-vest.png`, `drawer-ajar.png`, `broken-incense.png` (HorrorArtwork), `father-apparition.png`, `family-release.png`, `incense-wisps.png` (Chapter08/Artwork), 10 PNG `WoodBoxArt`, `InvestigationArt`; `nam-journal.png` chuyển WebP→PNG từ ZIP nhân vật | Có (gắn hotspot/layer/profile, GUID đã xác minh tồn tại) | Tour render + `SceneArtVerification` 4/4; PNG/meta khớp SHA-256 | Provenance + prompt từng lớp: docs/CHAPTER07_08_HORROR.md và CHAPTER07_08_INVESTIGATION.md |
| H | Checkpoint/lưu | `CheckpointCodec`/`StorySession` (StoryState.cs), `CheckpointStore.cs` (atomic .tmp+File.Replace+.bak), `StoryState.woodBox` + `encounterCheckpoint`, contentId `fabricated-dawn-rush-four-v1` | Có | Tour: Continue giữ ray/cánh/nắp, Retry sau bị bắt khôi phục đủ cờ/dread/túi/neo, save cũ tương thích | Preview dùng checkpoint cách ly — save người chơi thật không bị đụng |

Sửa thêm trong phiên này (commit `292b709`): (1) `H7_WOOD_BOX_OPEN` thêm bước thở 2,2s — trước đó caption bé bị `FinishHorror` xóa ngay trong frame; (2) `H7_FEVER_CHILD` → `storyCue: 1` để cue bắt buộc không bị cooldown 45s che sau cue hộp gỗ; (3) 3 lỗi cú pháp USS `scale: .69/.72/.93` → `0.69/0.72/0.93` (CaseFileOverrides.uss:171,242,345) — hết warning import.

## 3. VIỆC LÀM DỞ DANG (có gì / thiếu gì / vì sao dừng / cách hoàn tất)

### 3.1 Dọn boilerplate đi lạc (Bước 4 Giai đoạn 1) — cổng chờ user

- **Có**: danh sách 16 mục đã liệt kê và trình user; 83 file tracked đã nằm trong `1588b16` + project.zip; xác minh không code/doc/tool nào tham chiếu các thư mục này; manifest ở Packages đi lạc giống hệt `Game/Packages/manifest.json`.
- **Thiếu**: xác nhận của user. Quy tắc phiên: "Liệt kê chính xác thứ sẽ xóa, chờ tôi xác nhận rồi mới xóa." User chuyển sang yêu cầu bàn giao trước khi xác nhận.
- **Vì sao dừng**: đúng cổng quy định, không phải lỗi kỹ thuật.
- **Hoàn tất theo thứ tự**: (1) xin xác nhận danh sách 16 mục; (2) xóa đúng danh sách (không mở rộng); (3) chạy Unity batchmode recompile xác nhận asset DB sạch; (4) commit riêng phần xóa. Library (~207MB, gitignore, không trong zip) là cache tái tạo được — xóa là an toàn nhưng vẫn phải nằm trong xác nhận.

### 3.2 childTrust / childHarmed / H8_CHILD_DECOY — code có, gameplay chưa nối

- **Có**: trường `childTrust`/`childHarmed` trong StoryState; event `H8_CHILD_DECOY` trong HorrorProfile.asset; kiểm tra childHarmed trong điều kiện Good ending; tint phòng yên theo childHarmed (CaseFileAdventureUI.Horror.cs:219).
- **Thiếu**: KHÔNG có chỗ nào trong runtime gán childTrust/childHarmed (không hotspot, không lựa chọn hội thoại nào tác động). H8_CHILD_DECOY vì thế không thể kích hoạt trong gameplay thật; nhánh "làm hại đứa bé" của Good ending luôn vacuous.
- **Vì sao dừng**: ngoài phạm vi Giai đoạn 1 (chỉ bảo toàn + hòa giải + sửa bug). Đây là quyết định thiết kế nội dung cần user duyệt.
- **Hoàn tất**: thiết kế tương tác với đứa bé ở M7 (tin/giúp → childTrust; phản bội → childHarmed), nối flag vào điều kiện event và ending, thêm tour kiểm 2 nhánh. Cần xác nhận kịch bản trước khi viết.

### 3.3 Giọng chồng trong cassette — chỉ có transcript

- **Có**: tài liệu cassette đọc được (chữ), tour kiểm đổi trang.
- **Thiếu**: file thu âm giọng người chồng; docs ghi rõ là transcript thay lời thoại. KHÔNG CHẮC user có muốn thu âm thật hay giữ chữ.
- **Hoàn tất**: nếu cần audio — thu/tạo clip, gắn vào tài liệu cassette qua UI, chạy lại tour M7. Cần user quyết định trước (quy tắc: không thêm audio khi chưa được duyệt phạm vi).

### 3.4 M7–M8 chưa vào campaign chính / build

- **Có**: Preview.asset độc lập chạy đủ M7→M8→Good trong Editor; cơ chế gộp chapter trong memory đã tồn tại cho M1–4 (giữ ID phòng/item/clue dùng chung và checkpoint).
- **Thiếu**: chapter 07/08 chưa nối vào `Chapters/Game.asset`; không có trong Build Settings; chưa có chuyển tiếp M4→(M5–6 chưa làm)→M7. True Ending và M5–6 hoàn toàn chưa làm.
- **Vì sao dừng**: AGENTS.md khóa nội dung đã duyệt; nối campaign là thay đổi lớn cần phê duyệt phạm vi + thiết kế M5–6 hoặc cầu nối.
- **Hoàn tất**: quyết định lộ trình (M5–6 hay cầu nối trực tiếp) → mở rộng campaign gộp in-memory → kiểm tra tương thích save `fabricated-dawn-rush-four-v1` → CampaignVerification + CampaignPlayVerification trên checkpoint cách ly.

## 4. CHƯA BẮT ĐẦU

- M5–M6 (nội dung, scene, asset) — chưa có gì.
- True Ending — chưa có gì.
- Build/phát hành (Build Settings chỉ có Opening + M1–4; chưa build player lần nào trong các phiên này — KHÔNG CHẮC các phiên trước có build hay không).
- Khung MinigameBase tổng quát (nếu yêu cầu gốc hiểu theo nghĩa đó) — chỉ có hộp gỗ bespoke.
- Localization ngoài tiếng Việt; cài đặt accessibility ngoài "Giảm nhấp nháy/rung" + 3 thanh âm lượng của M7–8.
- Kiểm thử trên máy người chơi thật (mọi kết quả là Editor batchmode tour tự động; cảm giác nhịp độ/âm lượng thực tế CHƯA CHẠY THỬ với người thật).

## 5. TỰ KIỂM — CÁC CHỖ TÔI/HỆ THỐNG TỪNG BÁO THỪA

Nguyên tắc: thà nhận thiếu còn hơn báo thừa.

1. **Số liệu trong docs Codex đã cũ**: docs/CHAPTER07_08_*.md ghi các bộ 24/24, 27/27, 12/12, 10/10; số THẬT sau phiên này là integration 29/29, horror-rules 31/31, M7 17/17, M8 12/12, woodbox 7/7. Docs chưa được cập nhật (không sửa vì quy tắc docs-only của nhiệm vụ hiện tại chỉ cho phép HANDOVER.md). Đừng tin số trong docs cũ.
2. **"Chạy được" ≠ "đã ship"**: mọi tour M7–8 chạy trên preview Editor với checkpoint cách ly. Không được diễn giải thành "M7–8 đã vào game hoàn chỉnh". Campaign chính vẫn chỉ Opening + M1–4.
3. **Good ending hiện tại là điều kiện chưa đủ nghĩa**: nhánh childHarmed luôn false vì không gameplay nào gán (mục 3.2). Báo "Good ending đã xong" là báo thừa nếu hiểu đủ thiết kế gốc; chỉ đúng nghĩa "luồng điều kiện hiện có chạy pass".
4. **Suite phát 27 cue audio riêng của Codex**: phiên này KHÔNG chạy lại độc lập suite đó (đã chạy 8 suite khác bao phủ quy tắc + tour). Trạng thái suite đó: KHÔNG CHẮC.
5. **Báo cáo kiểm toán đầu phiên (read-only)** từng dựa một phần vào docs Codex; các mục dựa docs mà không đối chiếu code đã được đánh dấu trong báo cáo đó. Những con số ở mục 2 tài liệu này đều từ report JSON chạy thật, không từ docs.
6. **Trong phiên sửa bug**, có lúc tôi tưởng sửa runtime `AdventureHorror.Commit` (bỏ cooldown cho storyCue) là xong — thực ra gây hồi quy M8 phase-4 (retry checkpoint lệch). Đã HOÀN NGUYÊN runtime và sửa bằng dữ liệu (H7_FEVER_CHILD storyCue:1). Bài học ghi ở bẫy 6.2. Không có thay đổi runtime nào còn sót.

## 6. BUG / RỦI RO / BẪY ĐÃ BIẾT (xếp hạng: hỏng chạy > sai yêu cầu lõi > thiếu nội dung > thẩm mỹ)

### 6.1 BẪY CRLF × ART_LOCK (cao — làm hỏng verification, dễ tái phạm)

`core.autocrlf=true`, không có `.gitattributes`, hash trong `docs/ART_LOCK.json` tính trên byte **LF**. Bất kỳ `git checkout/restore/reset` nào chạm 19 file `Art/RushFour/*.png.meta` sẽ viết lại CRLF → `SceneArtVerification` fail "GUID/import changed". Hiện working tree đã là LF (khớp lock 19/19) nhưng git coi là stat-dirty. Cách xử lý khi tái diễn: strip `\r` bằng script (như đã làm phiên này), KHÔNG commit lại CRLF, KHÔNG restore từ git. Cân nhắc lâu dài: thêm `.gitattributes` đánh dấu các meta này `-text` (cần user duyệt vì đổi cấu hình repo).

### 6.2 BẪY storyCue × cooldown × M8 retry-equality (cao — đã cắn một lần)

`AdventureHorror.Next()`: storyCue bỏ qua cooldown 45s, nhưng `Commit()` vẫn set `lastExplorationHorror` cho MỌI trigger khác Encounter, kể cả storyCue. Đừng "sửa" cho storyCue không set cooldown — đã thử, làm M8 phase-4 fail: cue `H8_CALL_AT_FOYER` (`checkpointAfter: 0`) nổ trong memory sau lần lưu đĩa cuối → checkpoint đĩa ≠ checkpoint memory khi so sánh retry. Cách đúng: phân loại cue bắt buộc thành `storyCue: 1` trong dữ liệu (đã làm với H7_FEVER_CHILD). Quy tắc: cue story quan trọng = storyCue:1; cue exploration tùy chọn để storyCue:0 và chấp nhận cooldown.

### 6.3 BẪY checkpointAfter:0 (trung bình)

Cue có `checkpointAfter: 0` chỉ tồn tại trong memory cho tới lần Save kế tiếp. Mọi so sánh checkpoint đĩa/memory trong tour phải tính tới điều này (xem 6.2). Khi thêm cue mới, chọn checkpointAfter có chủ đích.

### 6.4 BẪY caption một bước (trung bình — đã sửa, dễ tái phạm khi thêm event)

`UpdateHorrorSequence(0)` chạy hết các bước delay-0 rồi `FinishHorror` → `ClearHorrorPresentation` xóa caption NGAY trong frame. Mọi HorrorEvent có caption PHẢI có bước cuối delay > 0 (thở). H7_WOOD_BOX_OPEN đã thêm bước 2,2s; các event khác trong profile đã có sẵn. Kiểm tra điều này khi soạn event mới.

### 6.5 Thiếu nội dung / sai nghĩa thiết kế (trung bình)

childTrust/childHarmed/H8_CHILD_DECOY chết (3.2); giọng chồng cassette chỉ transcript (3.3); M5–6 + True Ending chưa có (4); M7–8 chưa vào campaign/build (3.4). Không phải bug crash nhưng là khoảng cách so với thiết kế đầy đủ.

### 6.6 Rủi ro vận hành (trung bình)

- Save người chơi thật ở `%USERPROFILE%\AppData\LocalLow\4KoQ\Fabricated Dawn\`. Tour verification PHẢI dùng checkpoint cách ly (UseVerificationCheckpointDirectory / SessionState keys) — đừng chạy tay rồi lưu đè save thật.
- Unity batchmode: chỉ chạy MỘT tiến trình một lúc (khóa Library). Task notification báo exit 0 không phản ánh exit của Unity — luôn đọc `UNITY_EXIT=` trong file output.
- `LegacySceneEntry` redirect Play từ scene cũ sang Chapter01/Opening — giữ nguyên, đừng gỡ.
- `CampaignSetup.Migrate` một lần, từ chối ghi đè campaign hiện có; `RushFourSetup`/`Data/DemoFour` là legacy, KHÔNG dùng để tái tạo chapter đã duyệt.
- USS: selector phải có tiền tố `.fd-rush` (sinh từ contentId); cặp scale phải viết `0.69` chứ không `.69` (parser warning).

### 6.7 Thẩm mỹ / nhỏ

- `CS0414` warnings (trường chỉ dùng trong Editor) — vô hại.
- Font/placeholder art M1–4 là khóa (ART_LOCK + AGENTS.md); đừng regenerate background cho thay đổi ánh sáng — palette Day/Night/Past nằm trong CaseFileAdventureUI.Art.cs.
- Docs Codex số liệu cũ (5.1).

## 7. QUYẾT ĐỊNH THIẾT KẾ ĐÃ KHÓA + CÁCH CHẠY

### 7.1 Đã khóa (không tự đổi)

- ContentId `fabricated-dawn-rush-four-v1` — giữ để tương thích save. Chapter gộp CHỈ trong memory.
- Art/layout M1–4 + palette Day/Night/Past; `docs/ART_LOCK.json` khóa 19 background + GUID. Google Docs nguồn là read-only.
- Không thêm story/art/audio/package/publish khi chưa được duyệt phạm vi (AGENTS.md).
- Runtime package hoạt động là 0.2.0 (`Game/Packages/com.4koq.fabricated-dawn`); toolkit template 0.1.0, `Development/LegacyScenes`, `archive/` là liệu cũ.
- Quy ước horror: storyCue semantics như 6.2; event cần bước thở (6.4); jumpscare duy nhất ở phòng ảnh M8; Retry = Load() từ đĩa (CaseFileAdventureUI.Finale.cs:77-79).
- Naming: phòng `M7_*`/`M8_*`/`ROOM_*`; puzzle `P7_1_WOOD_BOX`, `M7_*`, `M8_*`; event `H7_*`/`H8_*`; flag `horror:<id>`, `horror-visit:<room>`, `pickup:<item>`, `interaction:<hotspot>`, `dialogue:<id>`. Hotspot kind: 0 Inspect, 1 Pickup, 2 UseItem, 4 Talk, 5 Travel, 6 EvidencePuzzle, 7 GoodEnding, 8 Examine, 9 BadEnding, 10 WoodBox.

### 7.2 Cách chạy

- Unity **6000.6.6f1**, editor `D:\sos\6000.6.6f1\Editor\Unity.exe`. Project = thư mục `Game/` (KHÔNG phải gốc repo).
- Scene vào: `Game/Assets/FabricatedDawn/Chapters/Opening/Opening.unity`. Play bình thường trong Editor sẽ qua redirect LegacySceneEntry.
- Preview M7/M8 (Editor-only): mở `Chapters/Chapter07/Preview.asset` / Chapter08 tương ứng; menu `Tools/Fabricated Dawn/...` có các mục mở/chạy preview và verification (ví dụ `Tools/Fabricated Dawn/Game/Kiểm tra hồ sơ kinh dị Màn 7–8` → ChapterHorrorVerification).
- Verification batchmode (chạy tuần tự, một tiến trình):
  `Unity.exe -batchmode -projectPath <repo>/Game -executeMethod FabricatedDawn.CaseFile.Editor.<Class>.<Run> -logFile <log>` — các class: WoodBoxPlayVerification, Chapter07PlayVerification (Run/RunIntegration/RunWoodBox), Chapter08PlayVerification, ChapterHorrorVerification, CampaignVerification, CampaignPlayVerification, SceneArtVerification, WoodBoxReviewCapture.StaticVerification (thêm `-quit`). Tour Play tự `EditorApplication.Exit(0/1)`; đọc exit code từ log/output, không từ shell wrapper.
- Report JSON: `Game/Assets/FabricatedDawn/Reports/`. Report tạm của verification: `%TEMP%\FabricatedDawn-*`.
- Save thật: `%USERPROFILE%\AppData\LocalLow\4KoQ\Fabricated Dawn\` — không đụng khi test.

### 7.3 Nguồn asset (tóm tắt, chi tiết trong docs/CHAPTER07_08_HORROR.md & _INVESTIGATION.md)

- Vault ZIP: nền/đạo cụ fd-005/006/067/069/073…; `nam-journal.png` convert WebP→PNG từ ZIP nhân vật.
- Audio: ZIP thư mục `new` (13 WAV) + 6 WAV xử lý lại → `Chapter07/HorrorAudio`.
- ImageGen tự tạo (prompt ghi trong docs): HorrorArtwork `father-vest/drawer-ajar/broken-incense.png`; Chapter08/Artwork `father-apparition/family-release/incense-wisps.png`; 10 PNG `Chapter07/WoodBoxArt`; `InvestigationArt`.
- Font Patrick Hand (OFL). Unity int[] trong YAML là hex blob có hậu tố 'i' (ví dụ petalOrder [0,3,1,2]).

## 8. BƯỚC TIẾP THEO ĐỀ XUẤT (≤10, theo thứ tự) + CÂU HỎI CHO USER

1. **[nhỏ] Xác nhận & xóa boilerplate (cổng đang chờ)** — hoàn tất Bước 4 Giai đoạn 1: user duyệt danh sách 16 mục → xóa → Unity recompile xác nhận asset DB sạch → commit riêng. Lý do đầu tiên: nền repo sạch, tránh AI sau import nhầm project sai. Phụ thuộc: xác nhận user.
2. **[nhỏ] Cập nhật số liệu docs Codex** (29/29, 31/31, 17/17, 12/12, 7/7) và ghi chú bẫy 6.1–6.4 vào docs/HANDOFF.md. Lý do: nguồn sự thật duy nhất cho phiên sau. Phụ thuộc: user cho phép sửa docs.
3. **[nhỏ] Chống tái diễn CRLF** — đề xuất `.gitattributes` cho 19 meta ART_LOCK (`-text`), chạy lại SceneArtVerification. Phụ thuộc: user duyệt đổi cấu hình repo.
4. **[vừa] Thiết kế & nối childTrust/childHarmed** (3.2) — chốt kịch bản tương tác đứa bé với user → gán flag trong runtime → kích hoạt H8_CHILD_DECOY + nhánh Good ending → thêm tour 2 nhánh. Lý do trước puzzle mới: đây là khoảng trống nghĩa thiết kế trong nội dung ĐÃ có.
5. **[vừa] Quyết định cassette audio** (3.3) — user chọn giữ transcript hay thu giọng; nếu thu: tạo clip, gắn UI, chạy lại tour M7.
6. **[lớn] Lộ trình M5–6 / cầu nối M4→M7** — cần user chốt kịch bản trước; sau đó mới nối M7–8 vào campaign in-memory, giữ contentId + checkpoint, chạy CampaignVerification + CampaignPlayVerification trên checkpoint cách ly.
7. **[lớn] True Ending** — chỉ sau khi 4 và 6 xong (phụ thuộc childHarmed có nghĩa + campaign nối).
8. **[vừa] Build player thử** — thêm scene cần thiết vào Build Settings SAU khi campaign nối xong; build thử và chơi tay để đo nhịp độ/âm lượng thật (mọi thứ hiện chỉ pass tour tự động).
9. **[nhỏ] Playtest người thật M7–8 preview** — nhờ người chơi thử cảm giác kinh dị/âm lượng; chỉnh volume/pacing theo phản hồi (không đổi semantics 6.2).
10. **[nhỏ] Dọn report tạm & log %TEMP%** của các phiên verification (chỉ file do phiên tạo, không đụng save).

### Câu hỏi cần user trả lời

- Q1: Xác nhận xóa danh sách 16 mục boilerplate (Bước 4)? Library ~207MB có xóa cùng không?
- Q2: Kịch bản đứa bé ở M7 thế nào để childTrust/childHarmed có nghĩa? H8_CHILD_DECOY nên kích hoạt ra sao?
- Q3: Cassette giữ transcript chữ hay cần giọng đọc thật?
- Q4: M5–6 làm nội dung gì, hay dùng cầu nối ngắn M4→M7 để ship trước?
- Q5: Có được phép sửa docs (HANDOFF/CHAPTER07_08_*) để cập nhật số liệu và bẫy không?
- Q6: Có duyệt thêm `.gitattributes` cho 19 meta khóa art không?

---

## Phụ lục — cập nhật Giai đoạn 2A (2026-12-14, phiên tiếp nối)

- **Bước 1 đã đóng** (user duyệt Q1/Q5/Q6): `9e3866c` xóa 85 file boilerplate gồm Library; `8f6d46b` thêm `.gitattributes` `-text` cho đúng 19 meta ART_LOCK; `6de60c9` cập nhật docs số liệu thật và ghi 4 bẫy vào docs/HANDOFF.md. Cổng "chờ xác nhận xóa" ở mục 1.4 không còn hiệu lực.
- **Bước 2 xong**: `09c35a5` tách MinigameBase (Open/Close/SaveState/LoadState/OnSolved/OnWrongAttempt/Hint) + MinigameDefinition ScriptableObject; hotspot kind `Minigame = 11` (0–10 giữ nguyên); hộp gỗ chuyển sang khung chung và chạy lại 7/7.
- **Bước 3 xong**: Lock Pick P7.2 (`P7.2_ArchiveLock.asset`, `LockPickMinigame`, `CaseFileAdventureUI.LockPick.cs`) thay ổ khóa 1 click của `M7_ARCHIVE_LOCK`; 4 chốt, chốt thứ ba kẹt sau chốt thứ hai; chốt đã đặt lưu trong `StoryState.lockPicks`; 5 ảnh thật trong `Chapter07/LockPickArt`; kẹp tóc thép thay chìa (`M7_STUDY_KEY` giữ id). Tour mới `LockPickPlayVerification` 7/7 gồm đường sai, đường đúng, checkpoint giữ chốt và save cũ.
- **Verification chạy lại toàn bộ trong phiên tiếp nối, 9/9 UNITY_EXIT=0**: lockpick 7/7, woodbox 7/7, M7 17/17, M8 12/12, integration 29/29, horror 31/31, structure 7/7 + gameplay 42/42, art 4/4, campaign play 11/11. Report mới chép vào `Game/Assets/FabricatedDawn/Reports/`.
- **Cổng đang chờ**: user chơi thử Lock Pick và duyệt cảm giác trước khi làm minigame kế tiếp. Ghi chú cảm giác: `leverCue` và `slipCue` hiện dùng chung `cassette_bam_nut.wav` (cue có sẵn) — ứng viên thay âm riêng sau playtest.
- `HANDOVER_UNCOMMITTED.patch` 0 byte (không có thay đổi nội dung chưa commit tại thời điểm tạo); giữ làm dấu vết.

---
*Hết tài liệu bàn giao. Mọi mục 1–8 đã ghi đủ, không có mục "CHƯA KỊP GHI".*