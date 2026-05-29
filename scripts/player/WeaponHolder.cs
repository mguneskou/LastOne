using BridgeShooter.Data;
using BridgeShooter.Core;
using BridgeShooter.Pickups;
using BridgeShooter.Weapons;
using Godot;

namespace BridgeShooter.Player;

public partial class WeaponHolder : Node3D
{
    [Signal]
    public delegate void WeaponChangedEventHandler(string weaponName);

    [Signal]
    public delegate void ModifierChangedEventHandler(string description);

    [Export]
    public WeaponData? StartingWeapon { get; set; }

    public WeaponData CurrentWeapon { get; private set; } = null!;
    public Marker3D Muzzle { get; private set; } = null!;
    public int ProjectileMultiplier { get; private set; } = 1;
    public float DamageMultiplier { get; private set; } = 1f;
    public float FireRateMultiplier { get; private set; } = 1f;

    private AutoFireWeapon? _weaponNode;
    private Node3D? _weaponVisual;

    public override void _Ready()
    {
        Muzzle = GetNodeOrNull<Marker3D>("Muzzle") ?? CreateMuzzle();
        Equip(StartingWeapon ?? ContentLibrary.GetStartingWeapon());
    }

    public void Equip(WeaponData weaponData)
    {
        CurrentWeapon = weaponData;
        _weaponNode?.QueueFree();
        _weaponVisual?.QueueFree();

        _weaponVisual = AssetCatalog.CreateWeaponVisual(weaponData.DisplayName, weaponData.Tier);
        _weaponVisual.Position = new Vector3(0.12f, 0.17f, -0.22f);
        AddChild(_weaponVisual);

        _weaponNode = new AutoFireWeapon();
        AddChild(_weaponNode);
        _weaponNode.Configure(this, weaponData);
        EmitSignal(SignalName.WeaponChanged, weaponData.DisplayName);
    }

    public void ApplyGateEffect(GateEffectType effectType, float magnitude, WeaponData? weaponOverride = null)
    {
        var description = string.Empty;
        switch (effectType)
        {
            case GateEffectType.UpgradeWeapon:
                Equip(weaponOverride ?? CurrentWeapon.NextTier ?? ContentLibrary.GetWeaponTier(CurrentWeapon.Tier + 1));
                description = CurrentWeapon.DisplayName;
                break;
            case GateEffectType.MultiplyProjectiles:
                ProjectileMultiplier = Mathf.Max(ProjectileMultiplier, Mathf.RoundToInt(magnitude));
                description = $"x{ProjectileMultiplier} Bullets";
                break;
            case GateEffectType.DoubleDamage:
                DamageMultiplier = Mathf.Max(DamageMultiplier, magnitude);
                description = $"x{DamageMultiplier:0.#} Damage";
                break;
            case GateEffectType.FireRateBoost:
                FireRateMultiplier = Mathf.Max(FireRateMultiplier, magnitude);
                description = $"x{FireRateMultiplier:0.#} Fire Rate";
                break;
        }

        EmitSignal(SignalName.ModifierChanged, description);
        GetTree().CallGroup("hud", "ShowPickupText", description);
    }

    public int GetShotCount() => Mathf.Max(1, CurrentWeapon.ProjectilesPerShot * ProjectileMultiplier);

    public int GetDamage() => Mathf.Max(1, Mathf.RoundToInt(CurrentWeapon.Damage * DamageMultiplier));

    public Transform3D GetMuzzleTransform() => Muzzle.GlobalTransform;

    public void NotifyShotFired()
    {
        (GetParent() as PlayerController)?.NotifyShotFired();
    }

    private Marker3D CreateMuzzle()
    {
        var marker = new Marker3D
        {
            Name = "Muzzle",
            Position = new Vector3(0.35f, 1.25f, -0.85f)
        };
        AddChild(marker);
        return marker;
    }
}
