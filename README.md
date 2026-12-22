# SENG 216 — Space SHMUP (Group 6)

**Çankaya University — SENG 216: Introduction to Game Design and Development**  
Lab Assignment based on Jeremy Gibson Bond, *Introduction to Game Design, Prototyping, and Development* (3rd Ed.), **Chapters 31 & 32** (*Space SHMUP* & *Space SHMUP Plus*).

## Download & Play (Windows Build)
Download **`Group06_SpaceSHMUP.zip`** from the **[Releases](../../releases/latest)** page, extract it, and run `WindowsBuild/SpaceSHMUP.exe`.

## Controls
- **WASD / Arrow Keys:** Move Hero Ship
- **Space / Left Click:** Fire Weapons
- **R:** Restart Scene
- **Esc:** Quit

## Implemented Features (Chapters 31 & 32)
- **Scene & Core Loop:** `_Scene_0.unity`, `BoundsCheck`, `Main` (enemy spawning, weapon dictionary, PowerUp drops, score & high score, delayed restart), textbook physics layers & collision matrix (`Hero`, `ProjectileHero`, `Enemy`, `ProjectileEnemy`, `PowerUp`).
- **Hero & Shield:** `Hero` movement with roll/pitch banking, 0–4 `Shield` levels with rotating shield sphere, 5 `Weapon` slots with `fireEvent` delegate.
- **5 Enemy Types:**
  - `Enemy_0` (straight descent)
  - `Enemy_1` (sine-wave horizontal motion)
  - `Enemy_2` (diagonal sinusoidal easing)
  - `Enemy_3` (multi-point Bezier curve via `Utils.Bezier`)
  - `Enemy_4` (multi-part destructible `EnemyShield` hierarchy + smooth upper-screen movement)
- **Weapons & PowerUps:** `Blaster` (`B`), `Spread` (`S`), `Phaser` (`P`), and `Shield` (`O`), plus `BlinkColorOnHit`, `Parallax` dual-panel starfield, `SoundFX`, and `HUDController`.

## Unity Version
- Built with **Unity 6 (`6000.6.6f1`)** (Universal Render Pipeline).
