# Drone vs Enemy Combat Simulation (Prototype)

A functional Unity 3D prototype built for the **Unity Game Programmer Skill Assessment Task** (`Unity 6000.0.85f2`, Universal Render Pipeline).

**Repository:** https://github.com/AbhiramRavula/Unity_Wind_Physics_Task_AbhiramRavula  
**Playable Demo (Unity Play):** https://play.unity.com/en/games/2e279af3-6aa4-499e-a05b-fc289792c67c/dronesim

---

## Controls

| Action | Desktop (Keyboard / Mouse) | Mobile (Touch UI) |
| :--- | :--- | :--- |
| Move Forward / Backward | `W` / `S` | Virtual Joystick (Up / Down) |
| Yaw Left / Right | `A` / `D` | Virtual Joystick (Left / Right) |
| Ascend | `Q` | Ascend (`▲`) Hold Button |
| Descend | `E` | Descend (`▼`) Hold Button |
| Fire Missile | `Spacebar` | Fire (`🚀`) Button |
| Toggle Mobile Controls | Click Touch Toggle Icon | Tap Touch Toggle Icon *(auto-enabled on mobile)* |
| UI Navigation | Mouse Click (`Play` / `Restart`) | Tap (`Play` / `Restart`) |

---

## Features Implemented

### 1. Player Drone & Camera
- **Flight Controller (`DroneController.cs`):** Interpolated `Rigidbody`-based flight (`W/S` forward/backward, `A/D` yaw rotation, `Q/E` ascend/descend with altitude clamping), air-drag inertia, and `Spacebar` missile firing with cooldown.
- **Crosshair Aiming:** Raycasts from the center of the main camera (`0.5, 0.5`) so fired missiles aim directly at the crosshair target point.
- **Follow Camera (`DroneCameraFollow.cs`):** Smooth, scale-independent third-person follow camera tracking the drone's position and heading.
- **Health & Respawn (`DroneHealth.cs`):** Tracks drone HP, plays explosion VFX on destruction, and respawns the drone after a short delay.
- **Audio & VFX:** Missile launch SFX (`FreeWeaponSFX_v1.1`) and explosion particle effects (`War FX`).

### 2. Missile System
- **Player Missile (`Missile.cs`):** `Rigidbody`-driven (`ContinuousDynamic`) projectile (`PlayerMissile` prefab) with swept `SphereCast` anti-tunneling that explodes on collision with `"Enemy"` or `"Target"` objects, spawning an explosion `ParticleSystem` + audio and destroying the hit target.

### 3. Enemy AI
- **Patrol & Combat (`EnemyAI.cs`):** Soldier characters (`Low Poly Soldiers Demo`) patrol assigned waypoints using `NavMeshAgent` on a baked `NavMeshSurface`.
- **Detection & Shooting:** Uses radius + `Physics.Raycast` line-of-sight checks to detect the player drone, stop patrolling, turn toward the drone, and fire `EnemyProjectile` bullets (`EnemyBullet` prefab) with gunshot SFX.

### 4. Target Objects
- **Dummy Targets (`TargetObject.cs`):** Static targets tagged `"Target"` that are destroyed on missile impact and update the remaining target counter.

### 5. UI, Mobile Touch Controls & Game Loop
- **HUD & Menus (`UIManager.cs`, `GameManager.cs`):** Play Menu (with custom title banner & app icon), active HUD (center crosshair, drone HP bar + text initialized at startup, remaining Enemies & Targets counters, Restart button), Respawn banner, and Win screen when all enemies and targets are cleared.
- **Mobile Touch Controls (`VirtualJoystick.cs`, `HoldButton.cs`, `MobileControlsManager.cs`):** Auto-detects mobile/handheld platforms at startup (`Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld`) and includes a corner `TouchToggleButton` to show/hide the on-screen virtual joystick, ascend/descend hold buttons, and missile fire button on any device.

---

## Known Bugs or Limitations

- Prototype focuses on core combat and AI logic using free placeholder 3D models/VFX/SFX rather than custom art assets.
- Enemy soldiers do not lead moving targets when firing projectiles, so fast strafing/altitude changes can evade incoming fire.
- Soldier `Animator` parameters (`Speed`, `IsShooting`) are supported in `EnemyAI.cs` but optional depending on the Animator Controller setup.

---

## Assets Used (Unity Asset Store — Free)

All gameplay C# scripts (`Assets/Scripts/`) were custom-written for this prototype. The following free Unity Asset Store packages were used for 3D models, VFX, and SFX:

- **[FREE Drone Controller / Mini Drone Set 1](https://assetstore.unity.com/packages/tools/systems/free-drone-controller-397442)** (`3D Asset Studio`) — 3D drone model (`Mini_Drone_1`).
- **[Low Poly Soldiers Demo](https://assetstore.unity.com/packages/3d/characters/low-poly-soldiers-demo-73611)** (`Polygon Blacksmith`) — Enemy soldier 3D character (`Soldier_demo_Prefab`).
- **[War FX](https://assetstore.unity.com/packages/package/5669)** (`Jean Moreno / JMO Assets`) — Explosion and impact particle effects (`WFX_Explosion`).
- **[Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474)** (`SoundLab_1`) — Missile launch, explosion, and enemy gunfire SFX.

---

## Screenshots & Demo Video

### Play Menu
![Play Menu](Documents/MenuScreenShot.png)

### Gameplay
![Gameplay](Documents/gameplay.png)

### Demo Video
<video src="Documents/DemoVideo.mp4" controls width="100%"></video>

- **[Watch / Download Demo Video (`DemoVideo.mp4`)](Documents/DemoVideo.mp4)**

### Physics & Parameters Data
- **[Game Physics & Parameters (`Game_Physics_And_Parameters.xlsx`)](Documents/Game_Physics_And_Parameters.xlsx)** — Complete table of drone flight speeds, inertia, missile/bullet velocities, enemy AI parameters, and Unity physics metadata.
