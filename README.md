# Drone vs Enemy Combat Simulation (Prototype)

A functional Unity 3D prototype built for the **Unity Game Programmer Skill Assessment Task** (`Unity 6000.0.85f2`, Universal Render Pipeline).

**Repository:** https://github.com/AbhiramRavula/Unity_Wind_Physics_Task_AbhiramRavula

---

## Controls

| Action | Key / Input |
| :--- | :--- |
| Move Forward / Backward | `W` / `S` |
| Yaw Left / Right | `A` / `D` |
| Ascend | `Q` |
| Descend | `E` |
| Fire Missile | `Spacebar` |
| UI Navigation | Mouse Click (`Play` / `Restart`) |

---

## Features Implemented

### 1. Player Drone & Camera
- **Flight Controller (`DroneController.cs`):** `Rigidbody`-based flight with `W/S` forward/backward movement, `A/D` yaw rotation, `Q/E` vertical ascend/descend (with altitude clamping), and `Spacebar` missile firing with cooldown.
- **Crosshair Aiming:** Raycasts from the center of the main camera (`0.5, 0.5`) so fired missiles aim directly at the crosshair target point.
- **Follow Camera (`DroneCameraFollow.cs`):** Smooth third-person follow camera tracking the drone's position and heading.
- **Health & Respawn (`DroneHealth.cs`):** Tracks drone HP, plays explosion VFX on destruction, and respawns the drone after a short delay.
- **Audio & VFX:** Missile launch SFX (`FreeWeaponSFX_v1.1`) and explosion particle effects (`War FX`).

### 2. Missile System
- **Player Missile (`Missile.cs`):** `Rigidbody`-driven projectile (`PlayerMissile` prefab) that explodes on collision with `"Enemy"` or `"Target"` objects, spawning an explosion `ParticleSystem` + audio and destroying the hit target.

### 3. Enemy AI
- **Patrol & Combat (`EnemyAI.cs`):** Soldier characters (`Low Poly Soldiers Demo`) patrol assigned waypoints using `NavMeshAgent` on a baked `NavMeshSurface`.
- **Detection & Shooting:** Uses radius + `Physics.Raycast` line-of-sight checks to detect the player drone, stop patrolling, turn toward the drone, and fire `EnemyProjectile` bullets (`EnemyBullet` prefab) with gunshot SFX.

### 4. Target Objects
- **Dummy Targets (`TargetObject.cs`):** Static targets tagged `"Target"` that are destroyed on missile impact and update the remaining target counter.

### 5. UI & Game Loop
- **HUD & Menus (`UIManager.cs`, `GameManager.cs`):** Play Menu, active HUD (center crosshair, drone HP bar + text, remaining Enemies & Targets counters, Restart button), Respawn banner, and Win screen when all enemies and targets are cleared.

---

## Known Bugs or Limitations

- Prototype focuses on core combat and AI logic using free placeholder 3D models/VFX/SFX rather than custom art assets.
- Enemy soldiers do not lead moving targets when firing projectiles, so fast strafing/altitude changes can evade incoming fire.
- Soldier `Animator` parameters (`Speed`, `IsShooting`) are supported in `EnemyAI.cs` but optional depending on the Animator Controller setup.

---

## Screenshots & Demo Video

- **Screenshots:** *(Add gameplay screenshots here before final submission, e.g., `![Gameplay](Documents/screenshot.png)`)*
- **Demo Video:** *(Add link to demo video here)*
