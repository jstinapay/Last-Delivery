# Last Delivery

## Technical design

Last Delivery is a single-player Windows demo built with Unity 6000.6.12f1 and Universal Render Pipeline 17.6.0. The player transports an ammunition crate along a roughly 2.75 km highway route. The ride alternates with on-foot combat, mandatory stops, optional supply encounters, and a final handoff.

### Scene and mission flow

**MainMenu** is the release entry scene. Starting the game loads **FinalDelivery**, which holds the route, player, loaded motorcycle, encounter volumes, camp, lighting, and mission UI. Other scenes are isolated development scenes. The Windows profile uses the global release scene list.

**Active → Delivering → Complete.** The player must clear the checkpoint and both mandatory road encounters. The final trigger checks the player's position, the loaded motorcycle's position, and whether the bike is stopped before offering delivery. The handoff animates the crate off the rack and frames the receiver's arrival. The mission commits delivery at the end of the sequence and the UI opens the result and credits. A player death opens the failure screen and offers a restart.

**Route and encounters.** A serialized road centerline lets the HUD estimate distance along the route through its bends. RoadEventDirector activates sites by proximity and coordinates objectives, encounter shots, supplies, and prompts. The checkpoint activates zombie waves and opens its exit when its combat goal is met. The escort then follows the road and provides cover.

### Unity techniques

- **Physics and input.** On-foot movement uses a CharacterController. The bike uses a Rigidbody, two WheelColliders, speed-sensitive steering, service and parking brakes, and lateral grip. The mount system changes rider input and camera priority. Dismount checks query the ground and surrounding obstacles.
- **Combat and navigation.** Weapons raycast from the camera and muzzle so nearby cover can block a shot. Damage targets share an interface. Zombie state logic combines NavMeshAgent pursuit, sight checks, noise investigation, attack timing, and hit and death reactions. Animation layers combine locomotion and gun poses. The shotgun pickup attaches its prop at the animation contact point.
- **Camera and timing.** Cinemachine supplies walking, motorcycle, and cutscene views. Aim adjusts the active camera. Encounter previews pause gameplay and advance their camera zoom on unscaled time. The handoff uses a reframed unloading shot and a receiver dolly.
- **Lighting and materials.** A warm directional light crosses the road at 22° elevation. Cool ambient fill, a dusty skybox, and linear fog from 60 to 185 meters keep the route readable. Shadowless spots mark the service canopy and checkpoint approach. A warm point light covers the handoff. Scene geometry and imported low-poly meshes use URP materials, including a shared zombie-kit atlas.
- **Audio and feedback.** World audio uses spatial sources. Engine loops respond to speed and load. Mission music crossfades as combat and escort states change. Muzzle and atmospheric effects support combat and location cues. The HUD shows health, ammunition, context prompts, and mission progress.
- **Particle systems.** Dust and atmosphere effects in the Final Delivery scene (for example the `Dust particles` material/system) plus muzzle and impact feedback support combat readability and the dry highway mood without hiding the route.
- **Interface and persistence.** uGUI and TextMesh Pro implement menus, HUD, results, and credits. PlayerPrefs stores volume, look sensitivity, and display mode. Menus coordinate time scale, audio, and input. Coroutines manage transitions and delayed failure or completion UI.

### Unity features used

| Feature | Where it is used |
| --- | --- |
| Lighting | URP real-time warm directional sun (22° elevation), cool ambient fill, dusty skybox, linear fog (60–185 m), shadowless spotlights at the service canopy and checkpoint approach, warm point light at the handoff. |
| Materials | URP materials on scene geometry and imported low-poly meshes, including the shared zombie-kit texture atlas. |
| Animations | Character locomotion and gun-pose layers, zombie hit/death reactions, shotgun pickup at its animation contact point, delivery handoff animation. |
| Physics | `CharacterController` on foot; bike `Rigidbody` with two `WheelCollider`s, speed-sensitive steering, service/parking brakes, lateral grip. |
| Collision detection | Character/wheel colliders, encounter and delivery trigger volumes, dismount clearance checks, gate/barricade blockers. |
| PlayerPrefs | Master volume, look sensitivity, and display mode persist via `GameSettings`/`SettingsMenu`. |
| Raycasting | Camera/muzzle weapon raycasts for hits and cover blocking; zombie sight checks; escort/defender target checks. |
| Audio | Spatial world audio, speed/load engine loops, mission music crossfades, menu confirmation sounds. |
| Particle Systems | Dust/atmosphere systems in the Final Delivery scene and short-lived combat feedback effects. |
| Scriptable Objects | URP pipeline/renderer assets, volume profiles, TextMesh Pro style sheets, baked NavMesh data. Gameplay tuning is exposed through serialized component fields rather than custom ScriptableObject classes. |
| AI navigation | Baked NavMesh with `NavMeshAgent` pursuit, sight/noise investigation, attack timing (`ZombieAI`, `MilitaryEscort`). |
| Scene management | `SceneManager` loads `MainMenu` ↔ `FinalDelivery`; build scene order is MainMenu → FinalDelivery (test scenes excluded from the build). |
| Coroutines | Menu transitions, cutscene sequencing, delayed failure/completion/credits flow. |
| Cinemachine | Walking, motorcycle, aim, cutscene, and handoff cameras with priority switching on mount/dismount. |
| ProBuilder | Not used. Route geometry is assembled from imported pack meshes and terrain pieces. |

### Gameplay script reference

Assets/Scripts groups scripts by responsibility. Prefabs group reusable characters, vehicles, and props. Scenes combine those prefabs with route and mission data.

| Folder | Scripts and responsibilities |
| --- | --- |
| Player | **ThirdPersonPlayerController** handles ground movement and action animation. **ThirdPersonCameraOrbit** updates the look target and cursor state. **PlayerMotorcycleRider** boards, seats, and safely dismounts the rider. **PlayerHealth** owns damage and healing. **PlayerHealthHud** presents health. **PlayerDeath** handles death presentation. **FirstAidPouch** stores and consumes a kit. |
| Vehicles | **MotorcycleController** applies chassis, drive, steering, and brake physics. **MotorcycleInput** binds controls to the current rider. **MotorcycleMount** owns seats, dismount points, and boarding state. **MotorcycleVisuals** synchronizes visible wheels and steering. **MotorcycleAudio** blends engine loops. |
| Combat | **PlayerPistolCombat** coordinates aiming, weapon selection, animation, and shotgun pickup. **PistolWeapon** owns ammunition, reload, shot and pellet queries, and weapon effects. **CombatNoise** broadcasts audible cues. **IDamageable** is the damage target contract. **PistolRangeTarget** is a damageable target in the pistol test scene. |
| Zombies | **ZombieAI** manages detection, navigation, attacks, damage, and defeat. |
| Missions | **MissionManager** checks eligibility and commits delivery. **DeliveryPoint** tests the drop zone and measures route distance. **DeliveryCargo** tracks the crate on the bike and at handoff. **MissionCutscenes** runs the briefing, encounter, escort, and handoff. **MilitaryCheckpoint** runs gates and waves. **MilitaryEscort** follows the road and provides cover. **SurvivorDefender** engages enemies from survivor positions. **RoadEventDirector** activates sites and routes interactions. **RoadEvent** owns one site's combat and reward state. |
| Audio | **EnvironmentalSound** plays location sound. **MissionMusic** switches and fades layers in response to the mission and combat. |
| UI | **MainMenu** starts the mission and handles settings and quit confirmation. **MissionMenus** manages pause, failure, completion, and credits. **GameplayHud** presents context, ammunition, objectives, and distance. **SettingsMenu** binds sliders and display controls. **GameSettings** applies and persists those values. |

### Project structure and build

`Assets/Scripts` groups the 34 gameplay scripts by responsibility (table above). `Assets/Prefabs`, `Assets/Scenes`, `Assets/Settings`, and `Assets/UI` hold reusable objects, scenes, pipeline/build configuration, and interface art. Test scenes (`*Test.unity`, `SampleScene`) are development scenes and are excluded from the release build. The Windows build profile (`Assets/Settings/Build Profiles/Windows.asset`) targets Windows x64 and uses the global scene list. A verification build on 10 Dec 2026 succeeded with 0 errors (~141 MB player folder). One known warning remains: Unity reports pre-baked collision is disabled on the `West escarpment` and `East escarpment` meshes; the build currently succeeds, but those import settings should be enabled before upgrading Unity versions.

### Dependencies and asset credits

The package lock records 11 Unity Registry packages and 52 editor-built-in packages — every package resolves with `source: registry` or `source: builtin`; no OpenUPM, Git, or custom-feed packages are used. Core runtime dependencies are Universal RP 17.6.0, Cinemachine 3.1.5, Input System 1.20.1, and Unity UI 2.6.0. IDE integrations, collab-proxy, and the AI assistant package are editor-only and unused at runtime. The manifest and lock file list direct and transitive dependencies. Gameplay scripts and mission setup are project-authored; third-party content is limited to models, textures, animation, UI art, audio, and particle materials (see credits below and the asset inventory).

- Quaternius provides the **Survival Pack**, **Zombie Apocalypse Kit**, and **Universal Animation Library Standard** under CC0. These contribute meshes, textures, rigs, and animation clips.
- Kenney provides the **UI Pack** and **Impact Sounds** under CC0. The inventory lists additional sound effects from Freesound and OpenGameArt with their individual sources and licenses.
- **Big Rock** and **Noise Attack** by Kevin MacLeod (incompetech.com) are used under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The game applies runtime fades and level changes.
- **Rock City Ransom Revised** by Ragnar Random is used under CC0.
- The **Military Bike (Moped)** mesh is a third-party asset. Its creator and redistribution terms are unverified.

The repository's [asset inventory](../ASSET_INVENTORY.md) has detailed credits and source links.
