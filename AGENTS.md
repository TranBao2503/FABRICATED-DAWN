# Working in this repository

- Active Unity project: `Game/`, Unity 6000.6.6f1. Entry scene: `Game/Assets/FabricatedDawn/Chapters/Opening/Opening.unity`.
- Read `docs/CHAPTERS.md`, `docs/HANDOFF.md` and `docs/STRUCTURE.md` before changing content.
- Opening and Chapter01–08 have independent scenes and chapter assets under `Assets/FabricatedDawn/Chapters`. Those chapter assets are now authoritative. `Chapters/Game.asset` references the chapter list and `Shared/GameSettings.asset`.
- `RushFourSetup` and `Data/DemoFour/RushDemo.asset` are legacy reference/generator data. They no longer generate the active chapters. `CampaignSetup.Migrate` is one-time and refuses to overwrite an existing campaign. Do not regenerate approved content from the old demo.
- Runtime combines chapters only in memory to preserve shared room/item/clue IDs and existing checkpoints. Keep content ID `fabricated-dawn-rush-four-v1` for save compatibility; chapter transitions must preserve full state and save location. Direct chapter previews are Editor-only.
- Verify with CampaignVerification and CampaignPlayVerification. The Play tour uses isolated checkpoints; preserve real player saves.
- `Development/LegacyScenes`, repo `archive/` and toolkit template 0.1.0 are old material, not the active game. Active runtime package is 0.2.0.
- Preserve Unity .meta/GUIDs, story IDs, current art/layout and user changes. The Google Docs source is read-only. Do not add story, art, audio, packages or publish without scope authorization.

- `LegacySceneEntry` redirects normal Editor Play from the old ChapterOne scene to Chapter01, and RushDemo/StoryDemo to Opening, then restores the previous Play start scene. Explicit legacy Rush UI regression tours bypass this redirect. Keep this guard so old scenes cannot reopen outdated hallway art during normal Play.

- Read docs/ART_DIRECTION.md before art/lighting changes. docs/ART_LOCK.json locks current backgrounds and GUIDs. Keep the shared Day/Night/Past palette in CaseFileAdventureUI.Art.cs across both floors and camera directions; do not regenerate backgrounds for lighting changes. Run SceneArtVerification after authorized art changes.

- Integrated fullgame keeps the local 2D ritual in CaseFileAdventureUI.Ritual.cs. Its UpdateRitualPov is called by the shared Update in .Horror.cs. Keep refusal separate from a tap and retain the three-second turn/fade sequence. IntegrationMergeSetup wires existing libraries and middle-chapter gates; it does not regenerate backgrounds.
