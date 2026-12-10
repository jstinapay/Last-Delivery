# Last Delivery — GAMEDEV final submission checklist

Maps this repository to `GAMEDEV+FINAL+OUTPUT+RUBRIC.pdf` (**Game Demo** option).

## Minimum game specifications

| Requirement | Status | Evidence |
| --- | --- | --- |
| 3D game, playable on PC | ✅ | Windows x64 build profile (`Assets/Settings/Build Profiles/Windows.asset`); verification build 10 Dec 2026: **Succeeded, 0 errors**, scenes `MainMenu` → `FinalDelivery`, ~141 MB player. Editor Play Mode also works from `MainMenu`. |
| Main menu | ✅ | Start Game / Settings / Exit Game (`Assets/Scripts/UI/MainMenu.cs`, `MainMenu` scene) |
| Pause menu | ✅ | Esc pauses with Resume / Restart / Settings / Main Menu (`MissionMenus.cs`, `FinalDelivery` scene) |
| Settings menu with configurable options | ✅ | Volume, look sensitivity, display mode; persisted with `PlayerPrefs` (`GameSettings.cs`, `SettingsMenu.cs`), reachable from main and pause menus |
| Exit confirmation modal | ✅ | Exit Game opens confirm/cancel dialog before quitting (`MainMenu.cs`) |
| At least 5 minutes of playtime | ✅ | ~2.75 km route with riding, a checkpoint wave fight, service-yard and roadworks encounters, and a delivery handoff |
| Only Unity Registry packages | ✅ | `Packages/packages-lock.json`: 11 registry + 52 built-in, no other sources |
| Third-party assets limited to environment/UI/audio/particles | ✅ | Gameplay code is project-authored in `Assets/Scripts`. Third-party content is models, textures, animation clips, UI art, and audio (Quaternius CC0, Kenney CC0, CC0/CC BY music and SFX) — see [asset inventory](../ASSET_INVENTORY.md) and credits in the [technical design](TECHNICAL_DESIGN.md). The Military Bike mesh terms are unverified and flagged there. |

## Submission requirements

| Item | Status |
| --- | --- |
| Technical design document (scripts + techniques/features) | ✅ [TECHNICAL_DESIGN.md](TECHNICAL_DESIGN.md) — feature table, all 34 scripts by folder, package and asset credits |
| Non-technical user manual | ✅ [USER_MANUAL.md](USER_MANUAL.md) — controls, route walkthrough, pause/settings/exit |
| Full gameplay recording, start to end | ⏳ **Pending** — to be recorded by the student and linked here / submitted with the output |
| Source on GitHub `main`, README describing the game | ✅ Pushed to `main` (this file ships with that commit); see [README](../README.md) |

## How to run

1. Clone with Git LFS (`git lfs pull`), open in Unity **6000.6.12f1** via Unity Hub.
2. Press Play in `Assets/Scenes/MainMenu.unity`, or select the **Windows** build profile and build for a Windows x64 player.

## Known issues

- One build warning: pre-baked collision is disabled on the `West escarpment` / `East escarpment` meshes. The current build succeeds; enable pre-baked collision in those meshes' import settings before a future Unity upgrade.
- Test scenes (`*Test.unity`, `SampleScene`) are development scenes and are excluded from the release build.
