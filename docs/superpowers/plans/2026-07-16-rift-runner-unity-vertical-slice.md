# Rift Runner Unity Vertical Slice Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan task-by-task. Steps use checkbox syntax for tracking.

**Goal:** Turn the reviewed editor-independent core into a generated, playable Unity landscape slice with touch/keyboard controls, platforming, shooting, one alien, checkpoints, respawn, and stage completion.

**Architecture:** Existing types under RiftRunner.Input, Movement, Combat, Enemies, Stage, and Progression remain the authoritative rules. Thin MonoBehaviour adapters translate Unity input, physics, collisions, animation, and UI into those APIs. Runtime adapters are compile-checked against the locally available Unity 2021.3 WebGL managed assemblies; editor scene generation is source-reviewed locally and executed first on the Unity-equipped computer.

**Tech Stack:** Unity 2021.3.3f1-compatible C# 9, Unity 2D physics, uGUI/EventSystem, Unity Test Framework, dependency-free .NET core tests, deterministic editor scene builder.

## Global Constraints

- Project root: /Users/user/Documents/game/RiftRunner.
- Runtime namespace prefix: RiftRunner; editor namespace: RiftRunner.Editor.
- Reference resolution: 1920×1080 landscape with safe-area-aware touch controls.
- Keyboard and touch produce the same PlayerCommand contract.
- No scene-wide FindObjectOfType calls; dependencies are serialized or configured explicitly.
- No ads, purchases, analytics, cloud save, network, or Spine runtime.
- Missing optional art/audio must not stop gameplay.
- All existing 63 core tests remain green.
- Runtime adapter compile checks must not modify production source.
- The default mode is the local blocking compile gate for non-uGUI adapters, requires only built-in WebGL engine assemblies, and excludes only `Scripts/Input/TouchActionButton.cs` plus future `Scripts/UI/**/*.cs` paths.
- The publishing computer must also pass mandatory strict uGUI mode against `UNITY_UGUI_ASSEMBLY` or the default managed-directory `UnityEngine.UI.dll` from `com.unity.ugui`; strict mode validates the excluded uGUI adapters, and `UnityEngine.UIModule.dll` is not a substitute.
- Unity Editor execution remains a publishing-computer gate and must be documented, never claimed locally.

---

## Task 1: Add Unity Runtime Compile-Check Infrastructure

**Files:**
- Create: Tools/RiftRunner.UnityCompileCheck/RiftRunner.UnityCompileCheck.csproj
- Create: Tools/RiftRunner.UnityCompileCheck/UnityCompileSmoke.cs
- Create: Tools/RiftRunner.UnityCompileCheck/UnityUGUICompileSmoke.cs
- Create: Tools/run-runtime-compile-check.sh
- Modify: .gitignore
- Modify: RiftRunner/README.md

**Produces:** A two-layer command that establishes a built-in-only local runtime baseline and adds a mandatory publishing-computer uGUI package gate without pretending to run Unity.

- [ ] Default mode locates UnityEngine.CoreModule.dll, Physics2DModule.dll, and InputLegacyModule.dll under /Applications/Unity/Hub/Editor/2021.3.3f1/PlaybackEngines/WebGLSupport/Managed; fail with a clear missing-assembly message.
- [ ] Create a netstandard2.1 compile-only project whose default mode includes Core plus all non-Editor runtime scripts except `Scripts/Input/TouchActionButton.cs` and future `Scripts/UI/**/*.cs` paths, and references built-in assemblies without copying them.
- [ ] Run default mode before adapters exist and capture the clean local baseline from the repository and an external working directory.
- [ ] Add `--require-ugui`/`UNITY_UGUI_ASSEMBLY` strict mode that requires the `com.unity.ugui` `UnityEngine.UI.dll`, includes the uGUI/EventSystems smoke and excluded adapter paths, fails clearly when unavailable, and is mandatory on the publishing computer.
- [ ] Document that this verifies C# references only, not Unity serialization, scenes, physics execution, or Play Mode.
- [ ] Commit as build: add Unity runtime compile check.

## Task 2: Add Unified Unity Input Adapters

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Input/IPlayerInputSource.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Input/PlayerInputRouter.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Input/TouchActionButton.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/InputAdapterContractTests.cs

**Produces:** PlayerCommand IPlayerInputSource.ConsumeCommand() for keyboard and touch.

- [ ] Write Edit Mode contract tests for held versus one-shot input and touch/keyboard parity.
- [ ] Implement PlayerInputRouter around the reviewed PlayerInputBuffer; A/D or arrows move, Space jumps, J fires, K dashes.
- [ ] Implement pointer-down/up buttons for Left, Right, Jump, Fire, and Dash with explicit router configuration.
- [ ] Run core tests and runtime compile check; defer Unity Test Framework execution with its exact command recorded.
- [ ] Commit as feat: add Unity input adapters.

## Task 3: Add the Player Physics and Camera Adapters

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Movement/PlayerMotor2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Movement/PlayerGroundProbe2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Presentation/CameraFollow2D.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/MovementAdapterContractTests.cs

**Produces:** Responsive run, variable jump, coyote/buffered jump, wall slide, facing, and dash behavior.

- [ ] Test configuration rejection and the mapping between JumpWindow/DashTimer state and Unity adapter intent.
- [ ] Use Rigidbody2D velocity with explicit ground/wall probes, 0.12-second jump windows, 0.55-second dash cooldown, bounded fall speed, and variable jump cut.
- [ ] Keep animation output as named state/events so missing sprites cannot stop movement.
- [ ] Implement bounded smooth camera follow with a configurable look-ahead.
- [ ] Run core tests and compile check; commit as feat: add Unity player movement.

## Task 4: Add Unity Health, Targeting, and Weapon Adapters

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/IDamageable.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/DamageableBehaviour.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/Targetable2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/TargetingSensor2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/Projectile2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Combat/PlayerBlaster.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Pooling/ComponentPool.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/CombatAdapterContractTests.cs

**Produces:** Reviewed HealthModel and TargetSelector behavior through pooled Unity projectiles.

- [ ] Test stable target IDs, deterministic candidate ordering, damage forwarding, and pool lifecycle contracts.
- [ ] Build candidates from explicit Targetable2D IDs and select through RiftRunner.Combat.TargetSelector.
- [ ] Fire forward when no target exists; never require a second aim stick.
- [ ] Pool projectiles and impacts; reject duplicate despawn and damage after despawn.
- [ ] Run core tests and compile check; commit as feat: add Unity combat adapters.

## Task 5: Add Alien AI and Presentation Adapter

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Enemies/EnemyController2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Enemies/EnemyAttack2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Presentation/SpriteSequenceAnimator.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/EnemyAdapterContractTests.cs

**Produces:** One ground alien that pursues, attacks, recovers, reacts to hits, and dies.

- [ ] Test mapping of every EnemyState to adapter intent and animation name.
- [ ] Configure detection/attack ranges, movement speed, attack telegraph, recovery, and contact/projectile damage.
- [ ] Stop all movement/attacks permanently after Dead.
- [ ] Allow missing animation clips while preserving gameplay state.
- [ ] Run core tests and compile check; commit as feat: add first alien adapter.

## Task 6: Add Checkpoints, Hazards, Encounters, and Stage Flow

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Stage/Checkpoint2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Stage/Hazard2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Stage/EncounterGate2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Stage/StageExit2D.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Stage/StageController.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/StageAdapterContractTests.cs

**Produces:** Runtime bridge for the reviewed StageProgressModel.

- [ ] Test authored-ID validation, gate lock/unlock, latest-checkpoint respawn, fragment collection, exit blocking, victory, and defeat intents.
- [ ] Hazards apply health damage and request checkpoint respawn rather than scene restart.
- [ ] Encounter gates unlock only when every registered spawned enemy is dead.
- [ ] StageExit2D ignores premature entry and sends one victory transition.
- [ ] Run core tests and compile check; commit as feat: add Unity stage flow.

## Task 7: Generate the Playable Gray-Box Scene

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Editor/VerticalSliceBuilder.cs
- Create: RiftRunner/Assets/RiftRunner/Editor/BuildAutomation.cs
- Create generated: RiftRunner/Assets/RiftRunner/Scenes/VerticalSlice.unity
- Create: RiftRunner/Assets/RiftRunner/Tests/PlayMode/VerticalSliceFlowTests.cs
- Create: RiftRunner/Assets/RiftRunner/Tests/PlayMode/RiftRunner.PlayModeTests.asmdef

**Produces:** Deterministic Bootstrap/VerticalSlice scene generation with no manual hierarchy work.

- [ ] Builder creates camera, player, platforms, walls, pit hazard, checkpoint, one locked encounter, alien, exit, HUD, EventSystem, and mobile controls.
- [ ] Use stable names and serialized references; repeated Build replaces generated content without duplication.
- [ ] Play Mode test asserts spawn, input routing, checkpoint activation, encounter completion, exit gating, and victory.
- [ ] Add publishing-computer commands for scene generation, Edit Mode tests, Play Mode tests, and Mac development build.
- [ ] Source-review generated scene logic locally; execute and verify it in Unity before claiming the scene works.
- [ ] Commit as feat: generate playable vertical slice.

## Task 8: Import Representative Licensed Assets and Audio

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Editor/SuppliedAssetImporter.cs
- Create: RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/
- Create: RiftRunner/Assets/RiftRunner/Audio/RuntimeSamples/
- Create: RiftRunner/Assets/RiftRunner/Licenses/
- Modify: RiftRunner/Assets/RiftRunner/Editor/VerticalSliceBuilder.cs

**Produces:** Hero, one alien, controls, one music loop, blaster/portal effects, and preserved license files in the slice.

- [ ] Copy only required source frames/sounds from the supplied archives; do not import PSD, AI, EPS, Spine, or duplicate MP3/WAV versions.
- [ ] Configure character pivots/filtering, 32-pixel environment conventions, UI texture settings, audio looping/compression, and animation frame order deterministically.
- [ ] Preserve each archive license outside Resources and document source archive names.
- [ ] Replace gray-box presentation while retaining collider and gameplay geometry.
- [ ] Run core tests and compile check; defer visual/audio verification to Unity and record exact checklist.
- [ ] Commit as feat: integrate representative supplied assets.

## Phase 2 Completion Gate

- Core suite passes with zero failures.
- Default runtime compile check succeeds locally with zero warnings/errors.
- Strict uGUI runtime compile check succeeds with zero warnings/errors on the Unity publishing computer before scene generation or publishing claims.
- Whole-branch review finds no Critical/Important issues.
- On the Unity-equipped computer: project imports, scene builder succeeds, Edit Mode and Play Mode tests pass, and the generated scene is playable with keyboard and touch.
- Only after that gate do Phase 3 plans expand to all animations, five aliens, three weapons, upgrades, boss, tile palette, and six production stages.
