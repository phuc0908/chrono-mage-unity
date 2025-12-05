# Chrono Mage (Unity 2D)

Chrono Mage is a 2D Unity project using URP, featuring character movement, teleport, melee attack, fire spell effect, and a basic health UI.

## Requirements
- Unity: 6000.0.56f1
- Render Pipeline: Universal Render Pipeline (URP)

## Getting Started
1. Open the project with Unity 6000.0.56f1
2. Open the scene: `Assets/Scenes/SenceTest.unity`
3. Press Play

## Controls
- Move: Left / Right Arrow
- Teleport: W or Up Arrow
  - Idle: teleports straight up
  - Moving: teleports diagonally toward the facing direction
  - Cooldown: 0.5s
- Melee attack: D (triggers `attack` animation)
- Summon fire: Q (spawns `Fire.prefab`, 5s cooldown)
- Damage test: Space (reduce 10 HP via PlayerHealth)

## Core Features
- 2D movement with sprite flip based on facing direction
- Teleport logic with state-aware vertical/diagonal behavior and cooldown
- Melee attack animation trigger and a fire spell effect that auto-destroys
- Health system wired to a UI health bar (filled Image + TextMeshPro)

## Key Scripts
- `PlayerController.cs` — Movement, teleport, Animator bool `isRunning`.
- `PlayerAttack.cs` — Triggers melee attack and summons fire with cooldown.
- `FireEffect.cs` — Plays fire effect animation and self-destroys; can optionally deal damage on trigger.
- `HealthBar.cs` — Updates the health fill and numeric text.
- `PlayerHealth.cs` — Manages HP and `TakeDamage(int)`; temporarily maps Space to apply -10 HP for testing.

## Setup Notes
- For the fire effect to deal damage to the player:
  - Player needs a `Collider2D` (Is Trigger = OFF) and tag `Player`.
  - `Fire.prefab` needs a `Collider2D` (Is Trigger = ON).
  - Player must have `PlayerHealth` with a reference to the `HealthBar` in the Inspector.
- Health Bar UI:
  - `fillBar`: Image (Filled)
  - `healthText`: TextMeshProUGUI

## Directory Tree
```
chrono-mage-unity/
├─ Assets/
│  ├─ Animations/
│  ├─ Prefabs/
│  │  └─ Fire.prefab
│  ├─ Scenes/
│  │  └─ SenceTest.unity
│  ├─ Scripts/
│  │  ├─ FireEffect.cs
│  │  ├─ HealthBar.cs
│  │  ├─ PlayerAttack.cs
│  │  ├─ PlayerController.cs
│  │  └─ PlayerHealth.cs
│  ├─ Sprites/
│  ├─ Settings/
│  └─ UnityAssets/
├─ Packages/
│  ├─ manifest.json
│  └─ packages-lock.json
├─ ProjectSettings/
└─ README.md
```

## Build
1. File → Build Settings…
2. Add `Assets/Scenes/SenceTest.unity` to Scenes In Build
3. Select a target platform and Build

## Roadmap (suggested)
- Death animation and Game Over state when HP reaches 0
- Basic enemies with collision and simple AI
- Input remapping (New Input System)
- Gameplay balancing: speed, damage, cooldowns

## Assets & Licenses
Assets located under `Assets/UnityAssets` and related folders may have different licenses. Please verify licensing before distribution.
