# BridgeShooter / LastOne

Godot 4 .NET bridge shooter prototype for Windows-first development. The game is an Evony-like lane shooter: the hero moves left/right on a bridge, weapon fire is automatic, enemies advance toward the hero, and paired numbered barrel gates apply weapon upgrades/modifiers when activated and crossed.

## Current State

- Engine: Godot 4.6.3 .NET, C# `net9.0`.
- Editor workflow: VS 2022 / VS Code plus portable Godot.
- Tooling: portable Blender 5.1.2 used for Mixamo FBX to glTF/GLB conversion.
- Playable graybox exists for `Level01` through `Level05`.
- Menus exist: Main Menu, Level Select, Settings, HUD, Results, Pause overlay.
- Content is data-driven through `ContentLibrary` and can later be replaced by `.tres` resources.
- Final art is not imported yet. Runtime currently uses placeholder assets and generated meshes.

## Quick Start on a New PC

1. Install .NET 9 SDK.
2. Download Godot 4.6.3 .NET Windows x64 and extract it to `%LOCALAPPDATA%\Godot\Editors\Godot_v4.6.3-stable_mono_win64`.
3. Download Blender 5.1.2 Windows x64 zip and extract it to `%LOCALAPPDATA%\Blender\Editors\blender-5.1.2-windows-x64`.
4. Open this folder in VS Code or VS 2022.
5. Run:

```powershell
dotnet build BridgeShooter.csproj -v:minimal
.\tools\Test-AssetReadiness.ps1
```

6. Open the Godot editor using VS Code task `run: godot editor`, or directly:

```powershell
$godot = Get-ChildItem "$env:LOCALAPPDATA\Godot\Editors\Godot_v4.6.3-stable_mono_win64" -Filter 'Godot*.exe' -Recurse | Select-Object -First 1
& "$($godot.FullName)" --path .
```

## Useful Tasks

VS Code tasks in `.vscode/tasks.json`:

- `build: godot csharp`
- `run: godot editor`
- `run: level01 headless smoke`
- `assets: verify blender`
- `assets: audit readiness`
- `assets: download open placeholders`
- `assets: convert mixamo batch`
- `assets: list recent downloads`

## Asset Pipeline

Final art paths already wired by `AssetCatalog`:

```text
art/game/characters/hero.glb
art/game/characters/enemy_walker.glb
art/game/characters/enemy_shooter.glb
art/game/weapons/pistol.glb
art/game/weapons/smg.glb
art/game/weapons/rifle.glb
art/game/weapons/shotgun.glb
art/game/weapons/minigun.glb
art/game/environment/bridge_kit.glb
```

Mixamo intake paths:

```text
art/vendor/mixamo/Hero/Hero.fbx
art/vendor/mixamo/EnemyWalker/EnemyWalker.fbx
art/vendor/mixamo/EnemyShooter/EnemyShooter.fbx
```

Convert after placing FBXs:

```powershell
.\tools\Convert-MixamoBatch.ps1
```

Audit art readiness:

```powershell
.\tools\Test-AssetReadiness.ps1
```

## Verification

Known-good checks from this PC:

```powershell
dotnet build BridgeShooter.csproj -v:minimal
$godot = Get-ChildItem "$env:LOCALAPPDATA\Godot\Editors\Godot_v4.6.3-stable_mono_win64" -Filter 'Godot*.exe' -Recurse | Select-Object -First 1
& "$($godot.FullName)" --headless --path . --scene res://scenes/Level01.tscn --quit-after 2
```
