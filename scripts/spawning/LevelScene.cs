using BridgeShooter.Core;
using BridgeShooter.Data;
using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Spawning;

public partial class LevelScene : Node3D
{
    [Export]
    public int LevelIndex { get; set; } = 1;

    private readonly LaneLayout _layout = LaneLayout.CreateDefault();

    public override void _Ready()
    {
        GameManager.Instance?.SetState(GameState.Playing);
        CreateLighting();
        CreateBridge();
        var player = CreatePlayer();
        CreateHud();
        CreateSpawner(player);
    }

    private PlayerController CreatePlayer()
    {
        var player = new PlayerController
        {
            Name = "Player",
            Layout = _layout,
            Position = new Vector3(_layout.GetLaneX(1), 0.95f, _layout.PlayerZ)
        };

        player.AddChild(new CollisionShape3D
        {
            Name = "CollisionShape3D",
            Shape = new CapsuleShape3D { Radius = 0.42f, Height = 1.75f }
        });

        player.AddChild(AssetCatalog.CreateHeroVisual("CharacterVisual", new Color(0.12f, 0.36f, 0.86f)));

        player.AddChild(new PlayerHealth { Name = "PlayerHealth" });
        var holder = new WeaponHolder { Name = "WeaponHolder", Position = new Vector3(0.25f, 0.55f, -0.15f) };
        holder.AddChild(new Marker3D { Name = "Muzzle", Position = new Vector3(0.28f, 0.28f, -0.7f) });
        player.AddChild(holder);

        var springArm = new SpringArm3D { Name = "SpringArm3D", SpringLength = 7.5f, Position = new Vector3(0f, 2.4f, -5.2f), RotationDegrees = new Vector3(-10f, 180f, 0f) };
        springArm.AddChild(new Camera3D { Name = "Camera3D", Current = true, Fov = 58f, Position = new Vector3(0.65f, 0f, 0f) });
        player.AddChild(springArm);

        AddChild(player);
        return player;
    }

    private void CreateSpawner(PlayerController player)
    {
        var levelData = ContentLibrary.GetLevel(LevelIndex);
        var spawner = new WaveSpawner { Name = "WaveSpawner" };
        AddChild(spawner);
        spawner.Initialize(_layout, player, levelData);
    }

    private void CreateHud()
    {
        var hud = new BridgeShooter.Ui.HUD { Name = "HUD" };
        AddChild(hud);
    }

    private void CreateLighting()
    {
        AddChild(new DirectionalLight3D
        {
            Name = "Sun",
            LightEnergy = 2.2f,
            ShadowEnabled = true,
            RotationDegrees = new Vector3(-58f, -28f, 0f)
        });

        var environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.05f, 0.07f, 0.09f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.34f, 0.39f, 0.45f),
            AmbientLightEnergy = 0.65f,
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            GlowEnabled = true,
            GlowIntensity = 0.18f,
            SsaoEnabled = true,
            SsilEnabled = true,
            VolumetricFogEnabled = true,
            VolumetricFogDensity = 0.018f
        };

        var sky = AssetCatalog.TryCreateHdrSky();
        if (sky is not null)
        {
            environment.BackgroundMode = Godot.Environment.BGMode.Sky;
            environment.Sky = sky;
        }

        AddChild(new WorldEnvironment
        {
            Name = "WorldEnvironment",
            Environment = environment
        });
    }

    private void CreateBridge()
    {
        var bridgeMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.28f, 0.25f, 0.22f),
            Roughness = 0.82f
        };

        var deck = new MeshInstance3D
        {
            Name = "BridgeDeck",
            Mesh = new BoxMesh { Size = new Vector3(9.5f, 0.35f, 46f) },
            Position = new Vector3(0f, -0.2f, 17f)
        };
        deck.SetSurfaceOverrideMaterial(0, bridgeMaterial);
        AddChild(deck);

        for (var lane = 0; lane < _layout.LaneCount; lane++)
        {
            var marker = new MeshInstance3D
            {
                Name = $"LaneMarker{lane}",
                Mesh = new BoxMesh { Size = new Vector3(0.07f, 0.04f, 46f) },
                Position = new Vector3(_layout.GetLaneX(lane), 0.02f, 17f)
            };
            marker.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = new Color(0.95f, 0.85f, 0.5f), EmissionEnabled = true, Emission = new Color(0.25f, 0.18f, 0.04f) });
            AddChild(marker);
        }

        var railMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.16f, 0.13f, 0.11f), Roughness = 0.76f };
        foreach (var x in new[] { -5.15f, 5.15f })
        {
            var rail = new MeshInstance3D
            {
                Name = x < 0 ? "LeftRail" : "RightRail",
                Mesh = new BoxMesh { Size = new Vector3(0.3f, 1.2f, 46f) },
                Position = new Vector3(x, 0.55f, 17f)
            };
            rail.SetSurfaceOverrideMaterial(0, railMaterial);
            AddChild(rail);
        }

        CreateAtmosphereGeometry();
        CreateBridgeProps();
    }

    private void CreateAtmosphereGeometry()
    {
        var waterMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.02f, 0.15f, 0.19f, 0.82f),
            Roughness = 0.22f,
            Metallic = 0f
        };
        var water = new MeshInstance3D
        {
            Name = "WaterPlane",
            Mesh = new PlaneMesh { Size = new Vector2(80f, 80f) },
            Position = new Vector3(0f, -2.2f, 19f)
        };
        water.SetSurfaceOverrideMaterial(0, waterMaterial);
        AddChild(water);

        var cliffMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.18f, 0.16f, 0.14f), Roughness = 0.9f };
        foreach (var x in new[] { -13f, 13f })
        {
            var cliff = new MeshInstance3D
            {
                Name = x < 0 ? "LeftCliff" : "RightCliff",
                Mesh = new BoxMesh { Size = new Vector3(8f, 6f, 54f) },
                Position = new Vector3(x, -2.85f, 18f)
            };
            cliff.SetSurfaceOverrideMaterial(0, cliffMaterial);
            AddChild(cliff);
        }
    }

    private void CreateBridgeProps()
    {
        var random = new RandomNumberGenerator();
        random.Seed = (ulong)(LevelIndex * 7919);
        for (var i = 0; i < 9; i++)
        {
            var side = i % 2 == 0 ? -1f : 1f;
            var prop = AssetCatalog.CreatePbrProp($"BridgeDebris{i}", new Color(0.24f, 0.21f, 0.17f));
            prop.Position = new Vector3(side * random.RandfRange(3.7f, 4.55f), 0.25f, random.RandfRange(4f, 34f));
            prop.RotationDegrees = new Vector3(0f, random.RandfRange(0f, 360f), 0f);
            prop.Scale *= random.RandfRange(0.35f, 0.75f);
            AddChild(prop);
        }

        var farGateMaterial = new StandardMaterial3D { AlbedoColor = new Color(0.2f, 0.17f, 0.13f), Roughness = 0.8f };
        var farGate = new MeshInstance3D
        {
            Name = "FarGate",
            Mesh = new BoxMesh { Size = new Vector3(7.5f, 5f, 0.8f) },
            Position = new Vector3(0f, 2.3f, 39.5f)
        };
        farGate.SetSurfaceOverrideMaterial(0, farGateMaterial);
        AddChild(farGate);
    }
}
