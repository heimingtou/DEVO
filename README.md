# UIT Defense (Defend Legend)

Compact tower‑defense prototype built with Unity. Enemies follow spline paths (Curvy) while the player places and upgrades towers, uses boosters, and defends waves. The project contains pooling, VFX, UI popups, and a simple progression/wave system.

## Quick overview
- Genre: Tower Defense
- Core mechanics: Place towers, spawn enemy waves, tower targeting/guns, boosters, building/placement
- Pathing: Uses the Curvy spline asset for enemy routes (see `Assets/Script/Curvy/CurvySplineManager.cs`)
- Language: C# (compiled with Unity scripting runtime)
- Typical workflow: Open project in Unity, press Play to test.

## Requirements
- Unity (recommended: a modern LTS release; ensure the editor version you use supports the installed Package Manager packages)
- Curvy (Curvy asset/plugin) — required at runtime/editor for spline pathing
- TextMeshPro package (used by UI; present in `Library/PackageCache`)

## Getting started
1. Install Unity and open the project with Unity Hub.
2. If prompted, allow Unity to upgrade project files for your editor version.
3. Ensure required packages and assets are installed:
   - Curvy plugin (import via the Asset Store or your package)
   - TextMeshPro (Window → Package Manager → install if missing)
4. Open a gameplay scene (look in `Assets/Scenes` or the top-level `Assets` folder for scene files) and press Play.
5. To edit scripts, open the project C# solution in Visual Studio (right-click a script and select __Open C# Project__ or open the project from Unity's __Preferences__ → __External Tools__).

Notes:
- If Curvy is missing, enemies that rely on `CurvySpline` will fail — import the Curvy package before running the scene.
- If you see compilation errors referencing external assets, confirm those packages are installed and up to date.

## Important project structure (high level)
- `Assets/Script` — main game code
  - `player` — tower and hero player scripts
  - `Enemy` — enemy and container logic
  - `Manager` — game managers (spawn, UI popups, level, save)
  - `Curvy` — spline manager that groups splines by enemy type
  - `Pooling` — object pooling for bullets/VFX
  - `PopupHero` — UI for hero/tower/shop popups
  - `booster` — booster gameplay scripts
  - `bullet` — projectile scripts
  - `DragCamera` — camera drag controls
  - `Sound` — audio management scripts
  - `Tutorial` — tutorial flow and guidance
  - `cursor` — cursor and pointer behavior
- `Assets/Plugins/ToolBuddy/Assets/Curvy` — Curvy integration files (if included)

Key files:
- `Assets/Script/Curvy/CurvySplineManager.cs` — central registry for Curvy splines used by enemy pathing
- `Assets/Script/Manager/spawnEnemyManager.cs` — handles spawning waves/enemies
- `Assets/Script/player/tower*.cs` — tower logic and weapons
- `Assets/Script/Pooling/*` — pooling helpers for bullets and VFX

## How to play (basic)
- Place towers via the building UI (in‑game).
- Start or progress waves via the wave controls (UI).
- Towers automatically target enemies and fire bullets; boosters can be used to affect gameplay.

## Troubleshooting
- Missing Curvy types (compile errors referencing `CurvySpline`): import the Curvy package.
- UI text missing or garbled: install/enable TextMeshPro and reimport TMP assets.
- If scripts changed but the editor shows stale behavior, try: close Unity → delete `Library` folder → reopen project (Unity will reimport; this is slow but resolves many cache issues).

## Development notes
- Follow the existing script organization when adding features.
- Use pooling for frequently spawned objects (see `Pooling` folder).
- Curvy splines are grouped per enemy type — extend `CurvySplineManager` if adding new enemy movement categories.

## Contributing
1. Create a branch from `master`.
2. Follow small, focused commits and provide clear commit messages.
3. Open a pull request describing changes and testing steps.

## License & credits
- This repository does not include an explicit license file. Add a LICENSE if you want to clarify reuse terms.
- Third‑party packages:
  - Curvy (spline asset) — obtained separately (Asset Store / vendor)
  - TextMeshPro — Unity package

## Contact
For questions about the codebase, open an issue in the repository or contact the project maintainer through the repository remote.
