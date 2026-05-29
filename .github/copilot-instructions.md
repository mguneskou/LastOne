# Copilot Instructions for LastOne

This repository is a Godot 4 .NET/C# Windows-first bridge shooter prototype.

## Project Shape

- Engine: Godot 4.6.3 .NET.
- Language/runtime: C# targeting `net9.0` via `Godot.NET.Sdk/4.6.3`.
- Main scene: `res://scenes/MainMenu.tscn`.
- Core gameplay scene generator: `scripts/spawning/LevelScene.cs`.
- Use Godot APIs and partial classes; do not convert to Unity/MonoGame.

## Gameplay Intent

- Third-person bridge shooter inspired by Evony-style ads.
- Player moves left/right across 3 lanes; forward position is fixed.
- Weapon auto-fires toward positive Z.
- Enemies approach from positive Z.
- Paired barrel gates move toward the player; shooting reduces countdown labels; activated gates apply weapon upgrades/modifiers only when crossed in that lane.

## Current Architecture

- `scripts/core/`: autoloads and infrastructure.
- `scripts/player/`: player controller, health, weapon holder.
- `scripts/weapons/`: weapon data, auto-fire, projectiles.
- `scripts/pickups/`: barrel gate and gate pair system.
- `scripts/enemies/`: walker/shooter enemy AI.
- `scripts/spawning/`: level scene generation and wave spawning.
- `scripts/ui/`: menu/HUD/settings/results UI.
- `scripts/data/ContentLibrary.cs`: built-in content and future `.tres` resource override point.
- `scripts/core/AssetCatalog.cs`: final art path preference and placeholder fallbacks.

## Asset Pipeline

Final runtime art paths:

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

Mixamo FBX intake paths:

```text
art/vendor/mixamo/Hero/Hero.fbx
art/vendor/mixamo/EnemyWalker/EnemyWalker.fbx
art/vendor/mixamo/EnemyShooter/EnemyShooter.fbx
```

Conversion:

```powershell
.\tools\Convert-MixamoBatch.ps1
```

Asset audit:

```powershell
.\tools\Test-AssetReadiness.ps1
```

## Coding Guidance

- Keep gameplay code content-driven. Prefer adding data to `ContentLibrary` or `.tres` resources rather than scattering constants.
- Preserve placeholder fallbacks so the project remains runnable before final art import.
- Avoid hard dependencies on account-gated assets.
- Keep Godot generated/cache folders out of git (`.godot/`, `.mono/`, `bin/`, `obj/`).
- Build after changes with `dotnet build BridgeShooter.csproj -v:minimal`.

## Known Current State

- Final art imported: none at last audit (`0/9`).
- Placeholders are present and playable.
- Blender/Godot are expected as portable installs under `%LOCALAPPDATA%` on Windows.