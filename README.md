# Last Delivery

[Video Demo](https://youtu.be/N7MEtR7cN54)

Last Delivery is a single-player 3D survival-action demo for Windows. Ride a motorcycle carrying the survivor camp's ammunition through a zombie-infested highway. Dismount to clear the military checkpoint, secure the service yard, and reopen the roadworks. Bring the loaded bike into the marked delivery zone to hand off the crate.

- 3D delivery run along a ~2.75 km highway: ride, dismount, and fight for the crate handoff.
- Full menu set with real options: main menu, pause menu (Esc), settings for volume / look sensitivity / display mode (saved between launches), and an exit confirmation dialog.
- Keyboard and mouse controls; a complete run takes well over five minutes.

## Play on Windows

Extract the Windows x64 build, keep the extracted files together, and run **Last Delivery.exe**. Select **Start Game**. **Settings** lets you adjust master volume, look sensitivity, and display mode. **Exit Game** opens a confirmation dialog.

- **On foot.** WASD to move, mouse to look, Left Shift to sprint, and Space to jump.
- **On the bike.** W/S to accelerate or brake and reverse, A/D to steer, and Space for the handbrake.
- **Interaction and combat.** E to interact or mount, right mouse to aim, left mouse to fire, R to reload, Q to switch weapons after obtaining the shotgun, and H to use a first-aid kit.
- **Menus and scenes.** Esc pauses and Tab skips the current cutscene.

Read the [player manual](docs/USER_MANUAL.md) for the route and delivery instructions.

## Open the source

1. Install [Git LFS](https://git-lfs.com/) and Unity **6000.6.12f1** through Unity Hub. Install **Windows Build Support (Mono)** to export the Windows player.
2. Clone this repository, run `git lfs pull` from its root, and open the project folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` and enter Play Mode. To export for Windows, select the Windows profile in **File > Build Profiles**, confirm the target is Windows x64, and build. The release scene order is **MainMenu**, then **FinalDelivery**.

## Design and credits

- [Technical design](docs/TECHNICAL_DESIGN.md) covers the mission state, Unity features, and script responsibilities.
- [Asset inventory](ASSET_INVENTORY.md) records the art, animation, UI, music, and sound sources.
