# Conventions

## Folder Structure

> Modify this if any changes are made to folder structure

## Folder Structure

```text
Assets/
├── _Game/
│   ├── Art/
│   │   ├── Animations/
│   │   ├── Fonts/
│   │   ├── Materials/
│   │   ├── Models/
│   │   ├── Textures/
│   │   └── VFX/
│   ├── Audio/
│   │   ├── Mixers/
│   │   ├── Music/
│   │   └── Sound/
│   ├── Code/
│   │   ├── Editor/
│   │   ├── Scripts/
│   │   ├── Shaders/
│   │   └── Tests/
│   ├── Docs/
│   ├── Level/
│   │   ├── Prefabs/
│   │   │   ├── Blocks/
│   │   │   ├── Characters/
│   │   │   ├── Enemies/
│   │   │   └── Weapons/
│   │   ├── Scenes/
│   │   └── UI/
│   ├── ScriptableObjects/
│   │   ├── Characters/
│   │   ├── Upgrades/
│   │   └── Weapons/
│   └── Settings/
├── _Sandbox/          # mirrors _Game, create folders as needed
└── ThirdParty/
```

- `_Game`: production assets
- `_Sandbox`: experiments and test scenes
- `ThirdParty`: all plugins
- `ScriptableObjects`: asset instances only, their classes go in `Code/Scripts`
- `Prefabs/Blocks`: handcrafted map blocks
- `Settings`: render pipeline assets, input actions and similar
- `Code/Editor`: editor-only scripts, left out of builds
- `Code/Tests`: automated tests

##### Notes:
- **Empty folders:** Git ignores them by default, so add a `.keep` file to any you want committed.
- **Plugins:** some only work from a specific path (such as `Assets/Plugins`), so check before moving them. Package Manager packages stay outside `ThirdParty`.


## Naming

### General
- No spaces in file or folder names
- Folders: `PascalCase`, e.g. `Textures/Weapons`, `Scripts/AI/EnemyActions`
- Assets: category first, then `camelCase`, e.g. `enemy_skeleton`, `weapon_longSword`
- Prefer descriptive suffixes to numbers; if numbering, use two digits (`rock_01`)
- No version suffixes like `_final` or `_v2`, Git handles versions
- Apply rules consistently; if a rule changes, rename affected assets together
- Keep our own assets separate from third-party assets

### Assets

| Type | Pattern | Example |
| --- | --- | --- |
| Prefab | `category_name` | `enemy_skeleton` |
| Map block | `block_name_variant` | `block_corridor_broken` |
| Scene | `PascalCase` | `MainMenu` |
| Material | `category_name` | `wall_stone` |
| Model (FBX) | `category_name` | `weapon_longSword` |
| Animation | `character_action` | `john_dodge` |
| Audio | `category_name` | `sfx_swordHit` |
| ScriptableObject asset | `category_name` | `weapon_longSword` |

### Texture Suffixes

| Suffix | Map |
| --- | --- |
| `_AL` | Albedo |
| `_N` | Normal |
| `_MT` | Metallic |
| `_R` | Roughness |
| `_AO` | Ambient Occlusion |
| `_EM` | Emission |
| `_M` | Mask |

### ScriptableObjects
- Class: `PascalCase` + `SO`, e.g. `WeaponDataSO`
- Use `[CreateAssetMenu]` so assets can be created from the editor

### Code

| Item | Convention | Example |
| --- | --- | --- |
| Class | `PascalCase` noun | `PlayerController` |
| MonoBehaviour file | Same name as the class, one per file | `PlayerController.cs` |
| Shader | `PascalCase` | `WaterSurface.shader` |
| Interface | `I` + adjective | `IDamageable` |
| Method | `PascalCase`, starts with a verb | `TakeDamage()` |
| Bool method | Phrased as a question | `IsRunOver()` |
| Property / public field | `PascalCase` | `MaxHealth` |
| Private field | `m_` + `camelCase` | `m_currentStamina` |
| Static field | `s_` prefix | `s_activePlayers` |
| Constant | `k_` + `PascalCase` | `k_MaxPlayers` |
| Bool variable | Starts with a verb | `isDead` |
| Local / parameter | `camelCase` | `damageAmount` |
| Enum and values | `PascalCase`, singular | `WeaponType.Sword` |
| Flags enum | Plural | `DamageTypes` |
| Namespace | `PascalCase`, mirrors folders | `Game.Combat` |
| USS (UI Toolkit) | `kebab-case` | `health-bar` |

### Events
- Name with a verb phrase: `OpeningDoor` (before), `DoorOpened` (after)
- Method that raises it: `OnDoorOpened`
- Handler: `Subject_Event`, e.g. `GameEvents_DoorOpened`
- Prefer `System.Action` (Unity guide suggestion, we can modify this if we want)

### Variable Habits
- Meaningful names, avoid abbreviations (except loop counters and math)
- No redundant names, e.g. `Score` rather than `PlayerScore` inside `Player`
- One variable declaration per line

## Branching

//TODO

## Scenes and Prefabs

- Discuss how we avoid merge conflicts? //TODO
- [UnityYAMLMerge](https://docs.unity3d.com/6000.2/Documentation/Manual/SmartMerge.html)

---

Related: [[Architecture Home]] · [[Architecture To Do]] · [[Project Setup]]
