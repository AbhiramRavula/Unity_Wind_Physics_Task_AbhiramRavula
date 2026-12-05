# Drone vs Enemy Combat Simulation (Prototype)

A functional Unity 3D prototype built for the Unity Game Programmer Skill Assessment Task.

> **Status:** Implementation Plan Finalized — Ready for Phase 1 (`Unity 6000.0.85f2` URP)

---

## Controls

| Action | Key / Input |
| :--- | :--- |
| Move Forward / Backward | `W` / `S` |
| Yaw Left / Right | `A` / `D` |
| Ascend | `Q` |
| Descend | `E` |
| Fire Missile | `Spacebar` |

---

## Features Implemented

### Planned Core Features
- **Player Drone:** Keyboard flight (`W/S` forward/back, `A/D` yaw, `Q` ascend, `E` descend), missile firing (`Spacebar`), follow camera, thruster audio & particle effects, health/damage system with respawn.
- **Missile System:** `Rigidbody`-based missile prefab that explodes and destroys enemies or targets on collision with an explosion particle effect and SFX.
- **Enemy AI:** Soldier character patrolling waypoints via `NavMesh`, detecting the drone in range (collider/raycast), stopping, aiming, and firing projectiles at the drone.
- **Target Objects:** Destroyable dummy targets tagged `"Target"`.
- **UI / HUD:** Play menu, crosshair, drone health/damage bar, remaining target & enemy counter, and restart button.

---

## Known Bugs or Limitations

- Prototype currently in initial setup phase; gameplay systems not yet implemented.

---

## Screenshots & Demo Video

- **Screenshots:** *(To be added after gameplay implementation)*
- **Demo Video:** *(To be linked/included before submission)*
