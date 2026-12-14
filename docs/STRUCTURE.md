# Cấu trúc dự án

Tổ chức lại ngày 05/12/2026 để chỉ còn một project Unity chính dễ nhận diện. Nguồn và các file `.meta` của Game giữ nguyên khi chuyển thư mục; bản cũ được lưu lại.

```text
Project Dawn/
  Game/                     project Unity chính
    Assets/
      FabricatedDawn/       Chapters, art và UI/code của nhóm
      HorrorCaseFile/       gói UI bên thứ ba
      UI Toolkit/           theme và settings Unity
    Packages/               package/runtime và dependency
    ProjectSettings/        cấu hình Unity
  docs/                     tài liệu đang dùng
  tools/
    fabricated-dawn-assistant/  plugin Codex và starter template 0.1.0
    releases/               gói 0.1.0 cũ
  references/environment/
    architecture/
    furniture/
    props/
  tests/                    test plugin/installer
  archive/
    toolkit-prototype/      project scaffold 0.1.0 trước đây
    verification/           báo cáo/log lịch sử
    docs/                   kế hoạch cũ
    local/                  cache IDE cũ, không đưa lên Git
```

## Đường dẫn cũ và mới

| Trước | Sau |
| --- | --- |
| `FabricatedDawn/` ở root repo | `Game/` |
| `UnityProject/` | `archive/toolkit-prototype/` |
| `fabricated-dawn-assistant/` | `tools/fabricated-dawn-assistant/` |
| `Environmental_Objects_Reference/` | `references/environment/` |
| `Enviromental_Architecture`, `Furniture`, `Props` trong kho tham khảo | `architecture`, `furniture`, `props` |
| `verification/plugin-checks.mjs` | `tests/plugin-checks.mjs` |
| Các file còn lại trong `verification/` | `archive/verification/initial-toolkit/` |
| `docs/verification/` | `archive/verification/demo-2026-11-27/` |

Các đường dẫn **bên trong Unity** như `Assets/FabricatedDawn/...` và GUID không đổi; không thay chúng thành `Assets/Game/...`.

## Bản cũ trong workspace chat

Workspace `C:\Users\Admin\Documents\ChatGPT\Fabricated dawn` trước đây cũng chứa một clone cũ. Các file cũ và lịch sử Git của clone đó nằm cùng nhau trong `archive/previous-workspace/` của workspace này; đó không phải thư mục archive của repo ở ổ F. File bàn giao và hướng dẫn mở game vẫn đặt ở đầu workspace. Các ảnh kiểm tra trước đây nằm trong `archive/previous-workspace/verification/`.

Bản sao trước khi tổ chức, manifest hash và báo cáo đối chiếu nằm ở `worklogs/2026-12-05-folder-reorganization/` trong workspace chat. Hai file ZIP lưu source/evidence trước đổi cấu trúc; không bao gồm cache Unity Library/Temp/Obj. Cache vẫn được chuyển cùng thư mục project và không bị xóa.

## Chapter trong project Unity

`Game/Assets/FabricatedDawn/Chapters/` chứa `Game.asset`, `Opening/`, `Chapter01/`, `Chapter02/`, `Chapter03/`, `Chapter04/`, `Chapter05/`, `Chapter06/` và `Shared/`. Mỗi thư mục màn có scene `.unity` và nội dung `.asset` riêng. Xem [hướng dẫn chapter](CHAPTERS.md).

`Assets/FabricatedDawn/Scenes` cũ đã chuyển nguyên GUID sang `Assets/FabricatedDawn/Development/LegacyScenes`. Các scene đó được giữ để regression, tắt trong build; Opening là scene đầu tiên trong build hiện tại. Art và ID/save không đổi.

## Thư viện âm thanh

`Game/Assets/FabricatedDawn/Audio/` chứa Ambience, Spirits, UI, Items, Story và Unassigned. Các nhóm giữ phiên bản Original/New; Spirits/Bundle chứa 22 clip khác từ ZIP nguồn. Tổng 240 clip riêng biệt; sound bank ở `Audio/Settings/CaseFileSounds.asset` đã nối vào Mở đầu và Màn 1–4. Xem [SOUND.md](SOUND.md) để tra cue và điểm phát. Tra nguồn, hash và alias file trùng bằng `Audio/sound-manifest.json`; danh sách dễ xem ở `Audio/sound-catalog.csv`. Xem `Audio/README.md` trước khi gán sự kiện.

## Nhân vật và POV

`Game/Assets/FabricatedDawn/Art/Characters` chứa Bia/Bang/Bao (mỗi người 7 pose), Spirits/smiling-ghost.png và CharacterLibrary.asset dùng chung. `import-manifest.json` ghi nguồn/hash. Không copy asset theo từng chapter; Nam vẫn là POV. Bộ chuẩn bị đầy đủ và bản gốc giữ ở `references/characters/2026-12-06`. Runtime resolver ở `CaseFileAdventureUI.Characters.cs`; POV Vỗ Vai Ma ở `.Ritual.cs`, chỉ dịch/phóng UI 2D.

Màn 5–6 dùng Chapter05/Chapter06, item ký ức mới ở Chapters/Shared/Chapter56Items. ChapterFiveSetup/ChapterSixSetup giữ ID từ branch Chapter5; Chapter56Setup chỉ tạo phần mới và nối campaign. Không dùng generator legacy để ghi lại Màn 1–4.
