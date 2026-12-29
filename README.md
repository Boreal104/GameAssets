# GameAssets: Codes
## This Branch Includes Some Scripts That Might Be Helpful & Inspiring

Everything is in the [Scripts](Scripts) folder, sorted by what it is for:

| Folder | What is inside |
|---|---|
| [Audio](Scripts/Audio) | Sound effects, music playlist, volume sliders, beat detection |
| [Camera](Scripts/Camera) | Follow cameras, shake, fixed views, parallax |
| [Combat](Scripts/Combat) | Health, weapons, projectiles, melee, combos, enemies |
| [Core](Scripts/Core) | Shared helpers: input, object pool, saving, easing. The other folders need this one |
| [Movement](Scripts/Movement) | Platformer, top-down, first person, slingshot, wandering |
| [Progression](Scripts/Progression) | Score, coins, upgrades, XP, levels and stars, pickups |
| [Spawning](Scripts/Spawning) | Random spawner and enemy waves |
| [UI](Scripts/UI) | Bars, menus, dialogue, level select, phone controls |
| [World](Scripts/World) | Roads, grids, waypoint arrow, color changes |

## Install

Use one of these:

- **Package Manager:** choose **Install package from git URL** (called **Add package from git URL** in Unity 2022) and paste `https://github.com/Boreal104/GameAssets.git#Codes`
- **Copy:** download this branch and drop the `Scripts` folder into your project's `Assets` folder. Choose this if you want to edit the scripts.

Do not use both in the same project.

**Needs:** Unity 2022.3 or newer, and the TextMeshPro and Unity UI packages, which are part of the normal project templates. If **Active Input Handling** is set to the new Input System or Both, the Input System package must be installed too.

In your own scripts, add `using Boreal;`. If your scripts are in an assembly definition, add a reference to `Boreal.Toolkit`.

## Quick starts

**2D platformer**
1. Player: `Rigidbody2D`, a `Collider2D`, `PlatformerController2D`, `Health`. Tag it `Player`.
2. Put the ground on its own layer and select that layer in the controller.
3. Camera: `CameraFollow2D` with the player as Target, plus `CameraShake`.
4. Enemy: `Rigidbody2D`, a `Collider2D`, `EnemyAI2D`, `Health`, `MeleeAttack`, `DamageFeedback`. Set Ground Layers on the AI, and set Target Layers on the attack to the player's layer so enemies do not hit each other.

**Wave survival in 3D**
1. Player: `Rigidbody`, a collider, `TopDownController`, `Health`, and a `Weapon` on a child. Tag it `Player`.
2. Bullet prefab: a mesh with `Projectile`. Assign it to the weapon.
3. Enemy prefab: `Rigidbody`, a collider, `ChaseEnemy`, `Health`.
4. Empty object: `WaveSpawner` with the enemy prefab in the list.

**Phone controls**
Add a `VirtualJoystick` and some `HoldButton`s to a Canvas. They feed `GameInput`, so the movement and weapon scripts respond without extra setup.

**Health bar**
Add `StatBar` to a UI object, set its Fill image, then connect `Health > On Changed` to `StatBar.SetValue` in the *Dynamic float* section.

**From code**

```csharp
using Boreal;

GameObject enemy = Pool.Spawn(prefab, position, Quaternion.identity);
Damage.TryDeal(enemy.transform, 25f);
CameraShake.Shake(0.4f);
AudioManager.Play(hitSound);
Wallet.Add("Coins", 10);
if (GameInput.GetButtonDown(GameButton.Jump)) { }
```

## Good to know

- Objects from `Pool.Spawn` are reused. Reset their state in `OnEnable`, and remove them with `Pool.Despawn`.
- `Wallet`, high scores and upgrades are stored in PlayerPrefs, which players can edit.
- Animator parameters are optional. Missing ones are skipped.

## All scripts

### [Core](Scripts/Core)

| Script | What it does |
|---|---|
| `AliveTracker` | Counts how many of the objects you spawned still exist. |
| `AnimatorExtensions` | Checks if an animator has a parameter, so parameters can be optional. |
| `BorealExtensions` | Shuffle, random item, time and number formatting, renderer bounds, smooth damping and other small helpers. |
| `Ease` | Small easing and tween helper, so UI scripts do not need LeanTween or DOTween. |
| `GameInput` | One place to read input. |
| `Lifetime` | Removes the object after a number of seconds. |
| `PhysicsCompat` | `GetVelocity` and `SetVelocity` that work on Unity 2022 and Unity 6. |
| `Pool` | Drop-in replacement for Instantiate/Destroy that reuses objects. |
| `SaveSystem` | Saves any [Serializable] class as JSON in Application.persistentDataPath. |
| `Singleton` | Base class for managers. |
| `TriggerEvents` | Fires events when something touches this object. |
| `WeightedList` | Random pick with chances, editable in the Inspector. |

### [Camera](Scripts/Camera)

| Script | What it does |
|---|---|
| `CameraMovement` | The original follow camera. Put it on a player with a Rigidbody and assign the camera. |
| `CameraFollow` | Smooth follow camera for 3D and simple 2D games. |
| `CameraFollow2D` | Platformer camera with two zones. |
| `CameraShake` | Put it on the camera, then call CameraShake.Shake(0.4f) from anywhere. |
| `CameraViewpoints` | Moves the camera between fixed views, like a 3D main menu that zooms in on a table or a shelf. |
| `Parallax` | Parallax for every child of this object. |

### [Movement](Scripts/Movement)

| Script | What it does |
|---|---|
| `ConstantMover` | Moves at a constant speed. |
| `DragObject3D` | Pick up physics objects with the mouse or a finger and drag them at a fixed height. |
| `FirstPersonController` | First person walking and looking with a CharacterController. |
| `PlatformerController2D` | 2D platformer movement: run, jump, extra jumps, dash, coyote time and jump buffering. |
| `RaySensor` | A fan of raycasts that tells an AI how much free space there is in each direction. |
| `SlingshotLauncher` | Drag anywhere, release, and the object is launched. |
| `TopDownController` | Top-down or isometric movement on the XZ plane with a Rigidbody. |
| `Wander` | Animals, fish and crowds: walk to a random point near the start, wait, then repeat. |

### [Combat](Scripts/Combat)

| Script | What it does |
|---|---|
| `ChaseEnemy` | Simple 3D enemy that runs at the player and attacks up close. |
| `ComboInput` | Fighting game combos such as "D DR R P". |
| `DamageFeedback` | Makes hits feel good: color flash, wobble, damage number, sound and camera shake. |
| `DamagePopup` | Floating number. |
| `EnemyAI2D` | Side-view enemy: patrols, turns at ledges and walls, chases the player and attacks up close. |
| `Explosion` | Damages and pushes everything in a radius. |
| `Health` | Health for players, enemies, bosses and breakable objects. |
| `IDamageable` | Anything that can be hurt. |
| `MeleeAttack` | Hits everything in a circle in front of the character. |
| `Meter` | Mana, stamina, boost, shield time or radiation: a value that fills or drains over time. |
| `Projectile` | Bullet, arrow or fireball for 2D and 3D. |
| `Weapon` | Gun with fire rate, magazine, reload, spread and pellets. |
| `WeaponSwitcher` | Shows one child object at a time. |

### [Spawning](Scripts/Spawning)

| Script | What it does |
|---|---|
| `WaveScript` | The original wave system with a wave text and slider. Counts enemies by tag. |
| `Spawner` | Spawns random prefabs in an area, faster and faster if you want. |
| `WaveSpawner` | Survival waves in a ring around the player. |

### [Progression](Scripts/Progression)

| Script | What it does |
|---|---|
| `CountdownTimer` | Time limit, move limit, or both. |
| `LevelFinish` | Ends the level: measures the time, saves stars and opens the next level. |
| `LevelList` | The levels of your game in order. |
| `LevelProgress` | Remembers finished levels, stars and best times by scene name, so you can add or reorder levels later without breaking saves. |
| `Pickup` | Coin, gem, medkit, ammo or XP orb. |
| `PlayerExperience` | XP and levels. |
| `ScoreManager` | Score with a saved high score: ScoreManager.Instance.Add(10). |
| `UpgradeTrack` | One upgrade in a shop, such as speed, size or capacity. |
| `Wallet` | Saved currencies: Wallet.Add("Coins", 5). |

### [UI](Scripts/UI)

| Script | What it does |
|---|---|
| `CurrencyLabel` | Shows a Wallet currency and counts up smoothly. |
| `Dialogue` | NPC conversation with typewriter text and choices. |
| `DragSnap` | Puzzle piece for UI: drag it, snap it to a grid, rotate it and mirror it. |
| `FpsCounter` | Shows the average frame rate. |
| `HoldButton` | On-screen button that knows when it is held, unlike the normal UI Button. |
| `LevelButton` | One button in LevelSelect. |
| `LevelSelect` | Builds a level menu with pages from a LevelList. |
| `NumberLabel` | Shows a number from any event: score, wave, level or ammo. |
| `PauseMenu` | Pauses with Escape or the gamepad Start button. |
| `Pulse` | Makes a button, icon or pickup grow and shrink to get attention. |
| `ResponsiveCanvas` | Keeps the whole layout visible on phones and tablets. |
| `SafeArea` | Keeps UI away from notches and rounded corners. |
| `SceneLoader` | Changes scenes from buttons or code, with an optional loading screen. |
| `StatBar` | Health, mana, boost or XP bar. |
| `UIPanel` | Opens and closes a panel with fade, scale or slide. |
| `VirtualJoystick` | On-screen stick for phones. |

### [Audio](Scripts/Audio)

| Script | What it does |
|---|---|
| `AudioManager` | Plays sound effects and music from anywhere: AudioManager.Play(clip). |
| `BeatDetector` | Fires an event on every beat of an AudioSource. |
| `MusicPlaylist` | Plays songs one after another. |
| `VolumeSlider` | Connects a UI Slider to a volume and saves it. |

### [World](Scripts/World)

| Script | What it does |
|---|---|
| `ColorCycle` | Slowly changes the color of a camera background, light, sprite, UI image or mesh. |
| `GridSpawner` | Fills a grid with random prefabs. |
| `PathMesh` | Builds a road, river or track through its child objects. |
| `WaypointArrow` | UI arrow that stays on the target, or at the screen edge pointing to it when it is off screen. |

## Terms

The [GameAssets terms of use](https://github.com/Boreal104/GameAssets/tree/General#terms-of-use) apply.

###### [Click To Return Back To General Branch](https://github.com/Boreal104/GameAssets/tree/General)
