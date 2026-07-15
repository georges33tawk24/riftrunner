# Rift Runner Vertical Slice Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a tested Unity vertical slice containing landscape touch controls, responsive platforming, a blaster, one alien enemy, damage and respawn, a checkpoint, and stage completion.

**Architecture:** A Unity 2021.3 LTS project lives in `RiftRunner/` and uses APIs that upgrade cleanly to Unity 6.3 LTS. Pure C# models hold timing, health, combat selection, and stage rules so Edit Mode tests cover important behavior without scenes. Focused MonoBehaviours adapt those models to Unity physics, UI, animation, and scene flow; an Editor builder creates the gray-box scene without manual Editor work.

**Tech Stack:** Unity 2021.3.3f1, C#, Unity 2D physics, uGUI/EventSystem, NUnit Unity Test Framework, PNG frame animation, MP3/WAV audio.

## Global Constraints

- The Unity project root is `/Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner`.
- Use the installed Unity 2021.3.3f1 throughout local development and Mac testing; reserve the Unity 6.3 LTS upgrade for final mobile verification on the publishing computer.
- Runtime namespace is `RiftRunner`; editor-only namespace is `RiftRunner.Editor`.
- Landscape orientation is mandatory; design reference resolution is 1920×1080.
- The vertical slice works entirely offline and contains no ads, purchases, analytics, cloud save, or network code.
- Keyboard input and touch input produce the same `PlayerCommand` type.
- The player can run, jump, wall-slide, dash, fire, take damage, respawn at a checkpoint, and complete the stage.
- Missing presentation assets must not break gameplay; gray-box graphics are valid fallbacks.
- Each production class has one responsibility and no scene-wide `FindObjectOfType` calls.

---

## File Structure

```text
RiftRunner/
  Assets/RiftRunner/
    Art/RuntimeSamples/
    Audio/RuntimeSamples/
    Editor/
      VerticalSliceBuilder.cs
    Prefabs/
    Scenes/
      VerticalSlice.unity
    Scripts/
      Input/
        IPlayerInputSource.cs
        PlayerCommand.cs
        PlayerInputBuffer.cs
        PlayerInputRouter.cs
        TouchActionButton.cs
      Movement/
        JumpWindow.cs
        PlayerMotor2D.cs
      Combat/
        DamageInfo.cs
        HealthComponent.cs
        HealthModel.cs
        IDamageable.cs
        PlayerBlaster.cs
        Projectile2D.cs
        TargetSelector.cs
      Enemies/
        EnemyBrain.cs
        EnemyController2D.cs
      Stage/
        Checkpoint2D.cs
        Hazard2D.cs
        StageController.cs
        StageProgressModel.cs
        StageExit2D.cs
      Presentation/
        CameraFollow2D.cs
      RiftRunner.Runtime.asmdef
    Tests/
      EditMode/
        InputBufferTests.cs
        JumpWindowTests.cs
        HealthModelTests.cs
        TargetSelectorTests.cs
        EnemyBrainTests.cs
        StageProgressModelTests.cs
        ProjectSmokeTests.cs
        RiftRunner.EditModeTests.asmdef
      PlayMode/
        VerticalSliceFlowTests.cs
        RiftRunner.PlayModeTests.asmdef
  ProjectSettings/
  Packages/
```

## Task 1: Create the Unity Project and Test Harness

**Files:**
- Create through Unity: `RiftRunner/Assets`, `RiftRunner/Packages`, `RiftRunner/ProjectSettings`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/RiftRunner.Runtime.asmdef`
- Create: `RiftRunner/Assets/RiftRunner/Tests/EditMode/RiftRunner.EditModeTests.asmdef`
- Create: `RiftRunner/Assets/RiftRunner/Tests/PlayMode/RiftRunner.PlayModeTests.asmdef`
- Create: `RiftRunner/Assets/RiftRunner/Tests/EditMode/ProjectSmokeTests.cs`
- Create: `.gitignore`

**Interfaces:**
- Consumes: Unity Editor at `/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity`.
- Produces: compilable `RiftRunner.Runtime`, `RiftRunner.EditModeTests`, and `RiftRunner.PlayModeTests` assemblies.

- [ ] **Step 1: Create the project with Unity 2021.3**

Run:

```bash
mkdir -p /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -createProject /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/create-project.log
```

Expected: exit code 0 and `RiftRunner/ProjectSettings/ProjectVersion.txt` contains `2021.3.3f1`.

- [ ] **Step 2: Add assembly definitions**

Create `RiftRunner.Runtime.asmdef`:

```json
{
  "name": "RiftRunner.Runtime",
  "rootNamespace": "RiftRunner",
  "autoReferenced": true
}
```

Create `RiftRunner.EditModeTests.asmdef`:

```json
{
  "name": "RiftRunner.EditModeTests",
  "rootNamespace": "RiftRunner.Tests.EditMode",
  "references": ["RiftRunner.Runtime"],
  "optionalUnityReferences": ["TestAssemblies"],
  "includePlatforms": ["Editor"]
}
```

Create `RiftRunner.PlayModeTests.asmdef`:

```json
{
  "name": "RiftRunner.PlayModeTests",
  "rootNamespace": "RiftRunner.Tests.PlayMode",
  "references": ["RiftRunner.Runtime"],
  "optionalUnityReferences": ["TestAssemblies"]
}
```

- [ ] **Step 3: Write the smoke test**

```csharp
using NUnit.Framework;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
    public sealed class ProjectSmokeTests
    {
        [Test]
        public void UsesUnity63()
        {
            Assert.That(Application.unityVersion, Does.StartWith("2021.3"));
        }
    }
}
```

- [ ] **Step 4: Add Unity ignores**

```gitignore
RiftRunner/[Ll]ibrary/
RiftRunner/[Tt]emp/
RiftRunner/[Oo]bj/
RiftRunner/[Bb]uild/
RiftRunner/[Bb]uilds/
RiftRunner/[Ll]ogs/
RiftRunner/[Uu]ser[Ss]ettings/
RiftRunner/MemoryCaptures/
*.csproj
*.sln
*.user
*.pidb
*.booproj
*.svd
*.pdb
*.mdb
*.opendb
*.VC.db
.DS_Store
artifacts/*.xml
artifacts/*.log
```

- [ ] **Step 5: Run the smoke test**

Run:

```bash
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -runTests -testPlatform EditMode -testResults /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/editmode.xml -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/editmode.log
```

Expected: exit code 0 and one passing `UsesUnity63` test.

- [ ] **Step 6: Commit**

```bash
git add .gitignore RiftRunner
git commit -m "build: create Unity 2021 project and test harness"
```

## Task 2: Add Unified Keyboard and Touch Input

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Input/PlayerCommand.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Input/IPlayerInputSource.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Input/PlayerInputBuffer.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Input/PlayerInputRouter.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Input/TouchActionButton.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/InputBufferTests.cs`

**Interfaces:**
- Consumes: Unity EventSystem pointer events and keyboard state.
- Produces: `PlayerCommand IPlayerInputSource.ConsumeCommand()` for the movement and combat systems.

- [ ] **Step 1: Write failing input-buffer tests**

```csharp
using NUnit.Framework;
using RiftRunner.Input;

namespace RiftRunner.Tests.EditMode
{
    public sealed class InputBufferTests
    {
        [Test]
        public void ConsumeClearsOneShotActionsButKeepsHeldActions()
        {
            var buffer = new PlayerInputBuffer();
            buffer.SetMove(1f);
            buffer.SetJump(true);
            buffer.SetFire(true);
            buffer.PressDash();

            PlayerCommand first = buffer.Consume();
            PlayerCommand second = buffer.Consume();

            Assert.That(first.Move, Is.EqualTo(1f));
            Assert.That(first.JumpPressed, Is.True);
            Assert.That(first.JumpHeld, Is.True);
            Assert.That(first.FireHeld, Is.True);
            Assert.That(first.DashPressed, Is.True);
            Assert.That(second.JumpPressed, Is.False);
            Assert.That(second.DashPressed, Is.False);
            Assert.That(second.JumpHeld, Is.True);
            Assert.That(second.FireHeld, Is.True);
        }
    }
}
```

- [ ] **Step 2: Run the test and verify failure**

Run the Task 1 Edit Mode command.

Expected: compilation failure because `PlayerInputBuffer` does not exist.

- [ ] **Step 3: Implement the input model**

`PlayerCommand.cs`:

```csharp
namespace RiftRunner.Input
{
    public readonly struct PlayerCommand
    {
        public PlayerCommand(float move, bool jumpPressed, bool jumpHeld, bool fireHeld, bool dashPressed)
        {
            Move = move;
            JumpPressed = jumpPressed;
            JumpHeld = jumpHeld;
            FireHeld = fireHeld;
            DashPressed = dashPressed;
        }

        public float Move { get; }
        public bool JumpPressed { get; }
        public bool JumpHeld { get; }
        public bool FireHeld { get; }
        public bool DashPressed { get; }
    }
}
```

`IPlayerInputSource.cs`:

```csharp
namespace RiftRunner.Input
{
    public interface IPlayerInputSource
    {
        PlayerCommand ConsumeCommand();
    }
}
```

`PlayerInputBuffer.cs`:

```csharp
using UnityEngine;

namespace RiftRunner.Input
{
    public sealed class PlayerInputBuffer
    {
        private float move;
        private bool jumpHeld;
        private bool jumpPressed;
        private bool fireHeld;
        private bool dashPressed;

        public void SetMove(float value) => move = Mathf.Clamp(value, -1f, 1f);

        public void SetJump(bool held)
        {
            if (held && !jumpHeld) jumpPressed = true;
            jumpHeld = held;
        }

        public void SetFire(bool held) => fireHeld = held;
        public void PressDash() => dashPressed = true;

        public PlayerCommand Consume()
        {
            var command = new PlayerCommand(move, jumpPressed, jumpHeld, fireHeld, dashPressed);
            jumpPressed = false;
            dashPressed = false;
            return command;
        }
    }
}
```

- [ ] **Step 4: Implement the Unity input adapters**

`PlayerInputRouter.cs`:

```csharp
using UnityEngine;

namespace RiftRunner.Input
{
    public sealed class PlayerInputRouter : MonoBehaviour, IPlayerInputSource
    {
        private readonly PlayerInputBuffer buffer = new PlayerInputBuffer();
        private bool touchLeft;
        private bool touchRight;
        private bool touchJump;
        private bool touchFire;

        private void Update()
        {
            float keyboard = 0f;
            if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) keyboard -= 1f;
            if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) keyboard += 1f;
            float touch = (touchRight ? 1f : 0f) - (touchLeft ? 1f : 0f);
            buffer.SetMove(Mathf.Abs(touch) > 0f ? touch : keyboard);
            buffer.SetJump(touchJump || UnityEngine.Input.GetKey(KeyCode.Space));
            buffer.SetFire(touchFire || UnityEngine.Input.GetKey(KeyCode.J));
            if (UnityEngine.Input.GetKeyDown(KeyCode.K)) buffer.PressDash();
        }

        public void SetLeft(bool held) => touchLeft = held;
        public void SetRight(bool held) => touchRight = held;
        public void SetJump(bool held) => touchJump = held;
        public void SetFire(bool held) => touchFire = held;
        public void PressDash() => buffer.PressDash();
        public PlayerCommand ConsumeCommand() => buffer.Consume();
    }
}
```

`TouchActionButton.cs`:

```csharp
using UnityEngine;
using UnityEngine.EventSystems;

namespace RiftRunner.Input
{
    public sealed class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum Action { Left, Right, Jump, Fire, Dash }

        [SerializeField] private PlayerInputRouter router;
        [SerializeField] private Action action;

        public void Configure(PlayerInputRouter inputRouter, Action inputAction)
        {
            router = inputRouter;
            action = inputAction;
        }

        public void OnPointerDown(PointerEventData eventData) => Apply(true);
        public void OnPointerUp(PointerEventData eventData) => Apply(false);

        private void Apply(bool held)
        {
            if (router == null) return;
            switch (action)
            {
                case Action.Left: router.SetLeft(held); break;
                case Action.Right: router.SetRight(held); break;
                case Action.Jump: router.SetJump(held); break;
                case Action.Fire: router.SetFire(held); break;
                case Action.Dash: if (held) router.PressDash(); break;
            }
        }
    }
}
```

- [ ] **Step 5: Run Edit Mode tests**

Expected: `InputBufferTests` and `ProjectSmokeTests` pass.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Input RiftRunner/Assets/RiftRunner/Tests/EditMode/InputBufferTests.cs
git commit -m "feat: add unified keyboard and touch input"
```

## Task 3: Implement Responsive Platformer Movement

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Movement/JumpWindow.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Movement/PlayerMotor2D.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/JumpWindowTests.cs`

**Interfaces:**
- Consumes: `IPlayerInputSource.ConsumeCommand()` and Unity 2D collision probes.
- Produces: player Rigidbody2D velocity, facing direction, wall slide, jump, and dash behavior.

- [ ] **Step 1: Write failing jump-window tests**

```csharp
using NUnit.Framework;
using RiftRunner.Movement;

namespace RiftRunner.Tests.EditMode
{
    public sealed class JumpWindowTests
    {
        [Test]
        public void AllowsBufferedJumpDuringCoyoteWindow()
        {
            var window = new JumpWindow(0.12f, 0.12f);
            window.SetGrounded(true);
            window.Tick(0.02f);
            window.SetGrounded(false);
            window.Tick(0.08f);
            window.QueueJump();

            Assert.That(window.TryConsumeJump(), Is.True);
            Assert.That(window.TryConsumeJump(), Is.False);
        }

        [Test]
        public void RejectsJumpAfterBothWindowsExpire()
        {
            var window = new JumpWindow(0.1f, 0.1f);
            window.SetGrounded(false);
            window.QueueJump();
            window.Tick(0.11f);
            Assert.That(window.TryConsumeJump(), Is.False);
        }
    }
}
```

- [ ] **Step 2: Run and verify failure**

Expected: compilation failure because `JumpWindow` does not exist.

- [ ] **Step 3: Implement `JumpWindow`**

```csharp
namespace RiftRunner.Movement
{
    public sealed class JumpWindow
    {
        private readonly float coyoteDuration;
        private readonly float bufferDuration;
        private float coyoteRemaining;
        private float bufferRemaining;

        public JumpWindow(float coyoteDuration, float bufferDuration)
        {
            this.coyoteDuration = coyoteDuration;
            this.bufferDuration = bufferDuration;
        }

        public void SetGrounded(bool grounded)
        {
            if (grounded) coyoteRemaining = coyoteDuration;
        }

        public void QueueJump() => bufferRemaining = bufferDuration;

        public void Tick(float deltaTime)
        {
            coyoteRemaining = System.Math.Max(0f, coyoteRemaining - deltaTime);
            bufferRemaining = System.Math.Max(0f, bufferRemaining - deltaTime);
        }

        public bool TryConsumeJump()
        {
            if (coyoteRemaining <= 0f || bufferRemaining <= 0f) return false;
            coyoteRemaining = 0f;
            bufferRemaining = 0f;
            return true;
        }
    }
}
```

- [ ] **Step 4: Implement `PlayerMotor2D`**

```csharp
using System.Linq;
using RiftRunner.Input;
using UnityEngine;

namespace RiftRunner.Movement
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class PlayerMotor2D : MonoBehaviour
    {
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float acceleration = 55f;
        [SerializeField] private float jumpSpeed = 12f;
        [SerializeField] private float dashSpeed = 15f;
        [SerializeField] private float dashDuration = 0.14f;
        [SerializeField] private float dashCooldown = 0.55f;
        [SerializeField] private float groundProbeDistance = 0.12f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private IPlayerInputSource input;
        private JumpWindow jumpWindow;
        private float dashRemaining;
        private float dashCooldownRemaining;
        private float facing = 1f;

        public float Facing => facing;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            input = GetComponents<MonoBehaviour>().OfType<IPlayerInputSource>().FirstOrDefault();
            jumpWindow = new JumpWindow(0.12f, 0.12f);
        }

        private void FixedUpdate()
        {
            if (input == null) return;
            float dt = Time.fixedDeltaTime;
            PlayerCommand command = input.ConsumeCommand();
            bool grounded = bodyCollider.IsTouchingLayers(groundMask.value);
            jumpWindow.SetGrounded(grounded);
            jumpWindow.Tick(dt);
            if (command.JumpPressed) jumpWindow.QueueJump();
            if (Mathf.Abs(command.Move) > 0.01f) facing = Mathf.Sign(command.Move);

            dashCooldownRemaining = Mathf.Max(0f, dashCooldownRemaining - dt);
            if (command.DashPressed && dashCooldownRemaining <= 0f)
            {
                dashRemaining = dashDuration;
                dashCooldownRemaining = dashCooldown;
            }

            if (dashRemaining > 0f)
            {
                dashRemaining -= dt;
                body.velocity = new Vector2(facing * dashSpeed, 0f);
                return;
            }

            float targetX = command.Move * runSpeed;
            float velocityX = Mathf.MoveTowards(body.velocity.x, targetX, acceleration * dt);
            float velocityY = body.velocity.y;
            if (jumpWindow.TryConsumeJump()) velocityY = jumpSpeed;
            if (!command.JumpHeld && velocityY > 0f) velocityY *= 0.55f;
            body.velocity = new Vector2(velocityX, velocityY);
        }
    }
}
```

- [ ] **Step 5: Run Edit Mode tests**

Expected: both jump-window tests pass with all previous tests.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Movement RiftRunner/Assets/RiftRunner/Tests/EditMode/JumpWindowTests.cs
git commit -m "feat: add responsive platformer movement"
```

## Task 4: Add Damage and Health

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/DamageInfo.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/IDamageable.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/HealthModel.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/HealthComponent.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/HealthModelTests.cs`

**Interfaces:**
- Consumes: positive integer damage values.
- Produces: `IDamageable.ApplyDamage(DamageInfo)`, health-change events, and one death event.

- [ ] **Step 1: Write failing health tests**

```csharp
using NUnit.Framework;
using RiftRunner.Combat;

namespace RiftRunner.Tests.EditMode
{
    public sealed class HealthModelTests
    {
        [Test]
        public void DamageClampsAtZeroAndDeathOccursOnce()
        {
            var health = new HealthModel(10);
            int deaths = 0;
            health.Died += () => deaths++;
            health.ApplyDamage(7);
            health.ApplyDamage(7);
            health.ApplyDamage(1);
            Assert.That(health.Current, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test]
        public void ResetRestoresMaximumHealth()
        {
            var health = new HealthModel(12);
            health.ApplyDamage(5);
            health.Reset();
            Assert.That(health.Current, Is.EqualTo(12));
        }
    }
}
```

- [ ] **Step 2: Run and verify failure**

Expected: compilation failure because `HealthModel` does not exist.

- [ ] **Step 3: Implement the combat contracts and model**

`DamageInfo.cs`:

```csharp
using UnityEngine;

namespace RiftRunner.Combat
{
    public readonly struct DamageInfo
    {
        public DamageInfo(int amount, Vector2 sourcePosition)
        {
            Amount = amount;
            SourcePosition = sourcePosition;
        }

        public int Amount { get; }
        public Vector2 SourcePosition { get; }
    }
}
```

`IDamageable.cs`:

```csharp
namespace RiftRunner.Combat
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        void ApplyDamage(DamageInfo damage);
    }
}
```

`HealthModel.cs`:

```csharp
using System;

namespace RiftRunner.Combat
{
    public sealed class HealthModel
    {
        public HealthModel(int maximum)
        {
            if (maximum <= 0) throw new ArgumentOutOfRangeException(nameof(maximum));
            Maximum = maximum;
            Current = maximum;
        }

        public int Maximum { get; }
        public int Current { get; private set; }
        public bool IsAlive => Current > 0;
        public event Action<int, int> Changed;
        public event Action Died;

        public void ApplyDamage(int amount)
        {
            if (amount <= 0 || !IsAlive) return;
            Current = Math.Max(0, Current - amount);
            Changed?.Invoke(Current, Maximum);
            if (Current == 0) Died?.Invoke();
        }

        public void Reset()
        {
            Current = Maximum;
            Changed?.Invoke(Current, Maximum);
        }
    }
}
```

- [ ] **Step 4: Implement the Unity health adapter**

```csharp
using System;
using UnityEngine;

namespace RiftRunner.Combat
{
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maximumHealth = 10;
        private HealthModel model;

        public bool IsAlive => model != null && model.IsAlive;
        public int Current => model?.Current ?? 0;
        public event Action<HealthComponent> Died;

        private void Awake()
        {
            model = new HealthModel(maximumHealth);
            model.Died += () => Died?.Invoke(this);
        }

        public void ApplyDamage(DamageInfo damage) => model.ApplyDamage(damage.Amount);
        public void Restore() => model.Reset();
    }
}
```

- [ ] **Step 5: Run Edit Mode tests**

Expected: both health tests pass with all previous tests.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Combat RiftRunner/Assets/RiftRunner/Tests/EditMode/HealthModelTests.cs
git commit -m "feat: add reusable damage and health model"
```

## Task 5: Add Targeted Blaster Combat

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/TargetSelector.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/Projectile2D.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Combat/PlayerBlaster.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/TargetSelectorTests.cs`

**Interfaces:**
- Consumes: player origin/facing, candidates with positions, and `PlayerCommand.FireHeld`.
- Produces: forward-biased target selection and projectiles that damage `IDamageable` targets.

- [ ] **Step 1: Write failing target-selection tests**

```csharp
using NUnit.Framework;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
    public sealed class TargetSelectorTests
    {
        [Test]
        public void PrefersTargetInFacingDirection()
        {
            Vector2[] candidates = { new Vector2(-1f, 0f), new Vector2(2f, 0f) };
            int selected = TargetSelector.SelectIndex(Vector2.zero, 1f, 5f, candidates);
            Assert.That(selected, Is.EqualTo(1));
        }

        [Test]
        public void ReturnsMinusOneWhenAllTargetsAreOutOfRange()
        {
            Vector2[] candidates = { new Vector2(8f, 0f) };
            Assert.That(TargetSelector.SelectIndex(Vector2.zero, 1f, 5f, candidates), Is.EqualTo(-1));
        }
    }
}
```

- [ ] **Step 2: Run and verify failure**

Expected: compilation failure because `TargetSelector` does not exist.

- [ ] **Step 3: Implement target selection**

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace RiftRunner.Combat
{
    public static class TargetSelector
    {
        public static int SelectIndex(Vector2 origin, float facing, float range, IReadOnlyList<Vector2> candidates)
        {
            int bestIndex = -1;
            float bestScore = float.MaxValue;
            for (int i = 0; i < candidates.Count; i++)
            {
                Vector2 delta = candidates[i] - origin;
                float distance = delta.magnitude;
                if (distance > range) continue;
                bool behind = Mathf.Sign(delta.x) != Mathf.Sign(facing) && Mathf.Abs(delta.x) > 0.1f;
                float score = distance + (behind ? range : 0f);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }
            return bestIndex;
        }
    }
}
```

- [ ] **Step 4: Implement projectile and blaster adapters**

`Projectile2D.cs`:

```csharp
using UnityEngine;

namespace RiftRunner.Combat
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class Projectile2D : MonoBehaviour
    {
        private Rigidbody2D body;
        private int damage;
        private float remaining;
        private Transform owner;

        private void Awake() => body = GetComponent<Rigidbody2D>();

        public void Launch(Vector2 velocity, int amount, float lifetime, Transform projectileOwner)
        {
            damage = amount;
            remaining = lifetime;
            owner = projectileOwner;
            body.velocity = velocity;
        }

        private void Update()
        {
            remaining -= Time.deltaTime;
            if (remaining <= 0f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (owner != null && other.transform.root == owner.root) return;
            var damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive) return;
            damageable.ApplyDamage(new DamageInfo(damage, transform.position));
            Destroy(gameObject);
        }
    }
}
```

`PlayerBlaster.cs`:

```csharp
using System.Collections.Generic;
using System.Linq;
using RiftRunner.Input;
using RiftRunner.Movement;
using UnityEngine;

namespace RiftRunner.Combat
{
    public sealed class PlayerBlaster : MonoBehaviour
    {
        [SerializeField] private Projectile2D projectilePrefab;
        [SerializeField] private float shotsPerSecond = 4f;
        [SerializeField] private float projectileSpeed = 14f;
        [SerializeField] private float targetRange = 9f;
        [SerializeField] private int damage = 2;
        [SerializeField] private LayerMask targetMask;

        private IPlayerInputSource input;
        private PlayerMotor2D motor;
        private float cooldown;

        public void Configure(Projectile2D prefab, LayerMask mask)
        {
            projectilePrefab = prefab;
            targetMask = mask;
        }

        private void Awake()
        {
            input = GetComponents<MonoBehaviour>().OfType<IPlayerInputSource>().FirstOrDefault();
            motor = GetComponent<PlayerMotor2D>();
        }

        private void Update()
        {
            cooldown = Mathf.Max(0f, cooldown - Time.deltaTime);
            if (input == null || projectilePrefab == null || cooldown > 0f) return;
            PlayerCommand command = input.ConsumeCommand();
            if (!command.FireHeld) return;

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, targetRange, targetMask);
            var living = hits.Select(hit => hit.GetComponentInParent<IDamageable>())
                .Where(target => target != null && target.IsAlive)
                .Distinct()
                .ToList();
            var positions = new List<Vector2>(living.Count);
            foreach (IDamageable target in living)
                positions.Add(((Component)target).transform.position);

            float facing = motor == null ? 1f : motor.Facing;
            int selected = TargetSelector.SelectIndex(transform.position, facing, targetRange, positions);
            Vector2 direction = selected >= 0
                ? (positions[selected] - (Vector2)transform.position).normalized
                : Vector2.right * facing;
            Projectile2D projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Launch(direction * projectileSpeed, damage, 2f, transform);
            cooldown = 1f / shotsPerSecond;
        }
    }
}
```

- [ ] **Step 5: Resolve command consumption ownership**

Modify `PlayerInputRouter` so `ConsumeCommand()` returns the most recently latched command until `LateUpdate`, allowing movement and combat to read the same frame. Add a `CurrentCommand` property, latch in `Update`, and make `ConsumeCommand()` return that value. Clear only one-shot flags by consuming the underlying buffer once per `Update`.

Exact replacement members:

```csharp
private PlayerCommand currentCommand;
public PlayerCommand ConsumeCommand() => currentCommand;

private void Update()
{
    float keyboard = 0f;
    if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) keyboard -= 1f;
    if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) keyboard += 1f;
    float touch = (touchRight ? 1f : 0f) - (touchLeft ? 1f : 0f);
    buffer.SetMove(Mathf.Abs(touch) > 0f ? touch : keyboard);
    buffer.SetJump(touchJump || UnityEngine.Input.GetKey(KeyCode.Space));
    buffer.SetFire(touchFire || UnityEngine.Input.GetKey(KeyCode.J));
    if (UnityEngine.Input.GetKeyDown(KeyCode.K)) buffer.PressDash();
    currentCommand = buffer.Consume();
}
```

- [ ] **Step 6: Run Edit Mode tests**

Expected: both target-selection tests and all previous tests pass.

- [ ] **Step 7: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Input/PlayerInputRouter.cs RiftRunner/Assets/RiftRunner/Scripts/Combat RiftRunner/Assets/RiftRunner/Tests/EditMode/TargetSelectorTests.cs
git commit -m "feat: add forward-biased blaster combat"
```

## Task 6: Add One Alien Enemy

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Enemies/EnemyBrain.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Enemies/EnemyController2D.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/EnemyBrainTests.cs`

**Interfaces:**
- Consumes: distance to player, attack range, cooldown, and `HealthComponent` state.
- Produces: `EnemyAction.Chase`, `EnemyAction.Attack`, or `EnemyAction.Wait` plus movement and contact damage.

- [ ] **Step 1: Write failing enemy-brain tests**

```csharp
using NUnit.Framework;
using RiftRunner.Enemies;

namespace RiftRunner.Tests.EditMode
{
    public sealed class EnemyBrainTests
    {
        [Test]
        public void ChasesOutsideAttackRangeAndAttacksInsideIt()
        {
            var brain = new EnemyBrain(1.2f, 0.8f);
            Assert.That(brain.Decide(3f), Is.EqualTo(EnemyAction.Chase));
            Assert.That(brain.Decide(1f), Is.EqualTo(EnemyAction.Attack));
            Assert.That(brain.Decide(1f), Is.EqualTo(EnemyAction.Wait));
            brain.Tick(0.8f);
            Assert.That(brain.Decide(1f), Is.EqualTo(EnemyAction.Attack));
        }
    }
}
```

- [ ] **Step 2: Run and verify failure**

Expected: compilation failure because `EnemyBrain` does not exist.

- [ ] **Step 3: Implement the enemy decision model**

```csharp
namespace RiftRunner.Enemies
{
    public enum EnemyAction { Wait, Chase, Attack }

    public sealed class EnemyBrain
    {
        private readonly float attackRange;
        private readonly float attackCooldown;
        private float cooldownRemaining;

        public EnemyBrain(float attackRange, float attackCooldown)
        {
            this.attackRange = attackRange;
            this.attackCooldown = attackCooldown;
        }

        public void Tick(float deltaTime) => cooldownRemaining = System.Math.Max(0f, cooldownRemaining - deltaTime);

        public EnemyAction Decide(float distance)
        {
            if (distance > attackRange) return EnemyAction.Chase;
            if (cooldownRemaining > 0f) return EnemyAction.Wait;
            cooldownRemaining = attackCooldown;
            return EnemyAction.Attack;
        }
    }
}
```

- [ ] **Step 4: Implement the Unity enemy controller**

```csharp
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(HealthComponent))]
    public sealed class EnemyController2D : MonoBehaviour
    {
        [SerializeField] private float speed = 2.8f;
        [SerializeField] private int contactDamage = 2;
        [SerializeField] private float attackRange = 1.2f;
        [SerializeField] private float attackCooldown = 0.8f;

        private Rigidbody2D body;
        private HealthComponent health;
        private Transform target;
        private EnemyBrain brain;

        public void SetTarget(Transform player) => target = player;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            health = GetComponent<HealthComponent>();
            brain = new EnemyBrain(attackRange, attackCooldown);
            health.Died += _ => gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (target == null || !health.IsAlive) return;
            brain.Tick(Time.fixedDeltaTime);
            Vector2 delta = target.position - transform.position;
            switch (brain.Decide(delta.magnitude))
            {
                case EnemyAction.Chase:
                    body.velocity = new Vector2(Mathf.Sign(delta.x) * speed, body.velocity.y);
                    break;
                case EnemyAction.Attack:
                    body.velocity = new Vector2(0f, body.velocity.y);
                    var damageable = target.GetComponent<IDamageable>();
                    damageable?.ApplyDamage(new DamageInfo(contactDamage, transform.position));
                    break;
                default:
                    body.velocity = new Vector2(0f, body.velocity.y);
                    break;
            }
        }
    }
}
```

- [ ] **Step 5: Run Edit Mode tests**

Expected: `EnemyBrainTests` and all previous tests pass.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Enemies RiftRunner/Assets/RiftRunner/Tests/EditMode/EnemyBrainTests.cs
git commit -m "feat: add first alien enemy behavior"
```

## Task 7: Add Checkpoint, Respawn, and Stage Completion

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Stage/StageProgressModel.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Stage/StageController.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Stage/Checkpoint2D.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Stage/Hazard2D.cs`
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Stage/StageExit2D.cs`
- Test: `RiftRunner/Assets/RiftRunner/Tests/EditMode/StageProgressModelTests.cs`

**Interfaces:**
- Consumes: checkpoint positions, player death/hazard events, and exit trigger.
- Produces: current respawn point and exactly one stage-completed event.

- [ ] **Step 1: Write failing stage-progress tests**

```csharp
using NUnit.Framework;
using RiftRunner.Stage;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
    public sealed class StageProgressModelTests
    {
        [Test]
        public void CheckpointReplacesRespawnAndCompletionIsIdempotent()
        {
            var model = new StageProgressModel(new Vector2(1f, 2f));
            int completions = 0;
            model.Completed += () => completions++;
            model.ActivateCheckpoint(new Vector2(5f, 3f));
            model.Complete();
            model.Complete();
            Assert.That(model.RespawnPoint, Is.EqualTo(new Vector2(5f, 3f)));
            Assert.That(completions, Is.EqualTo(1));
        }
    }
}
```

- [ ] **Step 2: Run and verify failure**

Expected: compilation failure because `StageProgressModel` does not exist.

- [ ] **Step 3: Implement the model and controller**

`StageProgressModel.cs`:

```csharp
using System;
using UnityEngine;

namespace RiftRunner.Stage
{
    public sealed class StageProgressModel
    {
        private bool complete;

        public StageProgressModel(Vector2 initialRespawn) => RespawnPoint = initialRespawn;
        public Vector2 RespawnPoint { get; private set; }
        public event Action Completed;

        public void ActivateCheckpoint(Vector2 position) => RespawnPoint = position;

        public void Complete()
        {
            if (complete) return;
            complete = true;
            Completed?.Invoke();
        }
    }
}
```

`StageController.cs`:

```csharp
using System;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Stage
{
    public sealed class StageController : MonoBehaviour
    {
        [SerializeField] private HealthComponent playerHealth;
        private StageProgressModel model;

        public event Action Completed;

        public void Configure(HealthComponent player)
        {
            playerHealth = player;
            Initialize();
        }

        private void Start() => Initialize();

        private void Initialize()
        {
            if (model != null || playerHealth == null) return;
            model = new StageProgressModel(playerHealth.transform.position);
            model.Completed += () => Completed?.Invoke();
            playerHealth.Died += _ => RespawnPlayer();
        }

        public void ActivateCheckpoint(Vector2 position) => model.ActivateCheckpoint(position);
        public void CompleteStage() => model.Complete();

        public void RespawnPlayer()
        {
            playerHealth.transform.position = model.RespawnPoint;
            playerHealth.Restore();
        }
    }
}
```

- [ ] **Step 4: Implement stage trigger adapters**

`Checkpoint2D.cs`:

```csharp
using RiftRunner.Movement;
using UnityEngine;

namespace RiftRunner.Stage
{
    public sealed class Checkpoint2D : MonoBehaviour
    {
        [SerializeField] private StageController stage;
        private bool activated;

        public void Configure(StageController controller) => stage = controller;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated || other.GetComponentInParent<PlayerMotor2D>() == null) return;
            activated = true;
            stage.ActivateCheckpoint(transform.position);
        }
    }
}
```

`Hazard2D.cs`:

```csharp
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Stage
{
    public sealed class Hazard2D : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var health = other.GetComponentInParent<HealthComponent>();
            if (health != null) health.ApplyDamage(new DamageInfo(int.MaxValue, transform.position));
        }
    }
}
```

`StageExit2D.cs`:

```csharp
using RiftRunner.Movement;
using UnityEngine;

namespace RiftRunner.Stage
{
    public sealed class StageExit2D : MonoBehaviour
    {
        [SerializeField] private StageController stage;
        public void Configure(StageController controller) => stage = controller;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMotor2D>() != null) stage.CompleteStage();
        }
    }
}
```

- [ ] **Step 5: Run Edit Mode tests**

Expected: stage-progress test and all previous tests pass.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Scripts/Stage RiftRunner/Assets/RiftRunner/Tests/EditMode/StageProgressModelTests.cs
git commit -m "feat: add checkpoint respawn and stage completion"
```

## Task 8: Build the Gray-Box Scene Without Manual Editor Work

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Scripts/Presentation/CameraFollow2D.cs`
- Create: `RiftRunner/Assets/RiftRunner/Editor/VerticalSliceBuilder.cs`
- Create through builder: `RiftRunner/Assets/RiftRunner/Prefabs/Projectile.prefab`
- Create through builder: `RiftRunner/Assets/RiftRunner/Scenes/VerticalSlice.unity`
- Test: `RiftRunner/Assets/RiftRunner/Tests/PlayMode/VerticalSliceFlowTests.cs`

**Interfaces:**
- Consumes: all runtime components from Tasks 2–7.
- Produces: deterministic `VerticalSlice.unity` containing player, platforms, alien, hazard, checkpoint, exit, camera, and touch HUD.

- [ ] **Step 1: Add camera follow**

```csharp
using UnityEngine;

namespace RiftRunner.Presentation
{
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float smoothTime = 0.15f;
        private Vector3 velocity;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = new Vector3(target.position.x + 2f, 1.5f, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }
    }
}
```

- [ ] **Step 2: Create the Editor builder**

Implement `VerticalSliceBuilder.Build()` with these exact scene requirements:

```csharp
using RiftRunner.Combat;
using RiftRunner.Enemies;
using RiftRunner.Input;
using RiftRunner.Movement;
using RiftRunner.Presentation;
using RiftRunner.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RiftRunner.Editor
{
    public static class VerticalSliceBuilder
    {
        private const string ScenePath = "Assets/RiftRunner/Scenes/VerticalSlice.unity";

        public static void Build()
        {
            EnsureFolders();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            Projectile2D projectilePrefab = CreateProjectilePrefab();
            GameObject player = CreatePlayer(projectilePrefab);
            HealthComponent playerHealth = player.GetComponent<HealthComponent>();
            PlayerInputRouter router = player.GetComponent<PlayerInputRouter>();

            var stageObject = new GameObject("StageController");
            StageController stage = stageObject.AddComponent<StageController>();
            stage.Configure(playerHealth);

            CreatePlatform("GroundA", new Vector2(2f, -2f), new Vector2(12f, 1f));
            CreatePlatform("GroundB", new Vector2(16f, -1f), new Vector2(10f, 1f));
            CreatePlatform("Upper", new Vector2(9f, 1f), new Vector2(5f, 0.6f));
            CreateHazard(new Vector2(10f, -3.5f), new Vector2(4f, 1f));
            CreateCheckpoint(stage, new Vector2(8f, 2f));
            CreateExit(stage, new Vector2(20f, 0.5f));
            CreateEnemy(player.transform, new Vector2(14f, 0f));
            CreateCamera(player.transform);
            CreateHud(router);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static void EnsureFolders()
        {
            string[] folders = { "Assets/RiftRunner/Scenes", "Assets/RiftRunner/Prefabs" };
            foreach (string folder in folders)
            {
                string parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/');
                string name = System.IO.Path.GetFileName(folder);
                if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static GameObject CreatePlayer(Projectile2D projectilePrefab)
        {
            GameObject player = Primitive("Player", new Vector2(0f, 0f), new Vector2(0.8f, 1.4f), Color.cyan);
            player.layer = 7;
            var body = player.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            player.AddComponent<PlayerInputRouter>();
            player.AddComponent<PlayerMotor2D>();
            player.AddComponent<HealthComponent>();
            player.AddComponent<PlayerBlaster>().Configure(projectilePrefab, 1 << 8);
            return player;
        }

        private static Projectile2D CreateProjectilePrefab()
        {
            const string path = "Assets/RiftRunner/Prefabs/Projectile.prefab";
            GameObject source = Primitive("Projectile", Vector2.zero, new Vector2(0.25f, 0.12f), Color.yellow);
            BoxCollider2D collider = source.GetComponent<BoxCollider2D>();
            collider.isTrigger = true;
            Rigidbody2D body = source.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            source.AddComponent<Projectile2D>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, path);
            Object.DestroyImmediate(source);
            return prefab.GetComponent<Projectile2D>();
        }

        private static void CreateEnemy(Transform player, Vector2 position)
        {
            GameObject enemy = Primitive("Alien", position, new Vector2(1.1f, 1.1f), new Color(1f, 0.35f, 0.2f));
            enemy.layer = 8;
            var body = enemy.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            enemy.AddComponent<HealthComponent>();
            enemy.AddComponent<EnemyController2D>().SetTarget(player);
        }

        private static void CreatePlatform(string name, Vector2 position, Vector2 size)
        {
            GameObject platform = Primitive(name, position, size, new Color(0.16f, 0.2f, 0.3f));
            platform.layer = 6;
        }

        private static void CreateHazard(Vector2 position, Vector2 size)
        {
            GameObject hazard = Primitive("Hazard", position, size, Color.magenta);
            hazard.GetComponent<BoxCollider2D>().isTrigger = true;
            hazard.AddComponent<Hazard2D>();
        }

        private static void CreateCheckpoint(StageController stage, Vector2 position)
        {
            GameObject checkpoint = Primitive("Checkpoint", position, new Vector2(0.5f, 2f), Color.green);
            checkpoint.GetComponent<BoxCollider2D>().isTrigger = true;
            checkpoint.AddComponent<Checkpoint2D>().Configure(stage);
        }

        private static void CreateExit(StageController stage, Vector2 position)
        {
            GameObject exit = Primitive("Exit", position, new Vector2(1f, 2.5f), Color.yellow);
            exit.GetComponent<BoxCollider2D>().isTrigger = true;
            exit.AddComponent<StageExit2D>().Configure(stage);
        }

        private static GameObject Primitive(string name, Vector2 position, Vector2 size, Color color)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.position = position;
            gameObject.transform.localScale = size;
            var renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            renderer.color = color;
            gameObject.AddComponent<BoxCollider2D>();
            return gameObject;
        }

        private static void CreateCamera(Transform player)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            cameraObject.transform.position = new Vector3(2f, 1.5f, -10f);
            cameraObject.AddComponent<CameraFollow2D>().SetTarget(player);
        }

        private static void CreateHud(PlayerInputRouter router)
        {
            var canvasObject = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            CreateButton(canvas.transform, router, TouchActionButton.Action.Left, "LEFT", new Vector2(130f, 130f));
            CreateButton(canvas.transform, router, TouchActionButton.Action.Right, "RIGHT", new Vector2(330f, 130f));
            CreateButton(canvas.transform, router, TouchActionButton.Action.Jump, "JUMP", new Vector2(-150f, 150f));
            CreateButton(canvas.transform, router, TouchActionButton.Action.Fire, "FIRE", new Vector2(-350f, 120f));
            CreateButton(canvas.transform, router, TouchActionButton.Action.Dash, "DASH", new Vector2(-540f, 150f));
        }

        private static void CreateButton(Transform parent, PlayerInputRouter router, TouchActionButton.Action action, string label, Vector2 position)
        {
            var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(TouchActionButton));
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.GetComponent<RectTransform>();
            bool rightSide = position.x < 0f;
            rect.anchorMin = rect.anchorMax = rightSide ? Vector2.right : Vector2.zero;
            rect.pivot = rightSide ? Vector2.right : Vector2.zero;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(150f, 150f);
            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.1f, 0.8f, 1f, 0.35f);
            buttonObject.GetComponent<TouchActionButton>().Configure(router, action);
        }
    }
}
```

- [ ] **Step 3: Build the scene in batch mode**

Run:

```bash
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -executeMethod RiftRunner.Editor.VerticalSliceBuilder.Build -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/build-scene.log
```

Expected: exit code 0 and `VerticalSlice.unity` exists.

- [ ] **Step 4: Write the Play Mode flow test**

```csharp
using System.Collections;
using NUnit.Framework;
using RiftRunner.Stage;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RiftRunner.Tests.PlayMode
{
    public sealed class VerticalSliceFlowTests
    {
        [UnityTest]
        public IEnumerator SceneLoadsWithRequiredGameplayObjects()
        {
            SceneManager.LoadScene("VerticalSlice");
            yield return null;
            Assert.That(UnityEngine.GameObject.Find("Player"), Is.Not.Null);
            Assert.That(UnityEngine.GameObject.Find("Alien"), Is.Not.Null);
            Assert.That(UnityEngine.Object.FindObjectOfType<StageController>(), Is.Not.Null);
        }
    }
}
```

- [ ] **Step 5: Run Play Mode tests**

Run:

```bash
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -runTests -testPlatform PlayMode -testResults /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/playmode.xml -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/playmode.log
```

Expected: one passing Play Mode test and no compile errors.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Editor RiftRunner/Assets/RiftRunner/Scenes RiftRunner/Assets/RiftRunner/Scripts/Presentation RiftRunner/Assets/RiftRunner/Tests/PlayMode RiftRunner/ProjectSettings/EditorBuildSettings.asset
git commit -m "feat: add generated gray-box vertical slice"
```

## Task 9: Import Representative Licensed Art, Audio, and Mobile Controls

**Files:**
- Create by extraction: `RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Hero`
- Create by extraction: `RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Alien02`
- Create by extraction: `RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Controls`
- Create by extraction: `RiftRunner/Assets/RiftRunner/Audio/RuntimeSamples`
- Create: `RiftRunner/Assets/RiftRunner/Editor/RuntimeSampleImporter.cs`
- Create: `docs/licenses/craftpix-character-license.txt`
- Create: `docs/licenses/craftpix-alien-license.txt`
- Create: `docs/licenses/craftpix-audio-license.txt`

**Interfaces:**
- Consumes: the four supplied ZIP archives in `/Users/user/Downloads`.
- Produces: runtime-ready representative sprites, control icons, and audio with deterministic import settings. Full animation clips are intentionally assigned to the presentation follow-up plan.

- [ ] **Step 1: Extract only the vertical-slice assets**

Run these commands individually:

```bash
mkdir -p /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Hero
mkdir -p /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Alien02
mkdir -p /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Controls
mkdir -p /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Audio/RuntimeSamples
unzip -j /Users/user/Downloads/craftpix-net-433232-game-character-sprites-pack.zip 'Png/Character/Idle/*.png' 'Png/Character/Walk/*.png' 'Png/Character/Jump/*.png' 'Png/Guns/Guns01.png' -d /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Hero
unzip -j /Users/user/Downloads/craftpix-net-104412-alien-v5-enemy-sprite-set.zip 'PNG/Alien02/Idle/*.png' 'PNG/Alien02/Walk/*.png' 'PNG/Alien02/Attack/*.png' -d /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Alien02
unzip -j /Users/user/Downloads/mobile-controls-1.zip 'Sprites/Style A/Large (2+?)/direction_left.png' 'Sprites/Style A/Large (2+?)/direction_right.png' 'Sprites/Icons/Large (2+?)/icon_jump.png' 'Sprites/Icons/Large (2+?)/icon_fire.png' 'Sprites/Icons/Large (2+?)/icon_burst.png' -d /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Art/RuntimeSamples/Controls
unzip -j /Users/user/Downloads/craftpix-net-892183-free-cyberpunk-audio-pack-4-for-pixel-games.zip 'Music/MP3/Battle_theme_exclusion_zone_looped.mp3' 'Sounds/Shot_1.wav' 'Sounds/Pumpkin_portal_magic.wav' -d /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner/Assets/RiftRunner/Audio/RuntimeSamples
```

Expected: hero idle/walk/jump frames, Alien02 idle/walk/attack frames, five control images, one music track, and two effects are present.

- [ ] **Step 2: Preserve license files**

Extract each corresponding `license.txt` into the exact `docs/licenses` filenames above. Verify each file is non-empty before committing.

- [ ] **Step 3: Add deterministic importer settings**

Create `RuntimeSampleImporter.cs`:

```csharp
using UnityEditor;
using UnityEngine;

namespace RiftRunner.Editor
{
    public sealed class RuntimeSampleImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains("Assets/RiftRunner/Art/RuntimeSamples/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.spritePixelsPerUnit = 100f;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.Contains("Assets/RiftRunner/Audio/RuntimeSamples/")) return;
            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = assetPath.EndsWith(".mp3") ? 0.55f : 0.75f;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = assetPath.EndsWith(".mp3");
        }
    }
}
```

- [ ] **Step 4: Replace gray-box renderers and HUD images**

Extend `VerticalSliceBuilder` with this loader:

```csharp
private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
```

At the end of `CreatePlayer`, before `return player`, add:

```csharp
Sprite hero = LoadSprite("Assets/RiftRunner/Art/RuntimeSamples/Hero/Idle_00.png");
if (hero != null)
{
    player.transform.localScale = Vector3.one;
    player.GetComponent<SpriteRenderer>().sprite = hero;
    player.GetComponent<BoxCollider2D>().size = new Vector2(0.8f, 1.4f);
}
```

At the end of `CreateEnemy`, add:

```csharp
Sprite alien = LoadSprite("Assets/RiftRunner/Art/RuntimeSamples/Alien02/Alien2-Idle_0.png");
if (alien != null)
{
    enemy.transform.localScale = Vector3.one;
    enemy.GetComponent<SpriteRenderer>().sprite = alien;
    enemy.GetComponent<BoxCollider2D>().size = new Vector2(1.1f, 1.1f);
}
```

In `CreateButton`, after assigning `image.color`, add:

```csharp
string iconPath = action switch
{
    TouchActionButton.Action.Left => "Assets/RiftRunner/Art/RuntimeSamples/Controls/direction_left.png",
    TouchActionButton.Action.Right => "Assets/RiftRunner/Art/RuntimeSamples/Controls/direction_right.png",
    TouchActionButton.Action.Jump => "Assets/RiftRunner/Art/RuntimeSamples/Controls/icon_jump.png",
    TouchActionButton.Action.Fire => "Assets/RiftRunner/Art/RuntimeSamples/Controls/icon_fire.png",
    _ => "Assets/RiftRunner/Art/RuntimeSamples/Controls/icon_burst.png"
};
Sprite icon = LoadSprite(iconPath);
if (icon != null)
{
    image.sprite = icon;
    image.preserveAspect = true;
}
```

- [ ] **Step 5: Rebuild and rerun all tests**

Run the scene-builder, Edit Mode, and Play Mode commands from earlier tasks.

Expected: all tests pass and the scene opens with representative supplied art.

- [ ] **Step 6: Commit**

```bash
git add RiftRunner/Assets/RiftRunner/Art/RuntimeSamples RiftRunner/Assets/RiftRunner/Audio/RuntimeSamples RiftRunner/Assets/RiftRunner/Editor docs/licenses
git commit -m "feat: integrate licensed vertical-slice assets"
```

## Task 10: Final Vertical-Slice Verification and Transfer Readiness

**Files:**
- Create: `RiftRunner/Assets/RiftRunner/Editor/BuildAutomation.cs`
- Create by Unity: `RiftRunner/Builds/macOS/RiftRunner.app`
- Modify: `README.md`

**Interfaces:**
- Consumes: the tested `VerticalSlice` scene.
- Produces: a local macOS development build and exact instructions for opening the project on the other computer.

- [ ] **Step 1: Add batch build automation**

```csharp
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace RiftRunner.Editor
{
    public static class BuildAutomation
    {
        public static void BuildMacDevelopment()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/RiftRunner/Scenes/VerticalSlice.unity" },
                locationPathName = "Builds/macOS/RiftRunner.app",
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(report.summary.result.ToString());
        }
    }
}
```

- [ ] **Step 2: Run the complete verification suite**

Run:

```bash
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -runTests -testPlatform EditMode -testResults /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/editmode-final.xml -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/editmode-final.log
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -runTests -testPlatform PlayMode -testResults /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/playmode-final.xml -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/playmode-final.log
/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/RiftRunner -executeMethod RiftRunner.Editor.BuildAutomation.BuildMacDevelopment -logFile /Users/user/Documents/game/.worktrees/rift-runner-vertical-slice/artifacts/build-final.log
```

Expected: both suites pass, build exits 0, and `RiftRunner.app` exists.

- [ ] **Step 3: Document transfer and opening**

Create `README.md` with:

```markdown
# Rift Runner: Lost Render

Local development version: 2021.3.3f1. Final mobile publishing target: Unity 6.3 LTS.

Open the `RiftRunner` folder as a Unity project. Unity 6.3 LTS may upgrade the project once on the publishing computer; commit or copy the project before accepting the upgrade. The first playable scene is `Assets/RiftRunner/Scenes/VerticalSlice.unity`.

Keyboard controls: A/D or arrow keys move, Space jumps, J fires, and K dashes. Mobile controls appear automatically in Play Mode and device builds.
```

- [ ] **Step 4: Inspect repository state**

Run:

```bash
git status --short
git diff --check
```

Expected: only intended README/build-automation changes remain; no whitespace errors. `RiftRunner/Library`, logs, and builds are ignored.

- [ ] **Step 5: Commit**

```bash
git add README.md RiftRunner/Assets/RiftRunner/Editor/BuildAutomation.cs
git commit -m "test: verify transferable Unity vertical slice"
```

## Plan Boundary

This plan ends with one playable gray-box stage. Separate follow-up plans will cover full animation controllers and VFX, all five enemies and three weapons, five stages and the robot boss, persistent progression and saves, production UI/audio, daily objectives, optimization, Android/iOS builds, and store services. Each follow-up plan must preserve the public interfaces established here or explicitly migrate them with tests.
