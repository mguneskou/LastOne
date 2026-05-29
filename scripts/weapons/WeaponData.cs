using Godot;

namespace BridgeShooter.Weapons;

[GlobalClass]
public partial class WeaponData : Resource
{
    [Export]
    public string DisplayName { get; set; } = "Pistol";

    [Export]
    public int Tier { get; set; } = 1;

    [Export]
    public int Damage { get; set; } = 8;

    [Export]
    public float FireRate { get; set; } = 4.5f;

    [Export]
    public float ProjectileSpeed { get; set; } = 36f;

    [Export]
    public float SpreadDegrees { get; set; } = 4f;

    [Export]
    public int ProjectilesPerShot { get; set; } = 1;

    [Export]
    public PackedScene? ProjectileScene { get; set; }

    [Export]
    public PackedScene? MuzzleVfx { get; set; }

    [Export]
    public AudioStream? FireSfx { get; set; }

    [Export]
    public Texture2D? Icon { get; set; }

    [Export]
    public WeaponData? NextTier { get; set; }

    public static WeaponData CreateDefaultTier(int tier)
    {
        var clampedTier = Mathf.Clamp(tier, 1, 5);
        return clampedTier switch
        {
            1 => new WeaponData { DisplayName = "Pistol", Tier = 1, Damage = 8, FireRate = 4.5f, SpreadDegrees = 2.5f },
            2 => new WeaponData { DisplayName = "SMG", Tier = 2, Damage = 7, FireRate = 9f, SpreadDegrees = 5f },
            3 => new WeaponData { DisplayName = "Rifle", Tier = 3, Damage = 14, FireRate = 7f, SpreadDegrees = 2f },
            4 => new WeaponData { DisplayName = "Shotgun", Tier = 4, Damage = 9, FireRate = 2.4f, SpreadDegrees = 16f, ProjectilesPerShot = 5 },
            _ => new WeaponData { DisplayName = "Minigun", Tier = 5, Damage = 10, FireRate = 14f, SpreadDegrees = 8f, ProjectilesPerShot = 2 }
        };
    }
}
