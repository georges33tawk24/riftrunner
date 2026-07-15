# Rift Runner Core Foundation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox syntax for tracking.

**Goal:** Create an editor-independent, tested gameplay foundation and a Unity 2021.3-compatible project skeleton for the complete Rift Runner launch release.

**Architecture:** Pure C# rules live under RiftRunner/Assets/RiftRunner/Scripts/Core and never reference UnityEngine, allowing the installed .NET SDK to run tests without a Unity editor. Later Unity MonoBehaviours adapt these models to physics, rendering, touch UI, audio, and generated scenes; the same source files compile inside Unity through the runtime assembly definition.

**Tech Stack:** Unity 2021.3.3f1 project format, compatibility-safe C#, .NET 10 dependency-free console tests, Unity Test Framework declarations for later editor verification.

## Global Constraints

- The Unity project root is /Users/user/Documents/game/RiftRunner.
- Source development targets Unity 2021.3.3f1 and a compatibility-safe C# API subset.
- Compilation, scene-generation, and play-mode validation occur on the Unity-equipped publishing computer; this Mac runs all editor-independent core tests.
- Runtime namespace is RiftRunner; editor-only namespace is RiftRunner.Editor.
- Landscape orientation is mandatory; design reference resolution is 1920×1080.
- All launch gameplay works offline and contains no ads, purchases, analytics, cloud save, or network dependency.
- Pure core files must not reference UnityEngine, UnityEditor, filesystem APIs, clocks, or random-number globals.
- Each behavior change follows red-green-refactor using the offline test command.
- Production classes have one responsibility and public inputs are validated at their boundary.

---

## File Structure

~~~text
RiftRunner/
  Assets/RiftRunner/
    Scripts/
      Core/
        Combat/
        Enemies/
        Input/
        Movement/
        Progression/
        Stage/
      RiftRunner.Runtime.asmdef
    Tests/EditMode/RiftRunner.EditModeTests.asmdef
  Packages/manifest.json
  ProjectSettings/ProjectVersion.txt
Tools/RiftRunner.CoreTests/
  AssertEx.cs
  CoreTestAttribute.cs
  Program.cs
  ProjectSmokeTests.cs
  RiftRunner.CoreTests.csproj
~~~

## Task 1: Scaffold the Unity Project and Offline Test Harness

**Files:**
- Create: RiftRunner/ProjectSettings/ProjectVersion.txt
- Create: RiftRunner/Packages/manifest.json
- Create: RiftRunner/Assets/RiftRunner/Scripts/RiftRunner.Runtime.asmdef
- Create: RiftRunner/Assets/RiftRunner/Tests/EditMode/RiftRunner.EditModeTests.asmdef
- Create: Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
- Create: Tools/RiftRunner.CoreTests/CoreTestAttribute.cs
- Create: Tools/RiftRunner.CoreTests/AssertEx.cs
- Create: Tools/RiftRunner.CoreTests/Program.cs
- Create: Tools/RiftRunner.CoreTests/ProjectSmokeTests.cs

**Interfaces:**
- Consumes: installed .NET SDK and Unity 2021.3 project conventions.
- Produces: CoreTestAttribute, AssertEx, and the offline test command used by every later task.

- [ ] **Step 1: Create the project metadata and package manifest**

ProjectVersion.txt:

~~~text
m_EditorVersion: 2021.3.3f1
m_EditorVersionWithRevision: 2021.3.3f1 (af2e63e8f9bd)
~~~

manifest.json:

~~~json
{
  "dependencies": {
    "com.unity.2d.sprite": "1.0.0",
    "com.unity.2d.tilemap": "1.0.0",
    "com.unity.test-framework": "1.1.31",
    "com.unity.ugui": "1.0.0"
  }
}
~~~

- [ ] **Step 2: Create the runtime and Edit Mode assembly definitions**

Runtime assembly:

~~~json
{
  "name": "RiftRunner.Runtime",
  "rootNamespace": "RiftRunner",
  "autoReferenced": true
}
~~~

Edit Mode test assembly:

~~~json
{
  "name": "RiftRunner.EditModeTests",
  "rootNamespace": "RiftRunner.Tests.EditMode",
  "references": ["RiftRunner.Runtime"],
  "optionalUnityReferences": ["TestAssemblies"],
  "includePlatforms": ["Editor"]
}
~~~

- [ ] **Step 3: Create the dependency-free test runner**

CoreTestAttribute.cs defines a method attribute with a required display name. AssertEx.cs provides True, False, Equal<T>, Near, and Throws<TException> methods that throw InvalidOperationException on failure. Program.cs reflects over the executing assembly, runs every public static parameterless method marked with CoreTestAttribute, prints PASS or FAIL for each test, and returns exit code 1 when any test fails.

RiftRunner.CoreTests.csproj:

~~~xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <LangVersion>9.0</LangVersion>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="*.cs" />
    <Compile Include="../../RiftRunner/Assets/RiftRunner/Scripts/Core/**/*.cs" />
  </ItemGroup>
</Project>
~~~

- [ ] **Step 4: Add and run the smoke test**

ProjectSmokeTests.ProjectVersionIsPinned reads RiftRunner/ProjectSettings/ProjectVersion.txt from the repository root and asserts that it contains 2021.3.3f1.

Run:

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
~~~

Expected: PASS project version is pinned and 1 passed, 0 failed.

- [ ] **Step 5: Commit**

~~~bash
git add RiftRunner Tools/RiftRunner.CoreTests
git commit -m "build: scaffold Unity project and offline tests"
~~~

## Task 2: Add Deterministic Input and Movement Timing Models

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Input/PlayerCommand.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Input/PlayerInputBuffer.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Movement/JumpWindow.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Movement/DashTimer.cs
- Create: Tools/RiftRunner.CoreTests/InputAndMovementTests.cs

**Interfaces:**
- Produces: PlayerInputBuffer.Consume(), JumpWindow.TryConsumeJump(), and DashTimer.TryStart() for Unity input and movement adapters.

- [ ] **Step 1: Write failing tests**

Test movement clamping to [-1,1]; consuming clears jump/dash presses while retaining held jump/fire; jumping succeeds inside 0.12-second coyote and buffer windows only once; dash cannot restart during its 0.55-second cooldown and becomes available after cooldown.

- [ ] **Step 2: Verify red**

Run the offline test command. Expected: compilation fails because PlayerInputBuffer, JumpWindow, and DashTimer do not exist.

- [ ] **Step 3: Implement the minimal models**

PlayerCommand is immutable with Move, JumpPressed, JumpHeld, FireHeld, and DashPressed. PlayerInputBuffer tracks held and one-shot state, clamps movement using System.Math, and clears only one-shot state after Consume. JumpWindow maintains coyote and input-buffer counters through Tick(float). DashTimer exposes IsDashing, CanDash, TryStart, and Tick with validated constructor values.

- [ ] **Step 4: Verify green and commit**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
git add RiftRunner/Assets/RiftRunner/Scripts/Core/Input RiftRunner/Assets/RiftRunner/Scripts/Core/Movement Tools/RiftRunner.CoreTests/InputAndMovementTests.cs
git commit -m "feat: add deterministic input and movement timing"
~~~

Expected: all input, movement, and smoke tests pass.

## Task 3: Add Health, Damage, Targeting, and Upgrade Rules

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/DamageInfo.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/HealthModel.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/Float2.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/TargetCandidate.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/TargetSelector.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/UpgradeStack.cs
- Create: Tools/RiftRunner.CoreTests/CombatTests.cs

**Interfaces:**
- Produces: HealthModel.Apply(), HealthModel.Heal(), TargetSelector.Select(), and UpgradeStack multipliers.

- [ ] **Step 1: Write failing tests**

Test health clamping at zero; invulnerability rejecting subsequent hits until expiry; healing clamping to maximum; forward target preference over a slightly nearer rear target; rejection of invalid/dead/out-of-range targets; and order-independent additive/multiplicative upgrade results.

- [ ] **Step 2: Verify red**

Run the offline test command. Expected: compilation fails because the combat models do not exist.

- [ ] **Step 3: Implement the minimal models**

DamageInfo contains positive Amount and DamageKind. HealthModel exposes current/max health, invulnerability, death, Apply, Heal, and Tick. Float2 supplies subtraction, squared magnitude, normalization, and dot product without Unity dependencies. TargetSelector minimizes distance plus a rear-facing penalty. UpgradeStack validates and combines damage, fire-rate, critical, and coin modifiers.

- [ ] **Step 4: Verify green and commit**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
git add RiftRunner/Assets/RiftRunner/Scripts/Core/Combat Tools/RiftRunner.CoreTests/CombatTests.cs
git commit -m "feat: add core combat rules"
~~~

Expected: all combat and previous tests pass.

## Task 4: Add Enemy and Boss State Machines

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Enemies/EnemyBrain.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Enemies/BossPhaseModel.cs
- Create: Tools/RiftRunner.CoreTests/EnemyTests.cs

**Interfaces:**
- Produces: deterministic EnemyState and BossPhase transitions for Unity controllers.

- [ ] **Step 1: Write failing tests**

Test Idle to Pursue inside detection range, Pursue to Attack inside attack range, Attack to Recovery, Recovery to Pursue, interruptible Hit, permanent Dead, and boss phase thresholds below 70% and 40% without phase regression after healing.

- [ ] **Step 2: Verify red**

Run the offline test command. Expected: compilation fails because EnemyBrain and BossPhaseModel do not exist.

- [ ] **Step 3: Implement the state machines**

EnemyBrain owns EnemyState, attack/recovery timers, immutable ranges, and methods ObserveDistance, BeginAttack, ReceiveHit, MarkDead, and Tick. BossPhaseModel.Update(float healthFraction) validates [0,1], advances at the two thresholds, and never decreases.

- [ ] **Step 4: Verify green and commit**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
git add RiftRunner/Assets/RiftRunner/Scripts/Core/Enemies Tools/RiftRunner.CoreTests/EnemyTests.cs
git commit -m "feat: add enemy and boss state machines"
~~~

Expected: all enemy and previous tests pass.

## Task 5: Add Stage Progress and Large-Level Validation

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelLayoutSummary.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelValidationResult.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelLayoutValidator.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/StageProgressModel.cs
- Create: Tools/RiftRunner.CoreTests/StageTests.cs

**Interfaces:**
- Produces: LevelLayoutValidator.Validate() for authored stage definitions and StageProgressModel for checkpoints, encounters, fragments, exit, victory, and defeat.

- [ ] **Step 1: Write failing tests**

Test that a normal level with 220 route tiles, three checkpoints, four encounters, two traversal set pieces, one reward branch, one fragment branch, reconnecting routes, and no shortcut passes. Test each violated minimum's stable error code; boss-stage exceptions; blocked exits while required encounters remain; and latest-checkpoint respawn.

- [ ] **Step 2: Verify red**

Run the offline test command. Expected: compilation fails because the stage models do not exist.

- [ ] **Step 3: Implement validation and progress models**

LevelLayoutSummary carries stage kind, route length, content counts, branch flags, shortcut flag, and exit presence. LevelLayoutValidator returns stable codes route_too_short, checkpoint_count, encounter_count, traversal_count, reward_branch_missing, fragment_branch_missing, branch_does_not_reconnect, shortcut_detected, and exit_missing. StageProgressModel validates IDs, tracks checkpoint order and fragment collection, and exposes CanExit only after all required encounters.

- [ ] **Step 4: Verify green and commit**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
git add RiftRunner/Assets/RiftRunner/Scripts/Core/Stage Tools/RiftRunner.CoreTests/StageTests.cs
git commit -m "feat: validate substantial stage layouts"
~~~

Expected: all stage and previous tests pass.

## Task 6: Add Progression, Ratings, Daily Objectives, and Save Sanitization

**Files:**
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/StageRatingModel.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/DailyObjectiveSelector.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/PlayerProgressData.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/ProgressionService.cs
- Create: RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/SaveSanitizer.cs
- Create: Tools/RiftRunner.CoreTests/ProgressionTests.cs

**Interfaces:**
- Produces: deterministic persistent mutations and sanitized version-1 data for the Unity save adapter.

- [ ] **Step 1: Write failing tests**

Test three rating goals, best-rating retention, sequential stage unlocks through stage six, nonnegative currency, deterministic three-objective selection from the same date/seed/completed stages, and safe sanitization of corrupt values while preserving valid unlocks.

- [ ] **Step 2: Verify red**

Run the offline test command. Expected: compilation fails because the progression models do not exist.

- [ ] **Step 3: Implement progression models**

StageRatingModel.Calculate returns zero through three. DailyObjectiveSelector uses an injected integer seed and Fisher-Yates shuffle over valid objectives. PlayerProgressData is a version-1 container for currencies, stage unlock, ratings, weapon levels, hammer, jetpack, and daily date. ProgressionService owns legal mutations. SaveSanitizer clamps currencies to zero, stages to [1,6], ratings to [0,3], weapon levels to [1,20], and replaces unsupported schemas with a fresh version-1 save.

- [ ] **Step 4: Verify green and commit**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
git add RiftRunner/Assets/RiftRunner/Scripts/Core/Progression Tools/RiftRunner.CoreTests/ProgressionTests.cs
git commit -m "feat: add progression and save rules"
~~~

Expected: all tests pass with zero warnings.

## Task 7: Verify the Foundation and Prepare Unity Integration

**Files:**
- Create: RiftRunner/README.md
- Create: artifacts/core-test-results.txt
- Modify: .gitignore

**Interfaces:**
- Consumes: all Phase 1 models and tests.
- Produces: a reproducible test record and Unity-computer opening instructions.

- [ ] **Step 1: Run the complete suite twice**

~~~bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
~~~

Expected: identical pass counts, zero failures, deterministic daily-objective results.

- [ ] **Step 2: Document the handoff**

README.md states the test command, Unity project path, target version, automatic Unity 6.3 upgrade expectation, and that Phase 2 adds adapters and generated scenes without changing core APIs.

- [ ] **Step 3: Record verification and ignores**

Save the final output to artifacts/core-test-results.txt. Ignore Unity Library, Temp, Obj, Logs, UserSettings, Build, Builds, IDE files, and Tools test bin/obj folders.

- [ ] **Step 4: Commit**

~~~bash
git add .gitignore RiftRunner/README.md artifacts/core-test-results.txt
git commit -m "docs: verify core foundation"
~~~

## Subsequent Detailed Plans

After Phase 1 review, implementation continues in this order:

1. Unity adapters and a playable gray-box vertical slice.
2. Asset import, animation, tile palette, parallax, props, and audio pipeline.
3. Five alien archetypes, three weapons, twelve upgrades, and the three-phase robot boss.
4. Six authored stage definitions, automatic tilemap generation, and level validation.
5. Home, stage-select, equipment, HUD, pause, victory, defeat, daily-objective, and settings screens.
6. Save integration, progression balancing, pooling, accessibility, optimization, mobile build automation, and device verification.

Each later phase receives its own detailed plan and separately testable Unity milestone.
