# Implementation Plan — Drone vs Enemy Combat Simulation (Prototype)

**Project:** `Unity_Wind_Physics_Task_AbhiramRavula`  
**Unity Version:** `6000.0.85f2` (Unity 6, Universal Render Pipeline `17.0.4`)  
**Key Installed Packages:**
- `com.unity.ai.navigation` (`2.0.15`) — `NavMeshSurface` & `NavMeshAgent`
- `com.unity.inputsystem` (`1.20.0`) — Unity Input System (`Active Input Handling` set to `Both`)
- `com.unity.render-pipelines.universal` (`17.0.4`) — URP

**Reference:** [Unity Game Programmer Task.pdf](./Unity%20Game%20Programmer%20Task.pdf)

---

## Confirmed Design Decisions
- **Workflow:** AI writes clean, modular C# scripts under `Assets/Scripts/`; AI provides step-by-step Unity Editor instructions for prefabs, scene setup, NavMesh baking, and Inspector wiring.
- **Assets:** Free Unity Asset Store assets (drone mesh/model, low-poly soldier, explosion VFX, basic SFX) with URP material upgrade where needed, plus Unity primitives/ParticleSystem fallbacks.
- **Input Handling:** `Active Input Handling` set to `Both` in Project Settings.
- **Drone Controls:**
  - `W` / `S`: Move forward / backward along drone heading
  - `A` / `D`: Yaw (rotate) left / right (fixed pitch/roll, no mouse-look)
  - `Q`: Ascend | `E`: Descend
  - `Spacebar`: Fire missile
- **Drone Health & Respawn:** Drone takes damage from enemy projectiles, displays a health/damage bar on the HUD, and can be destroyed and respawned (with a Game Over / Restart option).
- **UI / HUD:** Play menu, crosshair, drone health bar, remaining target/enemy counter, and restart button.
- **README:** Maintained at repository root ([README.md](../README.md)).

---

## Phased Execution Plan

### Phase 1: Project Setup & Scene Foundation
- [ ] Verify `Active Input Handling` is set to `Both` in **Project Settings > Player**.
- [ ] Create clean folder structure under `Assets/`: `Scripts/`, `Prefabs/`, `Materials/`, `Audio/`, `VFX/`, `Scenes/`.
- [ ] Import chosen free assets (Drone model, Soldier character, Explosion VFX / Audio) and upgrade any Built-in materials to URP if needed.
- [ ] Configure tags in Unity Tag Manager: `Target`, `Enemy`, `Player`, `Missile`, `EnemyProjectile`.
- [ ] Build prototype arena in the main scene (ground, cover/obstacles) and bake `NavMeshSurface`.

### Phase 2: Player Drone, Health & Follow Camera
- [ ] `DroneController.cs`:
  - `W/S` forward/back, `A/D` yaw, `Q` ascend, `E` descend.
  - Smooth movement/rotation, thruster particle system toggle/intensity, and engine/fire audio.
  - `Spacebar` missile firing with configurable fire rate and muzzle `Transform`.
- [ ] `DroneHealth.cs`:
  - Tracks current/max HP, `TakeDamage(float amount)`, hit SFX/VFX, destruction + respawn/game-over event for UI.
- [ ] `DroneCameraFollow.cs`:
  - Smooth third-person follow camera behind/above the drone, tracking its yaw heading.
- [ ] Assemble `PlayerDrone` prefab.

### Phase 3: Missile System & Destroyable Targets
- [ ] `Missile.cs`:
  - `Rigidbody` forward velocity + auto-destroy lifetime.
  - `OnCollisionEnter`: spawns `ExplosionVFX` prefab + explosion SFX, destroys `"Target"` or `"Enemy"` objects (or calls `TakeDamage`), and destroys itself.
- [ ] `TargetObject.cs`:
  - Attached to dummy targets tagged `"Target"`; notifies `GameManager` / UI counter when destroyed.
- [ ] Assemble `Missile` prefab, `ExplosionVFX` prefab, and `DummyTarget` prefab(s).

### Phase 4: Enemy Soldier AI
- [ ] `EnemyAI.cs`:
  - **Patrol:** Uses `NavMeshAgent` to cycle through assigned `Transform[]` waypoints.
  - **Detection:** Sphere collider trigger and/or `Raycast` line-of-sight check for the `PlayerDrone`.
  - **Combat:** Stops `NavMeshAgent`, smoothly rotates toward the drone, and fires `EnemyProjectile` at a set fire rate.
  - **Death:** Destroyed on player missile impact; notifies `GameManager` / UI counter.
- [ ] `EnemyProjectile.cs`:
  - `Rigidbody` projectile aimed at the drone; deals damage to `DroneHealth` on impact and cleans up.
- [ ] Assemble `EnemySoldier` prefab with `NavMeshAgent`, `Animator` (if using soldier animations), collider, and detection zone.

### Phase 5: Minimal UI, Play Menu & Game Loop
- [ ] `GameManager.cs`:
  - Tracks active Enemies and Targets counts, handles Play state, Drone Respawn / Game Over, Win state (all enemies & targets cleared), and Scene Restart.
- [ ] `UIManager.cs`:
  - Play Menu panel, HUD (crosshair, drone health bar, enemy/target counters), Win/Game Over panel, and Restart button.

### Phase 6: Testing, Build & Submission Prep
- [ ] Full playtest: patrol -> detection -> combat -> drone damage/respawn -> target & enemy destruction -> win/restart.
- [ ] Build Windows standalone executable and verify.
- [ ] Update root [README.md](../README.md) with final controls, features, known bugs/limitations, and screenshots.
- [ ] Record demo video and package `.zip` (excluding `Library/` and `Temp/`).
