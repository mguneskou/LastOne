using Godot;

namespace BridgeShooter.Pickups;

[GlobalClass]
public partial class BarrelGateData : Resource
{
    [Export]
    public GateEffectType EffectType { get; set; } = GateEffectType.UpgradeWeapon;

    [Export]
    public float Magnitude { get; set; } = 1f;

    [Export]
    public int StartCountdown { get; set; } = 12;

    [Export]
    public int LaneIndex { get; set; }

    [Export]
    public string Label { get; set; } = "UP";

    [Export]
    public Color ColorTint { get; set; } = new(0.95f, 0.24f, 0.16f);

    public string Describe()
    {
        return EffectType switch
        {
            GateEffectType.UpgradeWeapon => Label == "UP" ? "Weapon Up" : Label,
            GateEffectType.MultiplyProjectiles => $"x{Mathf.RoundToInt(Magnitude)} Bullets",
            GateEffectType.DoubleDamage => $"x{Magnitude:0.#} Damage",
            GateEffectType.FireRateBoost => $"x{Magnitude:0.#} Fire Rate",
            _ => Label
        };
    }
}
