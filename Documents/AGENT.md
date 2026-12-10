# Agent Change Log (`AGENT.md`)

This file tracks all changes, additions, and architectural decisions made by the AI assistant in `Unity_Wind_Physics_Task_AbhiramRavula`. It is updated regularly alongside every change.

---

## Change Log

### [2026-12-10] — Synced `README.md` & `Game_Physics_And_Parameters.xlsx` for Mobile Controls
- **Updated:**
  - `README.md` — Added Mobile Touch Controls to the Controls table and Features Implemented section.
  - `Documents/Game_Physics_And_Parameters.xlsx` — Added `VirtualJoystick.cs` (`handleRange`, `deadZone`) and `MobileControlsManager.cs` (`autoDetectMobileOnStart`) parameters, and updated `DroneCameraFollow` notes.

### [2026-12-10] — Fixed Initial Health Bar Showing `0` at Startup
- **Updated:**
  - `Assets/Scripts/Managers/GameManager.cs` — Explicitly initialized `uiManager.UpdateHealthBar(playerDrone.CurrentHealth, playerDrone.MaxHealth)` in `Start()` so script execution order between `DroneHealth.Start()` and `GameManager.Start()` no longer leaves the health bar at `0`.

### [2026-12-10] — Added Mobile Touch Controls & Auto-Detect Toggle Scripts
- **Created:**
  - `Assets/Scripts/UI/VirtualJoystick.cs` — On-screen touch joystick (`Horizontal` = Yaw, `Vertical` = Forward/Back).
  - `Assets/Scripts/UI/HoldButton.cs` — Press-and-hold UI button handler for Ascend / Descend.
  - `Assets/Scripts/UI/MobileControlsManager.cs` — Auto-detects mobile/handheld devices at `Start()`, provides `ToggleMobileControls()` for the corner icon button, and forwards touch inputs + Fire button to `DroneController`.
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Added `SetMobileInput()` and `TriggerMobileFire()` so keyboard and touch inputs combine cleanly.
  - `Assets/sprites/watermarked_img_12843685632106551298.png` & `watermarked_img_73812416106332065571.png` — Converted from misnamed WebP to true `PNG RGBA` so Unity imports them cleanly.

### [2026-12-08] — Enabled Real-Time Pitch & Roll Banking Without Separate `visualModel`
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Applied smooth pitch (`W/S`) and roll/bank (`A/D`) directly to `rb.MoveRotation()` when `visualModel` is `null` (using horizontal `currentYawAngle` for flight forward direction).
  - `Assets/Scripts/Player/DroneCameraFollow.cs` — Used horizontal yaw (`Quaternion.Euler(0, target.eulerAngles.y, 0)`) so the camera stays level and smooth while the drone banks and pitches.

### [2026-12-07] — Added Unity Play Link to `README.md`
- **Updated:**
  - `README.md` — Added playable Unity Play link (`https://play.unity.com/en/games/2e279af3-6aa4-499e-a05b-fc289792c67c/dronesim`) at the top of the README.

### [2026-12-07] — Generated Submission PDF (`Abhiram_details.pdf`)
- **Created/Updated:**
  - `Documents/Abhiram_details.pdf` — Candidate submission PDF with personal/educational/experience details, Current CTC (`None (Last internship stipend: 15,000 per month)`), clickable GitHub repository link, clickable Google Drive link (build/zip), and embedded UI/gameplay screenshots (`MenuScreenShot.png`, `gameplay.png`).

### [2026-12-07] — Embedded Screenshots, Demo Video & Excel Link in `README.md`
- **Updated:**
  - `README.md` — Embedded `Documents/MenuScreenShot.png` and `Documents/gameplay.png`, added inline `<video>` player + fallback link for `Documents/DemoVideo.mp4`, and linked `Documents/Game_Physics_And_Parameters.xlsx`.

### [2026-12-07] — Added Free Asset Store Credits to `README.md`
- **Updated:**
  - `README.md` — Added `## Assets Used (Unity Asset Store — Free)` listing `FREE Drone Controller / Mini Drone Set 1`, `Low Poly Soldiers Demo`, `War FX`, and `Free Weapon Sound Effects`.

### [2026-12-07] — Final Sync of `Game_Physics_And_Parameters.xlsx` and `README.md`
- **Updated:**
  - `Documents/Game_Physics_And_Parameters.xlsx` — Synced `idleRotorSpeed` (`650`), `boostRotorSpeed` (`1150`), `rb.interpolation` (`Interpolate`), and `Missile.cs` `rb.collisionDetectionMode` (`ContinuousDynamic`).
  - `README.md` — Updated with interpolated flight, scale-independent follow camera, and swept `SphereCast` anti-tunneling details.

### [2026-12-07] — Fixed `Missile.cs` Self-Hit on `SphereCastAll`
- **Updated:**
  - `Assets/Scripts/Combat/Missile.cs` — Updated `IsSelfOrPlayerCollider()` so `SphereCastAll` ignores the missile's own `Transform` / children (`col.transform == transform || col.transform.IsChildOf(transform)`), fixing immediate self-explosion on spawn, and removed temporary diagnostic logs.

### [2026-12-07] — Fixed Drone Jitter & Propeller Rotation in `DroneController.cs`
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Enabled `RigidbodyInterpolation.Interpolate` in `Awake()`, moved yaw rotation to `rb.MoveRotation()` inside `FixedUpdate()` to eliminate camera/physics jitter, and updated `UpdateRotors()` to spin around `transform.TransformDirection(rotorSpinAxis)` in `Space.World` at `650°/s` idle / `1150°/s` boost (avoiding FBX axis mismatches and strobe/wagon-wheel aliasing).

### [2026-12-07] — Updated Excel Counts (4 Enemies, 4 Targets) & Missile Parameters
- **Updated:**
  - `Documents/Game_Physics_And_Parameters.xlsx` — Updated `Enemy Count (Scene)` and `Dummy Target Count (Scene)` to `4` (matching `MainScene.unity`) and added `Missile.hitCheckRadius = 0.25 m`.

### [2026-12-07] — Fixed Drone Movement Lock & Missile Self-Explosion at `FirePoint`
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Added guard in `Awake()` so if `visualModel` is accidentally assigned to the root `PlayerDrone` Transform, it clears the reference instead of overwriting `transform.position` and locking the drone in place.
  - `Assets/Scripts/Combat/Missile.cs` — Added `IsPlayerCollider()` check (`CompareTag("Player") || GetComponentInParent<DroneController>() != null`) so missiles ignore all colliders in the `PlayerDrone` hierarchy (including untagged child colliders near `FirePoint`).

### [2026-12-07] — Added Swept `SphereCast` Anti-Tunneling to `Missile.cs`
- **Updated:**
  - `Assets/Scripts/Combat/Missile.cs` — Enabled `CollisionDetectionMode.ContinuousDynamic` in `Awake()` and added swept `Physics.SphereCastAll` in `FixedUpdate()` (`hitCheckRadius = 0.25m`) so fast missiles consistently register hits on soldiers and targets without tunneling.

### [2026-12-07] — Upgraded `DroneController` for Realistic Quadcopter Feel
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Added smooth yaw inertia (`yawSmoothing = 8`), air-drag movement inertia (`movementSmoothing = 4`), velocity-based pitch & turn roll banking (`maxPitchTilt = 14`, `maxRollTilt = 18`), subtle hover bobbing (`hoverBobAmplitude = 0.06`, `hoverBobFrequency = 2.2`), and optional rotor spin (`rotors`, `idleRotorSpeed`, `boostRotorSpeed`).

### [2026-12-07] — Fixed `DroneCameraFollow` Scale-Independent Offset
- **Updated:**
  - `Assets/Scripts/Player/DroneCameraFollow.cs` — Replaced `target.TransformPoint(localOffset)` with `target.position + (target.rotation * localOffset)` so scaling `PlayerDrone` no longer multiplies the camera distance.

### [2026-12-07] — Created Physics & Parameters Excel Workbook
- **Created:**
  - `Documents/Game_Physics_And_Parameters.xlsx` — Multi-sheet Excel workbook documenting project metadata, Unity physics settings, `DroneController` / `DroneHealth` / `DroneCameraFollow` defaults, `Missile` & `EnemyProjectile` velocities/forces, and `EnemyAI` / `GameManager` parameters.

### [2026-12-07] — Updated `README.md` & Audited Submission Readiness
- **Updated:**
  - `README.md` — Added GitHub repository link (`https://github.com/AbhiramRavula/Unity_Wind_Physics_Task_AbhiramRavula`), finalized controls, implemented features list, and known limitations.
- **Audited:**
  - Confirmed `MainScene.unity` has baked `NavMeshData`, tags, `EnemyAI` waypoints/firepoints, `DroneController` audio, and UI bindings.
  - Flagged remaining items: add `MainScene.unity` to Build Settings (`EditorBuildSettings.asset`), add thruster `ParticleSystem` to `PlayerDrone`, create playable build, and add screenshots/demo video.

### [2026-12-06] — Added Crosshair Raycast Aiming to `DroneController`
- **Updated:**
  - `Assets/Scripts/Player/DroneController.cs` — Updated `FireMissile()` with `GetCrosshairAimRotation()` to raycast from the center of `Camera.main` `(0.5, 0.5)` (ignoring the drone's own colliders) and aim spawned missiles directly at the crosshair target point.

### [2026-12-05] — Core C# Gameplay, Enemy AI & UI Scripts Created
- **Created:**
  - `Assets/Scripts/Player/DroneController.cs` — Keyboard flight (`W/S` move, `A/D` yaw, `Q` ascend, `E` descend), `Spacebar` missile firing, visual tilt, thruster VFX, engine/fire audio.
  - `Assets/Scripts/Player/DroneHealth.cs` — Drone HP, `TakeDamage`, death explosion/SFX, respawn reset.
  - `Assets/Scripts/Player/DroneCameraFollow.cs` — Smooth third-person follow camera tracking the drone.
  - `Assets/Scripts/Combat/Missile.cs` — `Rigidbody` player missile; explodes on collision and destroys `"Target"` or `"Enemy"` objects.
  - `Assets/Scripts/Combat/TargetObject.cs` — Destroyable dummy target component that registers/unregisters with `GameManager`.
  - `Assets/Scripts/Enemy/EnemyAI.cs` — `NavMeshAgent` waypoint patrol, Raycast line-of-sight + radius detection, aim and shoot at drone, optional `Animator` support.
  - `Assets/Scripts/Enemy/EnemyProjectile.cs` — `Rigidbody` enemy bullet/projectile that damages `DroneHealth`.
  - `Assets/Scripts/Managers/GameManager.cs` — Game state (Play menu, active play, drone respawn, win detection, scene restart) and Enemy/Target tracking.
  - `Assets/Scripts/Managers/UIManager.cs` — Play menu, HUD (crosshair, health bar, counters), respawn banner, win screen, restart button.

### [2026-12-05] — Plan Finalized & README Moved to Root
- **Updated:**
  - `Documents/IMPLEMENTATION_PLAN.md` — Locked in confirmed design decisions (workflow, `Both` input handling, `W/S` move, `A/D` yaw, `Q` ascend / `E` descend, drone health + respawn, minimal HUD + Play menu, free assets).
  - Moved `Documents/README.md` to repository root (`README.md`) and updated it with confirmed controls and planned features.
- **Researched:**
  - Verified `FREE Drone Controller` (`397442`) by Game Seed Assets and identified free Unity Asset Store options for soldier character, explosion VFX, and SFX.
- **Code/Unity Asset Changes:** None yet (ready to begin Phase 1).

### [2026-12-05] — Initial Project Inspection & Documentation Setup
- **Inspected:**
  - `Documents/Unity Game Programmer Task.pdf` (Task specification: *Drone vs Enemy Combat Simulation (Prototype)*).
  - `ProjectSettings/ProjectVersion.txt` (Confirmed Unity `6000.0.85f2`).
  - `Packages/manifest.json` (Confirmed `com.unity.ai.navigation` `2.0.15`, `com.unity.inputsystem` `1.20.0`, `com.unity.render-pipelines.universal` `17.0.4`).
  - Workspace root and `Assets/` directory structure.
- **Created:**
  - `Documents/IMPLEMENTATION_PLAN.md` — Phased execution plan and list of clarifying questions.
  - `Documents/AGENT.md` — This change log file.
  - `Documents/README.md` — Initial project README template aligned with the task's submission guidelines.
