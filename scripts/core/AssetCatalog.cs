using Godot;
using BridgeShooter.Visuals;

namespace BridgeShooter.Core;

public static class AssetCatalog
{
    public const string HeroPath = "res://art/game/characters/hero.glb";
    public const string WalkerEnemyPath = "res://art/game/characters/enemy_walker.glb";
    public const string ShooterEnemyPath = "res://art/game/characters/enemy_shooter.glb";
    public const string PistolPath = "res://art/game/weapons/pistol.glb";
    public const string SmgPath = "res://art/game/weapons/smg.glb";
    public const string RiflePath = "res://art/game/weapons/rifle.glb";
    public const string ShotgunPath = "res://art/game/weapons/shotgun.glb";
    public const string MinigunPath = "res://art/game/weapons/minigun.glb";
    public const string CesiumManPath = "res://art/vendor/khronos/CesiumMan/CesiumMan.glb";
    public const string ThreeJsSoldierPath = "res://art/vendor/threejs/Soldier/Soldier.glb";
    public const string DamagedHelmetPath = "res://art/vendor/khronos/DamagedHelmet/DamagedHelmet.glb";
    public const string VeniceSunsetHdrPath = "res://art/vendor/polyhaven/hdris/venice_sunset_1k.hdr";

    public static Node3D CreateHeroVisual(string name, Color fallbackColor)
    {
        return CreateHumanoidVisual(name, fallbackColor, false, HeroPath);
    }

    public static Node3D CreateEnemyVisual(string name, Color fallbackColor, bool shooter)
    {
        return CreateHumanoidVisual(name, fallbackColor, false, shooter ? ShooterEnemyPath : WalkerEnemyPath, ThreeJsSoldierPath);
    }

    public static Node3D CreateHumanoidVisual(string name, Color fallbackColor, bool faceTowardNegativeZ = true)
    {
        return CreateHumanoidVisual(name, fallbackColor, faceTowardNegativeZ, Array.Empty<string?>());
    }

    public static Node3D CreateHumanoidVisual(string name, Color fallbackColor, bool faceTowardNegativeZ, params string?[] preferredPaths)
    {
        var wrapper = new CharacterVisualController { Name = name };
        var paths = preferredPaths.Concat(new string?[] { CesiumManPath }).ToArray();
        var imported = TryInstantiateFirstScene(paths);
        if (imported is not null)
        {
            imported.Name = "ImportedHumanoid";
            imported.Scale = Vector3.One * 0.95f;
            imported.Position = new Vector3(0f, -0.85f, 0f);
            imported.RotationDegrees = new Vector3(0f, faceTowardNegativeZ ? 180f : 0f, 0f);
            wrapper.AddChild(imported);
            return wrapper;
        }

        var mesh = new MeshInstance3D
        {
            Name = "FallbackCapsule",
            Mesh = new CapsuleMesh { Radius = 0.42f, Height = 1.75f }
        };
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D
        {
            AlbedoColor = fallbackColor,
            Roughness = 0.54f,
            Metallic = 0.08f
        });
        wrapper.AddChild(mesh);
        return wrapper;
    }

    public static Node3D CreateWeaponVisual(string weaponName, int tier)
    {
        var preferredPath = tier switch
        {
            1 => PistolPath,
            2 => SmgPath,
            3 => RiflePath,
            4 => ShotgunPath,
            _ => MinigunPath
        };

        var imported = TryInstantiateScene(preferredPath);
        if (imported is not null)
        {
            imported.Name = "WeaponVisual";
            imported.Scale = Vector3.One * 0.28f;
            imported.RotationDegrees = new Vector3(0f, 180f, 0f);
            return imported;
        }

        var length = tier >= 4 ? 1.05f : 0.72f;
        var barrel = new MeshInstance3D
        {
            Name = "WeaponVisual",
            Mesh = new BoxMesh { Size = new Vector3(0.18f, 0.16f, length) },
            Position = new Vector3(0.08f, 0.02f, 0.05f)
        };
        barrel.SetSurfaceOverrideMaterial(0, new StandardMaterial3D
        {
            AlbedoColor = tier >= 3 ? new Color(0.08f, 0.085f, 0.09f) : new Color(0.15f, 0.14f, 0.13f),
            Metallic = 0.65f,
            Roughness = 0.35f
        });
        return barrel;
    }

    public static Node3D CreatePbrProp(string name, Color fallbackColor)
    {
        var imported = TryInstantiateScene(DamagedHelmetPath);
        if (imported is not null)
        {
            imported.Name = name;
            imported.Scale = Vector3.One * 1.35f;
            return imported;
        }

        var mesh = new MeshInstance3D
        {
            Name = name,
            Mesh = new BoxMesh { Size = new Vector3(1f, 0.75f, 1f) }
        };
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = fallbackColor, Roughness = 0.72f });
        return mesh;
    }

    public static Sky? TryCreateHdrSky()
    {
        if (!ResourceLoader.Exists(VeniceSunsetHdrPath))
        {
            return null;
        }

        var panorama = GD.Load<Texture2D>(VeniceSunsetHdrPath);
        if (panorama is null)
        {
            return null;
        }

        return new Sky
        {
            SkyMaterial = new PanoramaSkyMaterial { Panorama = panorama }
        };
    }

    private static Node3D? TryInstantiateScene(string path)
    {
        if (!ResourceLoader.Exists(path))
        {
            return null;
        }

        var scene = GD.Load<PackedScene>(path);
        var node = scene?.Instantiate();
        return node as Node3D;
    }

    private static Node3D? TryInstantiateFirstScene(params string?[] paths)
    {
        foreach (var path in paths)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                continue;
            }

            var node = TryInstantiateScene(path);
            if (node is not null)
            {
                return node;
            }
        }

        return null;
    }
}