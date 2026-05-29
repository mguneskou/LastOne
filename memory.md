# Project Memory: LastOne / BridgeShooter

## Intent

Build a Windows-first Godot 4 .NET/C# bridge shooter, Evony-like: third-person lane movement, auto-fire weapons, advancing enemies, and paired numbered barrel gates that grant upgrades when shot down and crossed.

## Key Decisions

- Godot 4 .NET instead of MonoGame because no Unity/admin setup was available and the project needs 3D scene/animation/UI/navigation support.
- C# target: `net9.0` through `Godot.NET.Sdk/4.6.3`.
- Primary art direction: high-realism path using Mixamo characters, Megascans/Fab environment, AmbientCG materials, Poly Haven HDRI, realistic weapon models.
- Current repo includes placeholders only; final art paths are pre-wired.
- Character pipeline: Mixamo FBX -> portable Blender -> GLB -> Godot.
- Movement: 3 lanes, smooth left/right lane changes.
- Core mechanic: paired barrel gates in lanes. Bullets reduce countdowns; activated gate applies weapon effect only if player crosses that lane.

## Implemented

- Godot project, C# solution, `.gitignore`, VS Code tasks.
- Portable Godot and Blender workflow scripts.
- Core singletons: `GameManager`, `SceneLoader`, `SaveSystem`, `AudioManager`, `LaneLayout`.
- Player controller, health, weapon holder, auto-fire weapons, raycast projectile damage.
- Enemy AI: walker/shooter variants, health, score rewards, death feedback.
- Paired barrel gate system with countdown labels and weapon modifiers.
- Wave/level system with multi-wave support and built-in level scaling.
- UI: main menu, level select, settings, HUD, pause, results.
- Visual feedback layer: placeholder animation hooks, projectile impacts, gate activation flash, enemy health label/death feedback.
- Asset readiness manifest and audit script.

## Important Files

- `project.godot`
- `BridgeShooter.csproj`
- `scripts/core/AssetCatalog.cs`
- `scripts/data/ContentLibrary.cs`
- `scripts/data/AssetReadiness.cs`
- `scripts/spawning/LevelScene.cs`
- `scripts/spawning/WaveSpawner.cs`
- `tools/Convert-MixamoFbxToGltf.ps1`
- `tools/Convert-MixamoBatch.ps1`
- `tools/Import-MixamoFbx.ps1`
- `tools/Test-AssetReadiness.ps1`
- `data/asset_manifest.json`
- `ATTRIBUTIONS.md`

## Current Asset Status

- Final art imported: `0/9` at last audit.
- Placeholder assets present:
  - Khronos CesiumMan animated humanoid
  - Three.js Soldier animated humanoid
  - Khronos DamagedHelmet PBR model
  - Poly Haven Venice Sunset HDRI

## Next Steps

1. Download Mixamo skinned FBX files for Hero, EnemyWalker, EnemyShooter.
2. Put them under `art/vendor/mixamo/...` or use `tools/Import-MixamoFbx.ps1`.
3. Run `tools/Convert-MixamoBatch.ps1`.
4. Import/convert weapons to `art/game/weapons/*.glb`.
5. Import/assemble realistic bridge environment to `art/game/environment/bridge_kit.glb`.
6. Replace graybox bridge assembly with final environment kit or extend `AssetCatalog`/`LevelScene` to use it.
7. Run build and Godot headless smoke tests.

## Verification Commands

```powershell
dotnet build BridgeShooter.csproj -v:minimal
.\tools\Test-AssetReadiness.ps1
$godot = Get-ChildItem "$env:LOCALAPPDATA\Godot\Editors\Godot_v4.6.3-stable_mono_win64" -Filter 'Godot*.exe' -Recurse | Select-Object -First 1
& "$($godot.FullName)" --headless --path . --scene res://scenes/Level01.tscn --quit-after 2
```
