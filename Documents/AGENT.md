# Agent Change Log (`AGENT.md`)

This file tracks all changes, additions, and architectural decisions made by the AI assistant in `Unity_Wind_Physics_Task_AbhiramRavula`. It is updated regularly alongside every change.

---

## Change Log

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
