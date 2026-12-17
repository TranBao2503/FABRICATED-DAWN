# Fabricated Dawn — Art asset audit

Audit snapshot: 2026-12-17. This records the inventory before cleanup and the remaining `Art` tree after the confirmed ChapterOne cleanup.

## Summary

- Initial inventory: 571 filesystem entries including `Art.meta` — 228 content files and 343 `.meta` files.
- Current `Art` tree: 534 entries including `Art.meta` — 210 content files and 324 `.meta` files.
- Current content: 195 PNGs, 13 JSON files, one TTF, and one TXT license.
- All 210 current Art content files have a sidecar `.meta`; the 324 current `.meta` GUIDs are unique.
- No exact-byte duplicate was found among the current Art content files.
- The 24 image/meta pairs in [ART_LOCK.json](./ART_LOCK.json) still match their recorded hashes.
- All 211 original PNGs were reviewed visually. Serialized GUID references were scanned in Unity asset and code files under `Game/Assets` and `Game/Packages`.
- The 343-row [ART_ASSET_AUDIT.csv](./ART_ASSET_AUDIT.csv) accounts for all 228 original content files and all 343 original `.meta` GUIDs, including removed and relocated entries.

## Image classification

`ASSET_APPROVED` and `ASSET_ACTIVE` can overlap.

| Classification | Count | Evidence |
| --- | ---: | --- |
| ASSET_ACTIVE | 108 PNGs | Referenced by current chapter/settings assets, or loaded by the ghost-aura Resources path |
| ASSET_APPROVED | 25 PNGs | 24 locked RushFour backgrounds, plus the user-confirmed `woman-reflection` scene depiction |
| ASSET_OLD_DEMO remaining in Art | 0 | The confirmed ChapterOne demo images were removed or relocated as described below |
| ASSET_DUPLICATE | 0 | No exact duplicates; no other semantic duplicate was certain enough to remove |
| ASSET_UNCERTAIN | 86 PNGs | No current chapter reference, indirect-only reference, or unclear future use |

The approved count includes 24 backgrounds that are also active. `woman-reflection` is approved by the user but has no serialized GUID reference in the current project scan.

| Art subtree | PNGs | Active | Approved-only | Uncertain |
| --- | ---: | ---: | ---: | ---: |
| [AssetVault](../Game/Assets/FabricatedDawn/Art/AssetVault/) | 102 | 23 | 0 | 79 |
| [Chapter07](../Game/Assets/FabricatedDawn/Art/Chapter07/) | 49 | 47 | 0 | 2 |
| [Chapter08](../Game/Assets/FabricatedDawn/Art/Chapter08/) | 5 | 4 | 0 | 1 |
| [Characters](../Game/Assets/FabricatedDawn/Art/Characters/) | 14 | 9 | 1 | 4 |
| [Items](../Game/Assets/FabricatedDawn/Art/Items/) | 1 | 1 | 0 | 0 |
| [RushFour](../Game/Assets/FabricatedDawn/Art/RushFour/) | 24 | 24 | 0 | 0 |
| **Total** | **195** | **108** | **1** | **86** |

The AssetVault's 79 uncertain PNGs include 73 with no serialized reference and six linked only through RUSH/Sandbox data whose current campaign use is unconfirmed. Chapter07 has two unreferenced PNGs; Chapter08 has one (`father-apparition`); Characters has three unreferenced Legacy apparition sprites and `nam.png`. They were retained for review, not presumed obsolete.

The referenced [PatrickHand-Regular.ttf](../Game/Assets/FabricatedDawn/Art/Chapter07/InvestigationArt/PatrickHand-Regular.ttf) is active through [FinaleSettings.asset](../Game/Assets/FabricatedDawn/Chapters/Shared/FinaleSettings.asset); its adjacent license file remains with it.

## Female apparition decision

The user confirmed that [uncanny-mother-door.png](../Game/Assets/FabricatedDawn/Art/Characters/Ghosts/uncanny-mother-door.png) and [woman-reflection.png](../Game/Assets/FabricatedDawn/Art/Characters/Ghosts/woman-reflection.png) are two scene-specific depictions of the same approved design. Both are retained; they are not duplicates. `uncanny-mother-door` is referenced by FinaleSettings and HorrorProfile. The other unreferenced candidate images — [mother-past.png](../Game/Assets/FabricatedDawn/Art/Characters/Ghosts/Legacy/mother-past.png) and [fd-067](../Game/Assets/FabricatedDawn/Art/AssetVault/Horror/fd-067_bong-nguoi-phu-nu/01_goc-chinh.png) — remain untouched pending a separate decision.

## ChapterOne cleanup performed

The original `Art/ChapterOne` contained 17 PNGs. Its README and generation manifest identified the batch as first-demo art and described the student portraits as temporary.

- Removed these 15 unused PNGs together with their own sidecars: `alley`, `bang`, `bao`, `bathroom`, `bathroom-night`, `bedroom`, `bedroom-night`, `bia`, `hall`, `hall-night`, `kitchen`, `living`, `living-night`, `shrine`, and `yard`.
- Checked the 15 removed GUIDs against serialized project text; none remain referenced.
- Moved `rice-bowl.png` and its `.meta` to [Development/Fixtures](../Game/Assets/FabricatedDawn/Development/Fixtures/). Its GUID is unchanged and remains referenced by `PreSplitCampaign.asset`.
- Moved `woman-reflection.png` and its `.meta` into [Characters/Ghosts](../Game/Assets/FabricatedDawn/Art/Characters/Ghosts/), preserving its GUID.
- Moved the old README and generation manifest, with their `.meta` files, to the existing [archive/docs](../archive/docs/) directory.
- Removed the now-empty ChapterOne folder and its folder `.meta` together. No `.meta` was removed separately.

No background image or `ART_LOCK.json` entry was changed. No other Art assets were moved or deleted.

## Organization proposal (not yet applied)

Use one canonical shared-character location, one shared-items location, and chapter-owned folders beneath `Art/Chapters/ChapterNN`. Keep cross-chapter props in Shared, and keep the locked RushFour environment paths unchanged unless a separately validated path migration is authorized. Keep AssetVault entries with unresolved status separate from production sources; do not bulk-move that collection into a new archive folder.

The remaining AssetVault/Chapter07/Chapter08 consolidation was not performed in this pass: Unity could not be opened as a targetable UI window, so Editor import, scene, prefab, Missing Reference, and Missing Script checks could not be completed. Static GUID/meta checks passed, but they are not a substitute for the requested Unity verification.

An unrelated worktree edit to [AdventureEncounter.cs](../Game/Packages/com.4koq.fabricated-dawn/Runtime/AdventureEncounter.cs) appeared during this task and was left untouched.
