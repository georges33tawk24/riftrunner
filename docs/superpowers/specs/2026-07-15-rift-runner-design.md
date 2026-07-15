# Rift Runner: Lost Render — Game Design Specification

## Product Goal

Build a polished, replayable landscape action-platformer for Android and iOS. The first release proves that movement, shooting, substantial handcrafted levels, upgrades, and boss combat are enjoyable before adding more realities or live-service complexity.

The player is a sci-fi courier pulled through a damaged portal. To return home, the courier must recover portal cores from hostile realities. The launch world is a pixel-art cyberpunk market reality invaded by the same smooth-rendered aliens and robots that damaged the courier's portal. The courier, invaders, and suit UI remain visibly smooth while the native environment is pixel-rendered; portal glitches, scan lines, and short transition effects make this contrast an intentional story device rather than an accidental asset mismatch.

Working title: **Rift Runner: Lost Render**.

## Audience and Experience

- Audience: mobile players who enjoy accessible action, character progression, short sessions, and completion goals.
- Orientation: landscape, designed around 16:9 while respecting safe areas and wider devices.
- Session target: 6–10 minutes for a normal-stage first clear, 8–12 minutes for the boss stage including its approach, and 15–25 minutes for a typical multi-stage play session.
- Feel: responsive, forgiving, energetic, and readable on a phone screen.
- MVP success: testers willingly replay stages, understand controls without explanation, and can distinguish attacks and hazards during busy encounters.

## Core Loop

1. Choose a stage from the current world map.
2. Traverse a substantial platforming route, explore optional branches, and defeat enemy encounters.
3. Collect coins, energy shards, and temporary upgrade choices.
4. Reach the exit or defeat the boss.
5. Receive rewards, improve equipment, and unlock the next stage.
6. Replay for a better rating, missing rewards, and daily objectives.

Failure returns the player to the stage-select screen with collected soft currency but without stage-completion rewards. No paid currency is lost.

## Launch Scope

### Playable Content

- One playable courier using the supplied character sprite pack.
- One pixel-art cyberpunk market reality containing five normal stages and one boss stage.
- The complete supplied environment set: 100 terrain tiles, five-layer day and night backgrounds, illumination overlay, lamps, signboards, terrace props, vending machines, and animated card/money objects.
- Five alien enemy archetypes from the supplied alien pack:
  - flying shooter;
  - ground chaser;
  - leaping attacker;
  - armored bruiser;
  - elite variant with a modified attack pattern.
- One robot boss built from the third robot character and supplemental projectile, warning, and impact effects.
- Three usable weapon families: rapid blaster, heavy plasma gun, and close-range hammer.
- Twelve temporary run upgrades, including damage, attack speed, ricochet, explosive impact, shield, movement speed, double shot, critical chance, healing, drone assist, slow effect, and coin bonus.
- Persistent weapon levels and player health/damage upgrades.
- Basic daily objective rotation using existing stage content.

### Explicitly Deferred

- Additional reality styles beyond the cyberpunk market launch world.
- A gameplay-changing cross-style transformation; launch rendering differences are presentation only.
- Additional playable heroes.
- Multiplayer, PvP, clans, chat, and server-authoritative features.
- Cloud save, achievements, leaderboards, ads, in-app purchases, and a season pass.
- Procedural level generation.
- Narrative cinematics and voice acting.

These features may be added only after the core gameplay is validated.

## Controls and Player Movement

The game uses the supplied mobile-control assets, tinted cyan/purple and rendered with reduced opacity.

- Bottom-left: separated left/right controls, which are more precise for a side-scrolling platformer than an analog joystick.
- Bottom-right: jump, fire, and dash buttons.
- Top-right: pause button.
- Jump supports coyote time, input buffering, variable jump height, and one unlockable air jump.
- The courier can run, jump, wall-slide, and dash. Completing stage three permanently unlocks short jetpack bursts for later stages and replays.
- Holding fire targets the nearest valid enemy in a forward-biased range. Movement direction controls facing; the targeting system avoids requiring a second aiming joystick.
- The hammer replaces firing with a short assisted lunge toward a nearby target.

Touch targets remain at least 48 logical points and are inset from screen edges and device cutouts. Control positions and opacity are configurable in settings.

## World Art Direction

The cyberpunk environment is native to the launch reality and is rendered with a pixel-perfect camera, point-filtered 32×32 terrain tiles, and five-layer parallax backgrounds. Day, dusk, and night palettes are created from the supplied day/night layers and illumination overlay. Smooth-rendered characters use their original animation frames, while portal entry, checkpoints, damage transitions, and exits briefly pixelate or split their silhouettes into colored channels. The smooth sci-fi HUD is the courier's suit display and therefore remains visually separate from the world.

Terrain silhouettes must read clearly before decoration. Functional tile layers contain ground, one-way platforms, walls, hazards, and arena gates. Non-colliding detail layers add edges, roof trim, pipes, signs, lamps, terraces, vending machines, cables, foreground occlusion, and controlled visual wear. Props must establish landmarks and guide movement; they are not scattered uniformly. Every supplied environment category appears in the launch world, but no stage is required to use every prop variant.

## Stage and Encounter Design

Stages are handcrafted from reusable room segments but assembled into distinct authored routes. A normal stage contains 220–320 tiles of critical-path traversal, three checkpoints including the start, four to six combat encounters, at least two traversal set pieces, one optional reward route, one hidden portal-fragment route, and a clear exit. The target is 6–10 minutes on a careful first clear and 3–6 minutes for an upgraded replay. No normal stage may be completable in 40 seconds using the abilities available when it first unlocks.

Critical-path rooms alternate traversal, combat, recovery, and discovery so the level does not feel like one long corridor. Optional branches reconnect to the main route and take 30–90 seconds. Checkpoints are placed after meaningful progress, never immediately before every encounter. Falling into a pit or touching a lethal hazard returns the player to the nearest checkpoint with health damage instead of causing an instant restart.

Combat arenas temporarily lock their exits. Enemy waves are short and telegraphed, active enemy counts stay within the mobile performance budget, and arena geometry always provides room to evade. A stage introduces at most one new hazard and one new enemy behavior, then recombines earlier lessons. The robot boss uses three readable attacks and gains a faster combined pattern below 40% health.

### Launch Stage Blueprint

1. **Breach Alley — 6–8 minutes:** portal-arrival tutorial through a daylit market edge, two simple alien introductions, rooftop detour, three checkpoints, four encounters, and a hidden fragment behind the first wall-slide route.
2. **Neon Bazaar — 7–9 minutes:** denser vertical market at dusk, five encounters across street and terrace elevations, signboard landmarks, a vending-machine reward room, and the first leaping attacker.
3. **Transit Spine — 7–10 minutes:** long horizontal-to-vertical route using lifts, narrow maintenance shafts, moving platforms, five encounters, and a jetpack unlock sequence followed by a safe jetpack tutorial chamber.
4. **Flooded Undercity — 8–10 minutes:** night route with electrified floor cycles, alternate high and low paths, six encounters, lighting-based warnings, and an optional elite arena with a large currency cache.
5. **Rift Foundry — 8–10 minutes:** the most demanding normal stage, combining wall movement, jetpack gaps, arena gates, all alien archetypes, six encounters, three checkpoints, and two branches that reconnect before the exit portal.
6. **Core Citadel — 8–12 minutes:** a three-to-four-minute guarded approach with two encounters and one checkpoint, followed by a multi-pattern robot boss arena lasting approximately three to five minutes on a first clear.

Each normal stage uses a different route silhouette and dominant landmark. A level-layout validator checks required checkpoints, encounter counts, branches, fragment placement, estimated route length, reachable exit, and accidental shortcut paths before a scene is accepted.

Stage ratings use three goals:

- complete the stage;
- finish above a health threshold;
- collect the hidden portal fragment.

Ratings unlock rewards and provide replay motivation without blocking normal progression.

## Progression and Retention

The launch economy uses coins as the primary soft currency and energy shards as stage rewards for equipment upgrades. The first release does not use a play-limiting energy timer.

- Coins upgrade weapon levels and baseline stats.
- Energy shards unlock weapon traits at fixed milestones.
- Stage rewards are deterministic and displayed before play.
- Daily objectives offer three tasks drawn from completed content and refresh locally once per calendar day.
- A seven-day introductory mission chain unlocks the hammer; missed days do not reset the chain.

Retention is measured through enjoyable goals rather than forced waiting. Rewarded ads and purchases remain behind platform-service interfaces and are not enabled in the MVP.

## UI and Presentation

The supplied mobile-game UI pack provides the home, stage/character selection, inventory, weapon, store-ready, currency, options, achievements, and leaderboard-ready visual language. MVP screens are:

- splash/loading;
- home;
- world/stage select;
- weapon/equipment;
- gameplay HUD;
- pause/settings;
- victory/reward;
- defeat;
- daily objectives.

Unused store, leaderboard, mail, and multi-champion screens remain excluded until their systems exist. The gameplay HUD prioritizes health, current weapon, temporary upgrade status, and controls. Menus use the smooth sci-fi UI even when later realities use different in-world rendering styles.

## Audio

The supplied cyberpunk audio pack provides menu/battle music, gunshots, weapon-change sounds, and portal effects. WAV files are used as import masters; runtime assets use platform-appropriate compression and looping settings.

Additional short effects are required for jump, land, dash, player damage, enemy damage/death, coin pickup, checkpoint, menu selection, confirmation, and cancellation. Missing effects may use temporary generated or licensed placeholders during development and must be replaced or cleared for commercial use before release.

## Technical Architecture

Source development targets Unity 2021.3.3f1 and a compatibility-safe C# API subset. This Mac does not currently contain a runnable Unity editor, so compilation, scene-generation, and play-mode validation occur when the project is opened on the Unity-equipped publishing computer. If that computer uses Unity 6.3 LTS, it performs the project upgrade once and the upgraded project becomes the sole version used for final Android/iOS verification. Systems communicate through small public interfaces and events rather than scene-wide object searches.

### Runtime Components

- **Bootstrap and Game Flow:** initializes services and owns transitions among menu, stage, victory, and defeat states.
- **Input:** translates touch, keyboard, and gamepad input into the same player commands. This keeps editor testing independent from mobile controls.
- **Character Controller:** owns grounded movement, jumping, wall interaction, dash, jetpack, animation state, and collision responses.
- **Combat:** owns weapons, targeting, projectiles, damage, health, status effects, and temporary upgrades.
- **Enemy AI:** uses small state machines for idle, pursue, attack, recovery, hit, and death behaviors.
- **Stage:** owns checkpoints, encounter gates, spawn definitions, collectibles, objectives, and completion.
- **Progression:** owns currencies, unlocks, weapon levels, stage ratings, and daily objectives.
- **UI:** presents state and emits user intent without directly changing gameplay data.
- **Audio:** routes music, ambience, and effects through pooled sources and saved volume settings.
- **Save:** serializes versioned player progress and settings to local storage using an atomic write and backup copy.
- **Platform Services:** defines disabled-by-default adapters for analytics, cloud save, ads, purchases, achievements, and leaderboards.

### Data Flow

Static tuning lives in ScriptableObject assets for weapons, upgrades, enemies, stages, and rewards. Runtime systems create session state from those definitions. Gameplay events update the HUD and analytics interface. Only the progression service can change persistent player data, and it requests a save after meaningful changes.

Scenes contain composition and presentation, while reusable behavior lives in prefabs and focused scripts. A persistent bootstrap scene loads menu and gameplay scenes additively or through controlled transitions. Because the local Mac does not currently have a runnable Unity editor, deterministic editor tooling imports source assets, configures sprites and tile palettes, and generates the six authored scenes from version-controlled layout definitions when the project is opened on the publishing computer. Generated scenes remain editable and are validated before mobile builds.

## Asset Organization

Imported assets are copied from the supplied archives into project-owned folders while preserving their license files outside Unity's runtime Resources paths.

```text
Assets/RiftRunner/
  Art/Characters
  Art/Enemies
  Art/Bosses
  Art/Environments
  Art/Environments/Tiles
  Art/Environments/Backgrounds
  Art/Environments/Props
  Art/UI
  Audio/Music
  Audio/SFX
  Data
  Data/Levels
  Prefabs
  Scenes
  Scripts
  Tests
```

PNG frame sequences are the default animation source for the MVP. Spine runtimes are not required initially, which reduces dependency and licensing risk. Sprite import settings, pivots, pixels-per-unit, filtering, and compression are standardized per asset category. Pixel environment textures use point filtering, no mipmaps, and a fixed 32-pixels-per-unit grid; smooth character and UI textures use category-specific filtering without changing gameplay scale.

## Reliability and Error Handling

- Missing optional audio, analytics, ads, or platform services do not prevent gameplay.
- Required gameplay definitions fail fast in development builds with a clear asset name and validation message.
- Save data includes a schema version, validates values on load, and falls back to the latest backup if the primary file is corrupt.
- Scene transitions reject duplicate requests and display a loading overlay during asynchronous work.
- Mobile pause, focus loss, and app suspension trigger a progress/settings save and safely pause gameplay.
- Unsupported screen ratios use safe-area padding and extended backgrounds rather than stretched controls.

## Performance and Accessibility

- Target: stable 60 FPS on representative mid-range Android and iOS devices; gracefully fall back to 30 FPS if configured.
- Pool projectiles, impacts, collectibles, and common enemies.
- Keep active enemy counts and transparent effects bounded by stage budgets.
- Use compressed audio, sprite atlases, and platform-specific texture limits.
- Include music/SFX sliders, vibration toggle, reduced screen-shake option, and configurable control opacity/position.
- Do not encode required gameplay information by color alone; attacks use motion, shape, and warning timing.

## Verification Strategy

### Automated Tests

- Edit-mode tests for damage, health, currency, unlocks, stage ratings, daily objective selection, save migration, and corrupted-save recovery.
- Play-mode tests for scene flow, checkpoint respawn, encounter completion, victory/defeat transitions, and touch-command routing.
- Editor tests for asset import rules, level-layout validation, tile collision assignments, checkpoint order, branch reconnection, and all six generated scenes.

### Manual Validation

- Keyboard/gamepad editor pass for every stage.
- Timed first-clear and optimized-route passes confirming normal stages meet their 6–10 minute first-clear target and cannot be completed in 40 seconds with unlock-appropriate abilities.
- Android and iOS device passes for controls, safe areas, pause/resume, audio, heat, memory, and frame rate.
- First-time-user test without verbal instructions.
- Repeated progression test from fresh save through boss completion.
- Airplane-mode test confirming all MVP gameplay works offline.

## Delivery Milestones

1. Project foundation, asset import pipeline, input abstraction, and one gray-box test scene.
2. Responsive character movement and touch controls.
3. One weapon, one enemy, damage, checkpoints, and complete stage flow.
4. Five enemy archetypes, three weapons, upgrades, and first polished stage.
5. Five stages, robot boss, rewards, progression, and save system.
6. Final UI/audio integration, daily objectives, optimization, tests, and device-ready builds.

The first playable milestone is intentionally gray-boxed so movement and combat can be validated before decorative level production.
