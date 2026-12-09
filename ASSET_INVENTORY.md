# LAST DELIVERY asset inventory

Project root is `/Users/justinmiguel/My project`. Unity identifies the project as **My project**. Editor version is **6000.6.12f1** with **URP 17.6.0** and the active `PC_RPAsset`. Input System 1.20.1 and uGUI 2.6.0 are present.

Unity verified **647 downloaded asset files from six packs** and **one shared material created during import**. Counts exclude folder metadata and model subassets. The Console returned zero errors and zero warnings after import. Unity reported neither importing nor compiling. No missing script components or unassigned material slots were found on the imported models. Five representative models were instantiated and rendered in isolated Editor previews. The existing sample scene was kept intact.

## Packs and licenses

| Pack | Source files imported | Location | License | Evidence |
| --- | ---: | --- | --- | --- |
| Military Bike (Moped) | 1 | `Assets/Art/Vehicles/Military Bike/` | Unknown; verify with original listing | No source license was included or reliably identified. |
| Survival Pack | 53 | `Assets/Art/{Props,Weapons}/Survival Pack/` | CC0 | [Quaternius Survival Pack](https://quaternius.com/packs/survival.html) matches the pack name and 53-model count. |
| Universal Animation Library[Standard] | 2 | `Assets/Animations/Characters/Universal Animation Library/` | CC0 1.0 | Bundled `License.txt` and `README.txt` from Quaternius. |
| Zombie Apocalypse Kit - March 2024 | 61 | `Assets/Art/{Characters,Zombies,Vehicles,Weapons,Environment}/Zombie Apocalypse Kit/` and `Assets/Textures/Zombie Apocalypse Kit/` | CC0 1.0 | [Quaternius Zombie Apocalypse Kit](https://quaternius.com/packs/zombieapocalypsekit.html) confirms CC0. The bundled `License.txt` also says CC0 1.0, with a mismatched pack title in its header. |
| kenney_impact-sounds | 128 | `Assets/Audio/SFX/Kenney Impact Sounds/` | CC0 | Bundled Kenney Impact Sounds 1.0 `License.txt`. |
| kenney_ui-pack | 402 | `Assets/UI/Kenney UI Pack/` and `Assets/Audio/SFX/Kenney UI Pack/` | CC0 | Bundled Kenney UI Pack 2.0 `License.txt`. |

All downloads were already unpacked. Unity FBX was selected over redundant OBJ, Blend, and glTF/GLB exports. Four glTF-only SingleWeapon variants stay in Downloads. They use the same base human characters and clips with fewer equipped weapon meshes. The Kenney UI import uses the 2× PNG variants and preserves every distinct sprite by content. Default-resolution PNGs, SVG equivalents, preview images, and documentation remain in Downloads. One byte-identical copy represents each of the 42 duplicate UI and audio source files listed at the end. The shared atlas was also present in four identical copies under the Zombie Apocalypse Kit Blender folders.

No Unity packages, authored Unity gameplay prefabs, new scenes, or gameplay scripts came with the selected downloads. Music and Ambient folders are ready for future audio. The Animations/Zombies folder is available for standalone clips. The imported zombies retain their embedded clips in their FBXs.

## Final Delivery audio

| Use | Source | License and edits |
| --- | --- | --- |
| Motorcycle idle and riding | [Motorbike Idling by lmbubec](https://freesound.org/people/lmbubec/sounds/119455/) and [onboard motorcycle recording by kyles](https://freesound.org/people/kyles/sounds/450032/) | CC0. The public previews were downmixed, trimmed, and crossfaded into loops. |
| Pistol, shotgun, and rifle reports | [The Free Firearm Sound Library](https://opengameart.org/node/21826), files A_42P, A_34P, O_21P, O_17P, D_32P, C_28P | CC0. Transients were trimmed and downmixed. |
| Shotgun reload | [Shotgun Reload Sound effects by zer0_sol](https://opengameart.org/content/shotgun-reload-sound-effects), First Shell and Rack | CC0. Clips were trimmed and downmixed. |
| Zombie vocals | [Zombies Sound Pack](https://opengameart.org/content/zombies-sound-pack), clips 6, 11, 16, 18, 19, 21, 23, and 24 | CC0. Downmixed and level-adjusted. |
| Garage shutter and barricade release | [Garage_door_open by AlienXXX](https://freesound.org/people/AlienXXX/sounds/802083/) and [Metal gate opening and closing by ThabzMalik](https://freesound.org/people/ThabzMalik/sounds/767058/) | CC0. Public previews were trimmed and level-adjusted. |
| Convoy and combat music | [Big Rock](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100305) and [Noise Attack](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100629) by Kevin MacLeod (incompetech.com) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Source tracks used as supplied, with runtime fades and level changes. |
| Main menu music | [Rock City Ransom Revised by Ragnar Random](https://opengameart.org/content/rock-music-pack) | CC0. Source track used as supplied. |

## Counts by category

| Category | Downloaded files imported |
| --- | ---: |
| Animations | 2 |
| Characters | 6 |
| Environment | 34 |
| Props | 40 |
| SFX | 134 |
| Textures | 1 |
| UI fonts | 2 |
| UI sprites | 394 |
| Vehicles | 7 |
| Weapons | 23 |
| Zombies | 4 |

## Motorcycle readiness

`Assets/Art/Vehicles/Military Bike/Motor_Military.fbx` imports as one root renderer with one mesh named `Motor`, 5,169 vertices and five material submeshes. There are no child transforms. The body, front wheel, rear wheel, handlebars and seat are all part of that mesh. The five slots are green, black, silver, yellow and red URP materials. The source has no texture references. Unity applies the FBX axis and unit conversion on the root. The instantiated bike is upright and measures approximately **2.08 × 2.21 × 5.21 Unity units** (X × Y × Z), so it needs a scale pass against the player before vehicle physics tuning.

| Capability | Readiness |
| --- | --- |
| Wheel rotation | Separate both wheel meshes with axle-centered pivots. |
| Steering | Separate the front fork and handlebars under a steering pivot and parent the front wheel beneath the steering assembly. |
| Vehicle physics | The body can serve as the visual mesh. The vehicle still needs a scaled root, collision geometry and wheel positions. |
| Mounting and dismounting | Add rider and dismount transforms against the seat. The seat can remain part of the body. |
| Ammunition cargo | Add a cargo attachment transform at the rear rack. The rack can remain part of the body. |

## Rigs and clips

- **Player models.** Matt, Lis, Sam and Shaun remain Generic. Each has 21 imported clips, including native idle, movement, gun poses and attacks plus a weapon-specific clip. Matt's native Idle was sampled in an isolated Unity scene. The FBX also exposes attached weapon meshes that can be selected or hidden during player setup.
- **Zombies.** Basic, Chubby, Arm and Ribcage remain Generic, with 16, 16, 14 and 9 embedded clips respectively. Basic has native idle, walk, run, crawl, attack, hit and death clips. Its native Idle was sampled in an isolated Unity scene.
- **Animals.** German Shepherd and Pug remain Generic with 11 clips each.
- **Universal Animation Library.** Both FBXs validated as Humanoid with valid avatars, 43 clips per FBX and 19 loops per FBX. The imported settings use baked axis conversion and the actual `Armature/root` motion node. `UAL1_Standard.fbx` is the in-place version and `UAL1_Standard_RM.fbx` is the root-motion version. Their Humanoid clips require a compatible Humanoid target avatar. The current Generic character and zombie FBXs can use their own native clips.

## Materials, scale and asset picks

The original kit FBXs referenced an exporter-local path for `Zombie_Atlas.png`. A single URP/Lit material now points at the shared atlas and remaps the `Atlas` or `Atlas.001` slot on all 60 kit FBXs. The kit’s other material slots and the solid-color materials in the Survival Pack and Military Bike remain assigned. Unity resolved all model materials to supported URP shaders. The bike and Survival Pack had no external image references in the inspected FBX files. Unity recognized all 134 imported OGG files, 394 single sprites and both font files.

| Role | First pick | Usage note |
| --- | --- | --- |
| Player | `Characters_Matt.fbx` | Native locomotion and gun-pose clips. Select visible weapon meshes during character setup. |
| Zombie | `Zombie_Basic.fbx` | Native locomotion, attack and reaction clips. |
| Motorcycle | `Motor_Military.fbx` | Use as the visual reference and base mesh. Controller preparation and license verification remain open. |
| Pistol | `Pistol.fbx` from the Zombie Apocalypse Kit | Matches the kit atlas. Check grip alignment and scale against Matt. The standalone mesh is about 0.98 units long. |
| Environment | `Street_Straight.fbx`, `Street_Turn.fbx`, `Street_4Way.fbx`, `PlasticBarrier.fbx`, `TrafficCone_1.fbx` | Start with the modular 8-unit straight street and matching roadside props. |
| UI | Kenney UI Pack Grey and Extra sprites | Grey panels and buttons for the HUD and menus. Extra outline sprites for controls and overlays. |

## Imported asset files

File paths in the Original column are relative to the named pack in Downloads. Entries inherit the pack license evidence above.

### Military Bike (Moped)

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Motor_Military | `Motor_Military.fbx` | Vehicles | `Assets/Art/Vehicles/Military Bike/Motor_Military.fbx` | FBX | Main delivery vehicle | Embedded URP materials | — | Unknown; verify with original listing | Combined mesh; scale and license need verification |

### Survival Pack

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Backpack | `Backpack.fbx` | Props | `Assets/Art/Props/Survival Pack/Backpack.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Bandages | `Bandages.fbx` | Props | `Assets/Art/Props/Survival Pack/Bandages.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Battery_Big | `Battery_Big.fbx` | Props | `Assets/Art/Props/Survival Pack/Battery_Big.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Battery_Small | `Battery_Small.fbx` | Props | `Assets/Art/Props/Survival Pack/Battery_Small.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| BearTrap_Closed | `BearTrap_Closed.fbx` | Props | `Assets/Art/Props/Survival Pack/BearTrap_Closed.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| BearTrap_Open | `BearTrap_Open.fbx` | Props | `Assets/Art/Props/Survival Pack/BearTrap_Open.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Bonfire | `Bonfire.fbx` | Props | `Assets/Art/Props/Survival Pack/Bonfire.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Bonfire_Fire | `Bonfire_Fire.fbx` | Props | `Assets/Art/Props/Survival Pack/Bonfire_Fire.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Can_Broken | `Can_Broken.fbx` | Props | `Assets/Art/Props/Survival Pack/Can_Broken.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Can_Closed | `Can_Closed.fbx` | Props | `Assets/Art/Props/Survival Pack/Can_Closed.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Can_Open | `Can_Open.fbx` | Props | `Assets/Art/Props/Survival Pack/Can_Open.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Can_Red | `Can_Red.fbx` | Props | `Assets/Art/Props/Survival Pack/Can_Red.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Compass_Closed | `Compass_Closed.fbx` | Props | `Assets/Art/Props/Survival Pack/Compass_Closed.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Compass_Open | `Compass_Open.fbx` | Props | `Assets/Art/Props/Survival Pack/Compass_Open.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| FirstAidKit | `FirstAidKit.fbx` | Props | `Assets/Art/Props/Survival Pack/FirstAidKit.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| FirstAidKit_Hard | `FirstAidKit_Hard.fbx` | Props | `Assets/Art/Props/Survival Pack/FirstAidKit_Hard.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| GasCan | `GasCan.fbx` | Props | `Assets/Art/Props/Survival Pack/GasCan.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Match | `Match.fbx` | Props | `Assets/Art/Props/Survival Pack/Match.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Match_Burnt | `Match_Burnt.fbx` | Props | `Assets/Art/Props/Survival Pack/Match_Burnt.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Match_Fire | `Match_Fire.fbx` | Props | `Assets/Art/Props/Survival Pack/Match_Fire.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Matchbox | `Matchbox.fbx` | Props | `Assets/Art/Props/Survival Pack/Matchbox.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Pan | `Pan.fbx` | Props | `Assets/Art/Props/Survival Pack/Pan.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Pan_Small | `Pan_Small.fbx` | Props | `Assets/Art/Props/Survival Pack/Pan_Small.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Phone | `Phone.fbx` | Props | `Assets/Art/Props/Survival Pack/Phone.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Pot | `Pot.fbx` | Props | `Assets/Art/Props/Survival Pack/Pot.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Pot_Small | `Pot_Small.fbx` | Props | `Assets/Art/Props/Survival Pack/Pot_Small.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| PropaneTank | `PropaneTank.fbx` | Props | `Assets/Art/Props/Survival Pack/PropaneTank.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Radio | `Radio.fbx` | Props | `Assets/Art/Props/Survival Pack/Radio.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Raft | `Raft.fbx` | Props | `Assets/Art/Props/Survival Pack/Raft.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Raft_Paddle | `Raft_Paddle.fbx` | Props | `Assets/Art/Props/Survival Pack/Raft_Paddle.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Shovel | `Shovel.fbx` | Props | `Assets/Art/Props/Survival Pack/Shovel.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Tent | `Tent.fbx` | Props | `Assets/Art/Props/Survival Pack/Tent.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Torch | `Torch.fbx` | Props | `Assets/Art/Props/Survival Pack/Torch.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Trashcan | `Trashcan.fbx` | Props | `Assets/Art/Props/Survival Pack/Trashcan.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WaterBottle_1 | `WaterBottle_1.fbx` | Props | `Assets/Art/Props/Survival Pack/WaterBottle_1.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WaterBottle_2 | `WaterBottle_2.fbx` | Props | `Assets/Art/Props/Survival Pack/WaterBottle_2.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WaterBottle_3 | `WaterBottle_3.fbx` | Props | `Assets/Art/Props/Survival Pack/WaterBottle_3.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WoodLog | `WoodLog.fbx` | Props | `Assets/Art/Props/Survival Pack/WoodLog.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WoodenTorch | `WoodenTorch.fbx` | Props | `Assets/Art/Props/Survival Pack/WoodenTorch.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| WoodenTorch_Fire | `WoodenTorch_Fire.fbx` | Props | `Assets/Art/Props/Survival Pack/WoodenTorch_Fire.fbx` | FBX | Survival or camp prop | Embedded URP materials | — | CC0 | None |
| Axe | `Axe.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Axe.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Axe_Small | `Axe_Small.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Axe_Small.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| FlareGun | `FlareGun.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/FlareGun.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Knife | `Knife.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Knife.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Pistol_1 | `Pistol_1.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Pistol_1.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Pistol_2 | `Pistol_2.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Pistol_2.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Revolver_1 | `Revolver_1.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Revolver_1.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Revolver_2 | `Revolver_2.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Revolver_2.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Revolver_3 | `Revolver_3.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Revolver_3.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Shotgun_1 | `Shotgun_1.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Shotgun_1.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Shotgun_2 | `Shotgun_2.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Shotgun_2.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Shotgun_SawedOff | `Shotgun_SawedOff.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Shotgun_SawedOff.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |
| Shotgun_ShortStock | `Shotgun_ShortStock.fbx` | Weapons | `Assets/Art/Weapons/Survival Pack/Shotgun_ShortStock.fbx` | FBX | Weapon model | Embedded URP materials | — | CC0 | None |

### Universal Animation Library[Standard]

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| UAL1_Standard | `Unity/UAL1_Standard.fbx` | Animations | `Assets/Animations/Characters/Universal Animation Library/UAL1_Standard.fbx` | FBX | In-place humanoid clips | Embedded URP materials | 43 embedded (Humanoid) | CC0 1.0 | None |
| UAL1_Standard_RM | `Unity/UAL1_Standard_RM.fbx` | Animations | `Assets/Animations/Characters/Universal Animation Library/UAL1_Standard_RM.fbx` | FBX | Root-motion humanoid clips | Embedded URP materials | 43 embedded (Humanoid) | CC0 1.0 | None |

### Zombie Apocalypse Kit - March 2024

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Characters_GermanShepherd | `Characters/FBX/Characters_GermanShepherd.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_GermanShepherd.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 11 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Characters_Lis | `Characters/FBX/Characters_Lis.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_Lis.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 21 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Characters_Matt | `Characters/FBX/Characters_Matt.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_Matt.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 21 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Characters_Pug | `Characters/FBX/Characters_Pug.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_Pug.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 11 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Characters_Sam | `Characters/FBX/Characters_Sam.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_Sam.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 21 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Characters_Shaun | `Characters/FBX/Characters_Shaun.fbx` | Characters | `Assets/Art/Characters/Zombie Apocalypse Kit/Characters_Shaun.fbx` | FBX | Player or NPC candidate | Shared atlas and URP material | 21 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Barrel | `Environment/FBX/Barrel.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Barrel.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Blood_1 | `Environment/FBX/Blood_1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Blood_1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Blood_2 | `Environment/FBX/Blood_2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Blood_2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Blood_3 | `Environment/FBX/Blood_3.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Blood_3.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Chest | `Environment/FBX/Chest.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Chest.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Chest_Special | `Environment/FBX/Chest_Special.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Chest_Special.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| CinderBlock | `Environment/FBX/CinderBlock.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/CinderBlock.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Container_Green | `Environment/FBX/Container_Green.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Container_Green.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Container_Red | `Environment/FBX/Container_Red.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Container_Red.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Couch | `Environment/FBX/Couch.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Couch.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| FireHydrant | `Environment/FBX/FireHydrant.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/FireHydrant.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Pallet | `Environment/FBX/Pallet.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Pallet.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Pallet_Broken | `Environment/FBX/Pallet_Broken.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Pallet_Broken.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Pipes | `Environment/FBX/Pipes.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Pipes.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| PlasticBarrier | `Environment/FBX/PlasticBarrier.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/PlasticBarrier.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| StreetLights | `Environment/FBX/StreetLights.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/StreetLights.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_4Way | `Environment/FBX/Street_4Way.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_4Way.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_Straight | `Environment/FBX/Street_Straight.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_Straight.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_Straight_Crack1 | `Environment/FBX/Street_Straight_Crack1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_Straight_Crack1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_Straight_Crack2 | `Environment/FBX/Street_Straight_Crack2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_Straight_Crack2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_T | `Environment/FBX/Street_T.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_T.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Street_Turn | `Environment/FBX/Street_Turn.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Street_Turn.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TownSign | `Environment/FBX/TownSign.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TownSign.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficBarrier_1 | `Environment/FBX/TrafficBarrier_1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficBarrier_1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficBarrier_2 | `Environment/FBX/TrafficBarrier_2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficBarrier_2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficCone_1 | `Environment/FBX/TrafficCone_1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficCone_1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficCone_2 | `Environment/FBX/TrafficCone_2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficCone_2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficLight_1 | `Environment/FBX/TrafficLight_1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficLight_1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrafficLight_2 | `Environment/FBX/TrafficLight_2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrafficLight_2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrashBag_1 | `Environment/FBX/TrashBag_1.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrashBag_1.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| TrashBag_2 | `Environment/FBX/TrashBag_2.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/TrashBag_2.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| WaterTower | `Environment/FBX/WaterTower.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/WaterTower.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Wheel | `Environment/FBX/Wheel.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Wheel.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Wheels_Stack | `Environment/FBX/Wheels_Stack.fbx` | Environment | `Assets/Art/Environment/Zombie Apocalypse Kit/Wheels_Stack.fbx` | FBX | Street or roadside dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Zombie_Atlas | `Zombie_Atlas.png` | Textures | `Assets/Textures/Zombie Apocalypse Kit/Zombie_Atlas.png` | PNG | Shared model color atlas | 512 × 512 color atlas | — | CC0 1.0 | None |
| Vehicle_Pickup | `Vehicles/FBX/Vehicle_Pickup.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Pickup.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Vehicle_Pickup_Armored | `Vehicles/FBX/Vehicle_Pickup_Armored.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Pickup_Armored.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Vehicle_Sports | `Vehicles/FBX/Vehicle_Sports.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Sports.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Vehicle_Sports_Armored | `Vehicles/FBX/Vehicle_Sports_Armored.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Sports_Armored.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Vehicle_Truck | `Vehicles/FBX/Vehicle_Truck.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Truck.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Vehicle_Truck_Armored | `Vehicles/FBX/Vehicle_Truck_Armored.fbx` | Vehicles | `Assets/Art/Vehicles/Zombie Apocalypse Kit/Vehicle_Truck_Armored.fbx` | FBX | Traffic or wreck dressing | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Axe | `Weapons/FBX/Axe.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Axe.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Guitar | `Weapons/FBX/Guitar.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Guitar.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Knife | `Weapons/FBX/Knife.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Knife.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Pistol | `Weapons/FBX/Pistol.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Pistol.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped; scale and grip alignment pending |
| Rifle | `Weapons/FBX/Rifle.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Rifle.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| SMG | `Weapons/FBX/SMG.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/SMG.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Shotgun | `Weapons/FBX/Shotgun.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Shotgun.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Spear | `Weapons/FBX/Spear.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/Spear.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| WoodenBat_Barbed | `Weapons/FBX/WoodenBat_Barbed.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/WoodenBat_Barbed.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| WoodenBat_Saw | `Weapons/FBX/WoodenBat_Saw.fbx` | Weapons | `Assets/Art/Weapons/Zombie Apocalypse Kit/WoodenBat_Saw.fbx` | FBX | Weapon or carried item model | Shared atlas and URP material | — | CC0 1.0 | Atlas remapped |
| Zombie_Arm | `Characters/FBX/Zombie_Arm.fbx` | Zombies | `Assets/Art/Zombies/Zombie Apocalypse Kit/Zombie_Arm.fbx` | FBX | Enemy candidate | Shared atlas and URP material | 14 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Zombie_Basic | `Characters/FBX/Zombie_Basic.fbx` | Zombies | `Assets/Art/Zombies/Zombie Apocalypse Kit/Zombie_Basic.fbx` | FBX | Enemy candidate | Shared atlas and URP material | 16 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Zombie_Chubby | `Characters/FBX/Zombie_Chubby.fbx` | Zombies | `Assets/Art/Zombies/Zombie Apocalypse Kit/Zombie_Chubby.fbx` | FBX | Enemy candidate | Shared atlas and URP material | 16 embedded (Generic) | CC0 1.0 | Atlas remapped |
| Zombie_Ribcage | `Characters/FBX/Zombie_Ribcage.fbx` | Zombies | `Assets/Art/Zombies/Zombie Apocalypse Kit/Zombie_Ribcage.fbx` | FBX | Enemy candidate | Shared atlas and URP material | 9 embedded (Generic) | CC0 1.0 | Atlas remapped |

### kenney_impact-sounds

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| footstep_carpet_000 | `Audio/footstep_carpet_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_carpet_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_carpet_001 | `Audio/footstep_carpet_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_carpet_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_carpet_003 | `Audio/footstep_carpet_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_carpet_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_concrete_000 | `Audio/footstep_concrete_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_concrete_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_concrete_001 | `Audio/footstep_concrete_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_concrete_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_concrete_002 | `Audio/footstep_concrete_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_concrete_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_concrete_003 | `Audio/footstep_concrete_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_concrete_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_concrete_004 | `Audio/footstep_concrete_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_concrete_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_grass_000 | `Audio/footstep_grass_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_grass_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_grass_001 | `Audio/footstep_grass_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_grass_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_grass_002 | `Audio/footstep_grass_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_grass_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_grass_003 | `Audio/footstep_grass_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_grass_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_grass_004 | `Audio/footstep_grass_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_grass_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_snow_000 | `Audio/footstep_snow_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_snow_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_snow_001 | `Audio/footstep_snow_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_snow_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_snow_002 | `Audio/footstep_snow_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_snow_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_snow_003 | `Audio/footstep_snow_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_snow_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_snow_004 | `Audio/footstep_snow_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_snow_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_wood_000 | `Audio/footstep_wood_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_wood_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_wood_001 | `Audio/footstep_wood_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_wood_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_wood_002 | `Audio/footstep_wood_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_wood_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_wood_003 | `Audio/footstep_wood_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_wood_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| footstep_wood_004 | `Audio/footstep_wood_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_wood_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactBell_heavy_000 | `Audio/impactBell_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactBell_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactBell_heavy_001 | `Audio/impactBell_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactBell_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactBell_heavy_002 | `Audio/impactBell_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactBell_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactBell_heavy_003 | `Audio/impactBell_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactBell_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactBell_heavy_004 | `Audio/impactBell_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactBell_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGeneric_light_000 | `Audio/impactGeneric_light_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGeneric_light_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGeneric_light_001 | `Audio/impactGeneric_light_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGeneric_light_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGeneric_light_002 | `Audio/impactGeneric_light_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGeneric_light_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGeneric_light_003 | `Audio/impactGeneric_light_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGeneric_light_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGeneric_light_004 | `Audio/impactGeneric_light_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGeneric_light_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_heavy_000 | `Audio/impactGlass_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_heavy_001 | `Audio/impactGlass_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_heavy_002 | `Audio/impactGlass_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_heavy_003 | `Audio/impactGlass_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_heavy_004 | `Audio/impactGlass_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_light_000 | `Audio/impactGlass_light_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_light_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_light_001 | `Audio/impactGlass_light_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_light_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_light_002 | `Audio/impactGlass_light_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_light_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_light_003 | `Audio/impactGlass_light_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_light_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_light_004 | `Audio/impactGlass_light_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_light_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_medium_000 | `Audio/impactGlass_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_medium_001 | `Audio/impactGlass_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_medium_002 | `Audio/impactGlass_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_medium_003 | `Audio/impactGlass_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactGlass_medium_004 | `Audio/impactGlass_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactGlass_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_heavy_000 | `Audio/impactMetal_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_heavy_001 | `Audio/impactMetal_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_heavy_002 | `Audio/impactMetal_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_heavy_003 | `Audio/impactMetal_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_heavy_004 | `Audio/impactMetal_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_light_000 | `Audio/impactMetal_light_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_light_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_light_001 | `Audio/impactMetal_light_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_light_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_light_002 | `Audio/impactMetal_light_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_light_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_light_003 | `Audio/impactMetal_light_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_light_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_light_004 | `Audio/impactMetal_light_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_light_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_medium_000 | `Audio/impactMetal_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_medium_001 | `Audio/impactMetal_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_medium_002 | `Audio/impactMetal_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_medium_003 | `Audio/impactMetal_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMetal_medium_004 | `Audio/impactMetal_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMetal_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMining_000 | `Audio/impactMining_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMining_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMining_001 | `Audio/impactMining_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMining_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMining_002 | `Audio/impactMining_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMining_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMining_003 | `Audio/impactMining_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMining_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactMining_004 | `Audio/impactMining_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactMining_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlank_medium_000 | `Audio/impactPlank_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlank_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlank_medium_001 | `Audio/impactPlank_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlank_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlank_medium_002 | `Audio/impactPlank_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlank_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlank_medium_003 | `Audio/impactPlank_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlank_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlank_medium_004 | `Audio/impactPlank_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlank_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_heavy_000 | `Audio/impactPlate_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_heavy_001 | `Audio/impactPlate_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_heavy_002 | `Audio/impactPlate_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_heavy_003 | `Audio/impactPlate_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_heavy_004 | `Audio/impactPlate_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_light_000 | `Audio/impactPlate_light_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_light_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_light_001 | `Audio/impactPlate_light_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_light_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_light_002 | `Audio/impactPlate_light_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_light_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_light_003 | `Audio/impactPlate_light_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_light_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_light_004 | `Audio/impactPlate_light_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_light_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_medium_000 | `Audio/impactPlate_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_medium_001 | `Audio/impactPlate_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_medium_002 | `Audio/impactPlate_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_medium_003 | `Audio/impactPlate_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPlate_medium_004 | `Audio/impactPlate_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPlate_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_heavy_000 | `Audio/impactPunch_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_heavy_001 | `Audio/impactPunch_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_heavy_002 | `Audio/impactPunch_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_heavy_003 | `Audio/impactPunch_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_heavy_004 | `Audio/impactPunch_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_medium_000 | `Audio/impactPunch_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_medium_001 | `Audio/impactPunch_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_medium_002 | `Audio/impactPunch_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_medium_003 | `Audio/impactPunch_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactPunch_medium_004 | `Audio/impactPunch_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactPunch_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_heavy_000 | `Audio/impactSoft_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_heavy_001 | `Audio/impactSoft_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_heavy_002 | `Audio/impactSoft_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_heavy_003 | `Audio/impactSoft_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_heavy_004 | `Audio/impactSoft_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_medium_000 | `Audio/impactSoft_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_medium_001 | `Audio/impactSoft_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_medium_002 | `Audio/impactSoft_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_medium_003 | `Audio/impactSoft_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactSoft_medium_004 | `Audio/impactSoft_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactSoft_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactTin_medium_000 | `Audio/impactTin_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactTin_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactTin_medium_001 | `Audio/impactTin_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactTin_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactTin_medium_002 | `Audio/impactTin_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactTin_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactTin_medium_003 | `Audio/impactTin_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactTin_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactTin_medium_004 | `Audio/impactTin_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactTin_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_heavy_000 | `Audio/impactWood_heavy_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_heavy_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_heavy_001 | `Audio/impactWood_heavy_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_heavy_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_heavy_002 | `Audio/impactWood_heavy_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_heavy_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_heavy_003 | `Audio/impactWood_heavy_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_heavy_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_heavy_004 | `Audio/impactWood_heavy_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_heavy_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_light_000 | `Audio/impactWood_light_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_light_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_light_001 | `Audio/impactWood_light_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_light_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_light_002 | `Audio/impactWood_light_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_light_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_light_003 | `Audio/impactWood_light_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_light_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_light_004 | `Audio/impactWood_light_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_light_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_medium_000 | `Audio/impactWood_medium_000.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_medium_000.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_medium_001 | `Audio/impactWood_medium_001.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_medium_001.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_medium_002 | `Audio/impactWood_medium_002.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_medium_002.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_medium_003 | `Audio/impactWood_medium_003.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_medium_003.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |
| impactWood_medium_004 | `Audio/impactWood_medium_004.ogg` | SFX | `Assets/Audio/SFX/Kenney Impact Sounds/impactWood_medium_004.ogg` | OGG | Footstep or impact variation | — | — | CC0 | None |

### kenney_ui-pack

| Asset | Original | Category | Unity path | Format | Intended use | Textures and materials | Animation | License | Import notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| click-a | `Sounds/click-a.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/click-a.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| click-b | `Sounds/click-b.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/click-b.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| switch-a | `Sounds/switch-a.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/switch-a.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| switch-b | `Sounds/switch-b.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/switch-b.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| tap-a | `Sounds/tap-a.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/tap-a.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| tap-b | `Sounds/tap-b.ogg` | SFX | `Assets/Audio/SFX/Kenney UI Pack/tap-b.ogg` | OGG | UI interaction feedback | — | — | CC0 | None |
| Kenney Future Narrow | `Font/Kenney Future Narrow.ttf` | UI fonts | `Assets/UI/Kenney UI Pack/Fonts/Kenney Future Narrow.ttf` | TTF | HUD and menu typography | — | — | CC0 | None |
| Kenney Future | `Font/Kenney Future.ttf` | UI fonts | `Assets/UI/Kenney UI Pack/Fonts/Kenney Future.ttf` | TTF | HUD and menu typography | — | — | CC0 | None |
| arrow_basic_e | `PNG/Blue/Double/arrow_basic_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e_small | `PNG/Blue/Double/arrow_basic_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n | `PNG/Blue/Double/arrow_basic_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n_small | `PNG/Blue/Double/arrow_basic_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s | `PNG/Blue/Double/arrow_basic_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s_small | `PNG/Blue/Double/arrow_basic_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w | `PNG/Blue/Double/arrow_basic_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w_small | `PNG/Blue/Double/arrow_basic_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_basic_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e | `PNG/Blue/Double/arrow_decorative_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e_small | `PNG/Blue/Double/arrow_decorative_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n | `PNG/Blue/Double/arrow_decorative_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n_small | `PNG/Blue/Double/arrow_decorative_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s | `PNG/Blue/Double/arrow_decorative_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s_small | `PNG/Blue/Double/arrow_decorative_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w | `PNG/Blue/Double/arrow_decorative_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w_small | `PNG/Blue/Double/arrow_decorative_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/arrow_decorative_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_border | `PNG/Blue/Double/button_rectangle_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_border | `PNG/Blue/Double/button_rectangle_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_flat | `PNG/Blue/Double/button_rectangle_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gloss | `PNG/Blue/Double/button_rectangle_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gradient | `PNG/Blue/Double/button_rectangle_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Blue/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_flat | `PNG/Blue/Double/button_rectangle_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gloss | `PNG/Blue/Double/button_rectangle_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gradient | `PNG/Blue/Double/button_rectangle_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Blue/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_border | `PNG/Blue/Double/button_round_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_border | `PNG/Blue/Double/button_round_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_flat | `PNG/Blue/Double/button_round_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gloss | `PNG/Blue/Double/button_round_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gradient | `PNG/Blue/Double/button_round_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Blue/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_flat | `PNG/Blue/Double/button_round_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gloss | `PNG/Blue/Double/button_round_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gradient | `PNG/Blue/Double/button_round_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Blue/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_border | `PNG/Blue/Double/button_square_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_border | `PNG/Blue/Double/button_square_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_flat | `PNG/Blue/Double/button_square_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gloss | `PNG/Blue/Double/button_square_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gradient | `PNG/Blue/Double/button_square_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Blue/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_flat | `PNG/Blue/Double/button_square_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gloss | `PNG/Blue/Double/button_square_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gradient | `PNG/Blue/Double/button_square_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Blue/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_color | `PNG/Blue/Double/check_round_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey | `PNG/Blue/Double/check_round_grey.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey_circle | `PNG/Blue/Double/check_round_grey_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_round_circle | `PNG/Blue/Double/check_round_round_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_round_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color | `PNG/Blue/Double/check_square_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_checkmark | `PNG/Blue/Double/check_square_color_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_color_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_cross | `PNG/Blue/Double/check_square_color_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_color_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_square | `PNG/Blue/Double/check_square_color_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_color_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey | `PNG/Blue/Double/check_square_grey.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_checkmark | `PNG/Blue/Double/check_square_grey_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_cross | `PNG/Blue/Double/check_square_grey_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_square | `PNG/Blue/Double/check_square_grey_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_checkmark | `PNG/Blue/Double/icon_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_circle | `PNG/Blue/Double/icon_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_cross | `PNG/Blue/Double/icon_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_checkmark | `PNG/Blue/Double/icon_outline_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_outline_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_circle | `PNG/Blue/Double/icon_outline_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_outline_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_cross | `PNG/Blue/Double/icon_outline_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_outline_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_square | `PNG/Blue/Double/icon_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_square | `PNG/Blue/Double/icon_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/icon_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_hangle | `PNG/Blue/Double/slide_hangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_hangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color | `PNG/Blue/Double/slide_horizontal_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section | `PNG/Blue/Double/slide_horizontal_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section_wide | `PNG/Blue/Double/slide_horizontal_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_grey | `PNG/Blue/Double/slide_horizontal_grey.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_grey_section | `PNG/Blue/Double/slide_horizontal_grey_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_grey_section_wide | `PNG/Blue/Double/slide_horizontal_grey_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color | `PNG/Blue/Double/slide_vertical_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section | `PNG/Blue/Double/slide_vertical_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section_wide | `PNG/Blue/Double/slide_vertical_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_grey | `PNG/Blue/Double/slide_vertical_grey.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_grey_section | `PNG/Blue/Double/slide_vertical_grey_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_grey_section_wide | `PNG/Blue/Double/slide_vertical_grey_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star | `PNG/Blue/Double/star.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/star.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star_outline | `PNG/Blue/Double/star_outline.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star_outline_depth | `PNG/Blue/Double/star_outline_depth.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline_depth.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Extra/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Extra/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Extra/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Extra/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Extra/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Extra/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| divider | `PNG/Extra/Double/divider.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/divider.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| divider_edges | `PNG/Extra/Double/divider_edges.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/divider_edges.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_down_dark | `PNG/Extra/Double/icon_arrow_down_dark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_down_dark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_down_light | `PNG/Extra/Double/icon_arrow_down_light.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_down_light.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_down_outline | `PNG/Extra/Double/icon_arrow_down_outline.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_down_outline.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_up_dark | `PNG/Extra/Double/icon_arrow_up_dark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_up_dark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_up_light | `PNG/Extra/Double/icon_arrow_up_light.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_up_light.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_arrow_up_outline | `PNG/Extra/Double/icon_arrow_up_outline.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_arrow_up_outline.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_play_dark | `PNG/Extra/Double/icon_play_dark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_play_dark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_play_light | `PNG/Extra/Double/icon_play_light.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_play_light.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_play_outline | `PNG/Extra/Double/icon_play_outline.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_play_outline.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_repeat_dark | `PNG/Extra/Double/icon_repeat_dark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_repeat_dark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_repeat_light | `PNG/Extra/Double/icon_repeat_light.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_repeat_light.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_repeat_outline | `PNG/Extra/Double/icon_repeat_outline.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/icon_repeat_outline.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| input_outline_rectangle | `PNG/Extra/Double/input_outline_rectangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/input_outline_rectangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| input_outline_square | `PNG/Extra/Double/input_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/input_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| input_rectangle | `PNG/Extra/Double/input_rectangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/input_rectangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| input_square | `PNG/Extra/Double/input_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Extra/input_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e | `PNG/Green/Double/arrow_basic_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e_small | `PNG/Green/Double/arrow_basic_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n | `PNG/Green/Double/arrow_basic_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n_small | `PNG/Green/Double/arrow_basic_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s | `PNG/Green/Double/arrow_basic_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s_small | `PNG/Green/Double/arrow_basic_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w | `PNG/Green/Double/arrow_basic_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w_small | `PNG/Green/Double/arrow_basic_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_basic_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e | `PNG/Green/Double/arrow_decorative_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e_small | `PNG/Green/Double/arrow_decorative_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n | `PNG/Green/Double/arrow_decorative_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n_small | `PNG/Green/Double/arrow_decorative_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s | `PNG/Green/Double/arrow_decorative_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s_small | `PNG/Green/Double/arrow_decorative_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w | `PNG/Green/Double/arrow_decorative_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w_small | `PNG/Green/Double/arrow_decorative_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/arrow_decorative_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_border | `PNG/Green/Double/button_rectangle_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_border | `PNG/Green/Double/button_rectangle_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_flat | `PNG/Green/Double/button_rectangle_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gloss | `PNG/Green/Double/button_rectangle_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gradient | `PNG/Green/Double/button_rectangle_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Green/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_flat | `PNG/Green/Double/button_rectangle_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gloss | `PNG/Green/Double/button_rectangle_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gradient | `PNG/Green/Double/button_rectangle_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Green/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_border | `PNG/Green/Double/button_round_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_border | `PNG/Green/Double/button_round_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_flat | `PNG/Green/Double/button_round_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gloss | `PNG/Green/Double/button_round_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gradient | `PNG/Green/Double/button_round_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Green/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_flat | `PNG/Green/Double/button_round_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gloss | `PNG/Green/Double/button_round_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gradient | `PNG/Green/Double/button_round_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Green/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_border | `PNG/Green/Double/button_square_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_border | `PNG/Green/Double/button_square_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_flat | `PNG/Green/Double/button_square_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gloss | `PNG/Green/Double/button_square_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gradient | `PNG/Green/Double/button_square_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Green/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_flat | `PNG/Green/Double/button_square_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gloss | `PNG/Green/Double/button_square_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gradient | `PNG/Green/Double/button_square_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Green/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_color | `PNG/Green/Double/check_round_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_round_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey_circle | `PNG/Green/Double/check_round_grey_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_round_grey_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_round_circle | `PNG/Green/Double/check_round_round_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_round_round_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color | `PNG/Green/Double/check_square_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_checkmark | `PNG/Green/Double/check_square_color_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_color_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_cross | `PNG/Green/Double/check_square_color_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_color_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_square | `PNG/Green/Double/check_square_color_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_color_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_checkmark | `PNG/Green/Double/check_square_grey_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_grey_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_cross | `PNG/Green/Double/check_square_grey_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_grey_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_square | `PNG/Green/Double/check_square_grey_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/check_square_grey_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_checkmark | `PNG/Green/Double/icon_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_circle | `PNG/Green/Double/icon_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_cross | `PNG/Green/Double/icon_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_checkmark | `PNG/Green/Double/icon_outline_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_outline_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_circle | `PNG/Green/Double/icon_outline_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_outline_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_cross | `PNG/Green/Double/icon_outline_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_outline_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_square | `PNG/Green/Double/icon_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_square | `PNG/Green/Double/icon_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/icon_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_hangle | `PNG/Green/Double/slide_hangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_hangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color | `PNG/Green/Double/slide_horizontal_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_horizontal_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section | `PNG/Green/Double/slide_horizontal_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_horizontal_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section_wide | `PNG/Green/Double/slide_horizontal_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_horizontal_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color | `PNG/Green/Double/slide_vertical_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_vertical_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section | `PNG/Green/Double/slide_vertical_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_vertical_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section_wide | `PNG/Green/Double/slide_vertical_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/slide_vertical_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star | `PNG/Green/Double/star.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Green/star.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e | `PNG/Grey/Double/arrow_basic_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e_small | `PNG/Grey/Double/arrow_basic_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n | `PNG/Grey/Double/arrow_basic_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n_small | `PNG/Grey/Double/arrow_basic_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s | `PNG/Grey/Double/arrow_basic_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s_small | `PNG/Grey/Double/arrow_basic_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w | `PNG/Grey/Double/arrow_basic_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w_small | `PNG/Grey/Double/arrow_basic_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_basic_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e | `PNG/Grey/Double/arrow_decorative_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e_small | `PNG/Grey/Double/arrow_decorative_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n | `PNG/Grey/Double/arrow_decorative_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n_small | `PNG/Grey/Double/arrow_decorative_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s | `PNG/Grey/Double/arrow_decorative_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s_small | `PNG/Grey/Double/arrow_decorative_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w | `PNG/Grey/Double/arrow_decorative_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w_small | `PNG/Grey/Double/arrow_decorative_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/arrow_decorative_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_border | `PNG/Grey/Double/button_rectangle_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_border | `PNG/Grey/Double/button_rectangle_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_flat | `PNG/Grey/Double/button_rectangle_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gloss | `PNG/Grey/Double/button_rectangle_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gradient | `PNG/Grey/Double/button_rectangle_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Grey/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_flat | `PNG/Grey/Double/button_rectangle_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gloss | `PNG/Grey/Double/button_rectangle_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gradient | `PNG/Grey/Double/button_rectangle_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Grey/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_border | `PNG/Grey/Double/button_round_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_border | `PNG/Grey/Double/button_round_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_flat | `PNG/Grey/Double/button_round_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gloss | `PNG/Grey/Double/button_round_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gradient | `PNG/Grey/Double/button_round_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Grey/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_flat | `PNG/Grey/Double/button_round_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gloss | `PNG/Grey/Double/button_round_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gradient | `PNG/Grey/Double/button_round_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Grey/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_border | `PNG/Grey/Double/button_square_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_border | `PNG/Grey/Double/button_square_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_flat | `PNG/Grey/Double/button_square_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gloss | `PNG/Grey/Double/button_square_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gradient | `PNG/Grey/Double/button_square_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Grey/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_flat | `PNG/Grey/Double/button_square_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gloss | `PNG/Grey/Double/button_square_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gradient | `PNG/Grey/Double/button_square_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Grey/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_color | `PNG/Grey/Double/check_round_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_round_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey_circle | `PNG/Grey/Double/check_round_grey_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_round_grey_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_round_circle | `PNG/Grey/Double/check_round_round_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_round_round_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color | `PNG/Grey/Double/check_square_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_checkmark | `PNG/Grey/Double/check_square_color_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_color_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_cross | `PNG/Grey/Double/check_square_color_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_color_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_square | `PNG/Grey/Double/check_square_color_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_color_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_checkmark | `PNG/Grey/Double/check_square_grey_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_grey_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_cross | `PNG/Grey/Double/check_square_grey_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_grey_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_square | `PNG/Grey/Double/check_square_grey_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/check_square_grey_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_checkmark | `PNG/Grey/Double/icon_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_circle | `PNG/Grey/Double/icon_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_cross | `PNG/Grey/Double/icon_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_checkmark | `PNG/Grey/Double/icon_outline_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_outline_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_circle | `PNG/Grey/Double/icon_outline_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_outline_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_cross | `PNG/Grey/Double/icon_outline_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_outline_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_square | `PNG/Grey/Double/icon_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_square | `PNG/Grey/Double/icon_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/icon_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_hangle | `PNG/Grey/Double/slide_hangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_hangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color | `PNG/Grey/Double/slide_horizontal_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_horizontal_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section | `PNG/Grey/Double/slide_horizontal_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_horizontal_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section_wide | `PNG/Grey/Double/slide_horizontal_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_horizontal_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color | `PNG/Grey/Double/slide_vertical_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_vertical_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section | `PNG/Grey/Double/slide_vertical_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_vertical_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section_wide | `PNG/Grey/Double/slide_vertical_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/slide_vertical_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star | `PNG/Grey/Double/star.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Grey/star.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e | `PNG/Red/Double/arrow_basic_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e_small | `PNG/Red/Double/arrow_basic_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n | `PNG/Red/Double/arrow_basic_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n_small | `PNG/Red/Double/arrow_basic_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s | `PNG/Red/Double/arrow_basic_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s_small | `PNG/Red/Double/arrow_basic_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w | `PNG/Red/Double/arrow_basic_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w_small | `PNG/Red/Double/arrow_basic_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_basic_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e | `PNG/Red/Double/arrow_decorative_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e_small | `PNG/Red/Double/arrow_decorative_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n | `PNG/Red/Double/arrow_decorative_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n_small | `PNG/Red/Double/arrow_decorative_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s | `PNG/Red/Double/arrow_decorative_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s_small | `PNG/Red/Double/arrow_decorative_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w | `PNG/Red/Double/arrow_decorative_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w_small | `PNG/Red/Double/arrow_decorative_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/arrow_decorative_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_border | `PNG/Red/Double/button_rectangle_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_border | `PNG/Red/Double/button_rectangle_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_flat | `PNG/Red/Double/button_rectangle_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gloss | `PNG/Red/Double/button_rectangle_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gradient | `PNG/Red/Double/button_rectangle_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Red/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_flat | `PNG/Red/Double/button_rectangle_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gloss | `PNG/Red/Double/button_rectangle_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gradient | `PNG/Red/Double/button_rectangle_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Red/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_border | `PNG/Red/Double/button_round_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_border | `PNG/Red/Double/button_round_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_flat | `PNG/Red/Double/button_round_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gloss | `PNG/Red/Double/button_round_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gradient | `PNG/Red/Double/button_round_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Red/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_flat | `PNG/Red/Double/button_round_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gloss | `PNG/Red/Double/button_round_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gradient | `PNG/Red/Double/button_round_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Red/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_border | `PNG/Red/Double/button_square_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_border | `PNG/Red/Double/button_square_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_flat | `PNG/Red/Double/button_square_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gloss | `PNG/Red/Double/button_square_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gradient | `PNG/Red/Double/button_square_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Red/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_flat | `PNG/Red/Double/button_square_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gloss | `PNG/Red/Double/button_square_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gradient | `PNG/Red/Double/button_square_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Red/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_color | `PNG/Red/Double/check_round_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_round_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey_circle | `PNG/Red/Double/check_round_grey_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_round_grey_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_round_circle | `PNG/Red/Double/check_round_round_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_round_round_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color | `PNG/Red/Double/check_square_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_checkmark | `PNG/Red/Double/check_square_color_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_color_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_cross | `PNG/Red/Double/check_square_color_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_color_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_square | `PNG/Red/Double/check_square_color_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_color_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_checkmark | `PNG/Red/Double/check_square_grey_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_grey_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_cross | `PNG/Red/Double/check_square_grey_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_grey_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_square | `PNG/Red/Double/check_square_grey_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/check_square_grey_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_checkmark | `PNG/Red/Double/icon_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_circle | `PNG/Red/Double/icon_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_cross | `PNG/Red/Double/icon_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_checkmark | `PNG/Red/Double/icon_outline_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_outline_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_circle | `PNG/Red/Double/icon_outline_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_outline_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_cross | `PNG/Red/Double/icon_outline_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_outline_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_square | `PNG/Red/Double/icon_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_square | `PNG/Red/Double/icon_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/icon_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_hangle | `PNG/Red/Double/slide_hangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_hangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color | `PNG/Red/Double/slide_horizontal_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_horizontal_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section | `PNG/Red/Double/slide_horizontal_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_horizontal_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section_wide | `PNG/Red/Double/slide_horizontal_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_horizontal_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color | `PNG/Red/Double/slide_vertical_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_vertical_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section | `PNG/Red/Double/slide_vertical_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_vertical_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section_wide | `PNG/Red/Double/slide_vertical_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/slide_vertical_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star | `PNG/Red/Double/star.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Red/star.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e | `PNG/Yellow/Double/arrow_basic_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_e_small | `PNG/Yellow/Double/arrow_basic_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n | `PNG/Yellow/Double/arrow_basic_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_n_small | `PNG/Yellow/Double/arrow_basic_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s | `PNG/Yellow/Double/arrow_basic_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_s_small | `PNG/Yellow/Double/arrow_basic_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w | `PNG/Yellow/Double/arrow_basic_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_basic_w_small | `PNG/Yellow/Double/arrow_basic_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_basic_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e | `PNG/Yellow/Double/arrow_decorative_e.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_e.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_e_small | `PNG/Yellow/Double/arrow_decorative_e_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_e_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n | `PNG/Yellow/Double/arrow_decorative_n.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_n.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_n_small | `PNG/Yellow/Double/arrow_decorative_n_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_n_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s | `PNG/Yellow/Double/arrow_decorative_s.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_s.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_s_small | `PNG/Yellow/Double/arrow_decorative_s_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_s_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w | `PNG/Yellow/Double/arrow_decorative_w.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_w.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| arrow_decorative_w_small | `PNG/Yellow/Double/arrow_decorative_w_small.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/arrow_decorative_w_small.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_border | `PNG/Yellow/Double/button_rectangle_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_border | `PNG/Yellow/Double/button_rectangle_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_flat | `PNG/Yellow/Double/button_rectangle_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gloss | `PNG/Yellow/Double/button_rectangle_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_gradient | `PNG/Yellow/Double/button_rectangle_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_depth_line | `PNG/Yellow/Double/button_rectangle_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_flat | `PNG/Yellow/Double/button_rectangle_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gloss | `PNG/Yellow/Double/button_rectangle_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_gradient | `PNG/Yellow/Double/button_rectangle_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_rectangle_line | `PNG/Yellow/Double/button_rectangle_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_rectangle_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_border | `PNG/Yellow/Double/button_round_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_border | `PNG/Yellow/Double/button_round_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_flat | `PNG/Yellow/Double/button_round_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gloss | `PNG/Yellow/Double/button_round_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_gradient | `PNG/Yellow/Double/button_round_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_depth_line | `PNG/Yellow/Double/button_round_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_flat | `PNG/Yellow/Double/button_round_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gloss | `PNG/Yellow/Double/button_round_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_gradient | `PNG/Yellow/Double/button_round_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_round_line | `PNG/Yellow/Double/button_round_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_round_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_border | `PNG/Yellow/Double/button_square_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_border | `PNG/Yellow/Double/button_square_depth_border.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_depth_border.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_flat | `PNG/Yellow/Double/button_square_depth_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_depth_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gloss | `PNG/Yellow/Double/button_square_depth_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_depth_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_gradient | `PNG/Yellow/Double/button_square_depth_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_depth_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_depth_line | `PNG/Yellow/Double/button_square_depth_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_depth_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_flat | `PNG/Yellow/Double/button_square_flat.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_flat.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gloss | `PNG/Yellow/Double/button_square_gloss.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_gloss.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_gradient | `PNG/Yellow/Double/button_square_gradient.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_gradient.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| button_square_line | `PNG/Yellow/Double/button_square_line.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/button_square_line.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_color | `PNG/Yellow/Double/check_round_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_round_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_grey_circle | `PNG/Yellow/Double/check_round_grey_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_round_grey_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_round_round_circle | `PNG/Yellow/Double/check_round_round_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_round_round_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color | `PNG/Yellow/Double/check_square_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_checkmark | `PNG/Yellow/Double/check_square_color_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_color_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_cross | `PNG/Yellow/Double/check_square_color_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_color_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_color_square | `PNG/Yellow/Double/check_square_color_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_color_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_checkmark | `PNG/Yellow/Double/check_square_grey_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_grey_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_cross | `PNG/Yellow/Double/check_square_grey_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_grey_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| check_square_grey_square | `PNG/Yellow/Double/check_square_grey_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/check_square_grey_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_checkmark | `PNG/Yellow/Double/icon_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_circle | `PNG/Yellow/Double/icon_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_cross | `PNG/Yellow/Double/icon_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_checkmark | `PNG/Yellow/Double/icon_outline_checkmark.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_outline_checkmark.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_circle | `PNG/Yellow/Double/icon_outline_circle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_outline_circle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_cross | `PNG/Yellow/Double/icon_outline_cross.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_outline_cross.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_outline_square | `PNG/Yellow/Double/icon_outline_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_outline_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| icon_square | `PNG/Yellow/Double/icon_square.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/icon_square.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_hangle | `PNG/Yellow/Double/slide_hangle.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_hangle.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color | `PNG/Yellow/Double/slide_horizontal_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_horizontal_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section | `PNG/Yellow/Double/slide_horizontal_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_horizontal_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_horizontal_color_section_wide | `PNG/Yellow/Double/slide_horizontal_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_horizontal_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color | `PNG/Yellow/Double/slide_vertical_color.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_vertical_color.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section | `PNG/Yellow/Double/slide_vertical_color_section.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_vertical_color_section.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| slide_vertical_color_section_wide | `PNG/Yellow/Double/slide_vertical_color_section_wide.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/slide_vertical_color_section_wide.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |
| star | `PNG/Yellow/Double/star.png` | UI sprites | `Assets/UI/Kenney UI Pack/Sprites/Yellow/star.png` | PNG | HUD and menu sprite | 2× PNG | — | CC0 | Single sprite |

## Generated import support

| Asset | Unity path | Intended use |
| --- | --- | --- |
| Zombie Atlas | `Assets/Materials/Zombie Apocalypse Kit/Zombie Atlas.mat` | Shared URP/Lit material. Uses the Quaternius CC0 atlas and the imported kit material as its base. |

## Identical source files represented by one asset

| Original Downloads path | Existing imported equivalent |
| --- | --- |
| `kenney_impact-sounds/Audio/footstep_carpet_002.ogg` | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_carpet_001.ogg` |
| `kenney_impact-sounds/Audio/footstep_carpet_004.ogg` | `Assets/Audio/SFX/Kenney Impact Sounds/footstep_carpet_003.ogg` |
| `kenney_ui-pack/PNG/Green/Double/check_round_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey.png` |
| `kenney_ui-pack/PNG/Green/Double/check_square_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_horizontal_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_horizontal_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_horizontal_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_vertical_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_vertical_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section.png` |
| `kenney_ui-pack/PNG/Green/Double/slide_vertical_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Green/Double/star_outline.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline.png` |
| `kenney_ui-pack/PNG/Green/Double/star_outline_depth.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline_depth.png` |
| `kenney_ui-pack/PNG/Grey/Double/check_round_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey.png` |
| `kenney_ui-pack/PNG/Grey/Double/check_square_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_horizontal_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_horizontal_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_horizontal_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_vertical_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_vertical_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section.png` |
| `kenney_ui-pack/PNG/Grey/Double/slide_vertical_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Grey/Double/star_outline.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline.png` |
| `kenney_ui-pack/PNG/Grey/Double/star_outline_depth.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline_depth.png` |
| `kenney_ui-pack/PNG/Red/Double/check_round_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey.png` |
| `kenney_ui-pack/PNG/Red/Double/check_square_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_horizontal_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_horizontal_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_horizontal_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_vertical_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_vertical_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section.png` |
| `kenney_ui-pack/PNG/Red/Double/slide_vertical_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Red/Double/star_outline.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline.png` |
| `kenney_ui-pack/PNG/Red/Double/star_outline_depth.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline_depth.png` |
| `kenney_ui-pack/PNG/Yellow/Double/check_round_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_round_grey.png` |
| `kenney_ui-pack/PNG/Yellow/Double/check_square_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/check_square_grey.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_horizontal_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_horizontal_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_horizontal_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_horizontal_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_vertical_grey.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_vertical_grey_section.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section.png` |
| `kenney_ui-pack/PNG/Yellow/Double/slide_vertical_grey_section_wide.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/slide_vertical_grey_section_wide.png` |
| `kenney_ui-pack/PNG/Yellow/Double/star_outline.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline.png` |
| `kenney_ui-pack/PNG/Yellow/Double/star_outline_depth.png` | `Assets/UI/Kenney UI Pack/Sprites/Blue/star_outline_depth.png` |
