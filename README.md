# Rocking Gravity

> A 2D platformer where players instantly flip gravity to walk on ceilings, floors, and walls while strategically spawning rocks to defeat enemies in physics-based puzzle challenges.

**[Play the Game](https://agam04.github.io/RockingGravity-GoldBuild/)** | **[Game Design Document](docs/Rocking_Gravity_GDD.pdf)**

---

## About

Rocking Gravity is a physics-based 2D platformer built in Unity for USC CSCI 526 (Advanced Mobile Devices and Game Consoles). The core innovation is a three-mode movement system — standard platforming, gravity flip, and top-down perspective — combined with a rock-spawning mechanic that doubles as a weapon, platform, and puzzle tool.

Unused rocks escalate into "zombie rocks" that chase the player, penalizing spam and rewarding strategic resource management. Three handcrafted levels introduce mechanics progressively, with analytics and death heatmapping used to tune difficulty throughout development.

---

## Controls

| Key | Action |
|-----|--------|
| A / ← | Move left |
| D / → | Move right |
| W / ↑ | Jump (double-jump supported) |
| Q | Flip gravity (floor ↔ ceiling) |
| E | Toggle top-down mode |
| Space | Spawn a rock |

---

## Key Mechanics

- **Gravity Flip** — Instantly reverse gravity to walk on ceilings. Rocks obey the current gravity direction.
- **Top-Down Mode** — Switch to a bird's-eye perspective with free 2D movement. Holes in this mode are instant death.
- **Rock Spawning** — Spawn physics rocks as platforms, projectiles against enemies, or pressure plate activators.
- **Zombie Rocks** — Idle rocks transform into pursuing enemies after ~6 seconds unless neutralized on a spike or enemy.
- **Rock Shield** — Collectible polygon shield that orbits the player and blocks up to 3 enemy projectiles.
- **Shooter Enemies** — Stationary ranged enemies that fire paper bullets periodically.
- **Pressure Plates & Moving Walls** — Place a rock on a plate to open gates and reveal paths.
- **Disappearing Platforms & Spikes** — Timed hazards requiring pattern recognition and quick movement.

---

## Team

| Name | Role |
|------|------|
| Agam Gupta | Team Captain, Physics, Features |
| Claire Thananopavarn | Product Manager, Analytics |
| Shruti Dhamecha | Guidance, AI, Gameplay |
| Gokul Duraisamy | Stenographer, Physics, Enemies |
| WeiHsi Lai | Game Feel, UI, Guidance |
| Yutian Lei | Game Feel, ZombieRock AI |

---

## Built With

- Unity 2D (C#)
- USC CSCI 526 — Fall 2025
