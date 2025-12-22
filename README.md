# Chrono Mage (Unity 2D)

Chrono Mage is an action-adventure 2D Unity project using URP, featuring advanced character movement, magical combat, multi-map exploration, and boss battles.

## Requirements
- Unity: 6000.0.56f1
- Render Pipeline: Universal Render Pipeline (URP)
- Input System: New Unity Input System

## Getting Started
1. Open the project with Unity 6000.0.56f1.
2. Open the Main Menu scene: `Assets/Scenes/MainMenu.unity`.
3. Press Play to navigate through Level Selection.

## Controls
- **Move**: A / D or Left / Right Arrow
- **Teleport**: W or Up Arrow
  - Idle: teleports straight up
  - Moving: teleports diagonally toward the facing direction
- **Melee attack**: D (Default)
- **Summon fire**: Q (Default)
- **Settings**: Esc (to access Key Rebinding and Sound settings)

*Note: All combat keys can be remapped in the Settings menu.*

## Core Features
- **Map System**: Explore multiple maps (Map 1, Map 2, and the new Map 3 Village Outskirts).
- **Combat AI**: 
  - **Mini-Boss (Monk)**: Complex AI with lightning summoning skills.
  - **Archer Boss**: Precision archery AI synchronized with animation events.
- **Data Persistence**: Automatic saving of level progress (`LevelReached`) and custom key bindings (`Rebinds`) using `PlayerPrefs`.
- **Advanced Input**: Integrated with the new Unity Input System for smooth gameplay and key rebinding support.

## Key Scripts
### Player & Combat
- `PlayerController.cs` — Movement, teleport, and state management.
- `PlayerAttack.cs` — Combat logic handler for melee and fire skills.
- `PlayerMeleeHitbox.cs` — Precise collision detection for melee attacks.
- `FireEffect.cs` — Visual and damage logic for the Fire skill.

### AI & Enemies
- `EnemyMovement.cs` — Patrol and chase behavior with flying support.
- `EnemyHealth.cs` — Health management, damage reception, and death sequences.
- `ArcherBossController.cs` — Specialized archery AI for the Map 3 boss.
- `MiniBossController.cs` — Mage-type AI with skill-based attacks.

### System & UI
- `GameManager.cs` — Global game state (Singleton).
- `InputManager.cs` — Centralized input handling and rebinding logic.
- `LevelTimer.cs` — Global countdown and time-based game over.
- `LevelExit.cs` — Victory condition and progress saving.

## Directory Tree (Detailed)
```bash
Assets/
├── Prefabs/
│   ├── Arrow.prefab            # Projectile for Archer Boss
│   ├── Fire.prefab             # Player skill projectile
│   ├── LightningBolt.prefab    # Mini-Boss (Monk) skill
│   ├── Player.prefab           # Player Character
│   ├── Monk.prefab             # Mini-Boss Enemy
│   ├── bat-fly.prefab          # Standard flying enemy
│   ├── dino.prefab             # Standard ground enemy
│   └── ... (Items, UI, Managers)
├── Scenes/
│   ├── MainMenu.unity          # Entry point
│   ├── LevelSelect.unity       # Stage selection
│   ├── Map1.unity              # Introductory stage
│   ├── map2.unity              # Intermediate stage
│   └── map3.unity              # Archer Boss stage
└── Scripts/
    ├── ArcherBossController.cs  # Map 3 Boss AI
    ├── ArrowProjectile.cs       # Arrow physics and damage
    ├── PlayerController.cs      # Movement & Teleport
    ├── PlayerAttack.cs         # Combat bridge
    ├── EnemyHealth.cs          # General health system
    ├── EnemyMovement.cs        # General AI (Patrol/Chase)
    ├── Gameplay/
    │   └── ItemPickup.cs       # Heart, Teleport items
    ├── System/
    │   ├── GameManager.cs      # Singleton state manager
    │   ├── InputManager.cs     # Input mapping/rebinding
    │   └── LevelTimer.cs       # Countdown logic
    └── UI/
        ├── HealthBar.cs        # HP display logic
        └── TeleportStackUI.cs  # Skill charge display
```

## Build
1. File → Build Settings…
2. Add all map and menu scenes to "Scenes In Build".
3. Select target platform and Build.

## Roadmap & Progress
- [x] Character movement and teleport
- [x] Basic health UI and damage system
- [x] Level timer and Game Over
- [x] Multi-map support (Map 1, 2, 3)
- [x] Advanced Boss AI (Monk, Archer)
- [x] Key Rebinding system
- [x] Progress saving (PlayerPrefs)
- [ ] SFX and Background Music
- [ ] More enemy variants
- [ ] Skill tree / Shop system

## Assets & Licenses
Assets located under `Assets/UnityAssets` and related folders may have different licenses. Please verify licensing before distribution.
