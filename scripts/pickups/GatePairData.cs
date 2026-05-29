using Godot;

namespace BridgeShooter.Pickups;

[GlobalClass]
public partial class GatePairData : Resource
{
    [Export]
    public Godot.Collections.Array<BarrelGateData> Gates { get; set; } = new();

    [Export]
    public float MoveSpeed { get; set; } = 5.5f;

    public static GatePairData CreateDefault()
    {
        var data = new GatePairData();
        data.Gates.Add(new BarrelGateData
        {
            LaneIndex = 0,
            EffectType = GateEffectType.UpgradeWeapon,
            Magnitude = 1f,
            StartCountdown = 10,
            Label = "UP",
            ColorTint = new Color(0.1f, 0.55f, 1f)
        });
        data.Gates.Add(new BarrelGateData
        {
            LaneIndex = 2,
            EffectType = GateEffectType.MultiplyProjectiles,
            Magnitude = 2f,
            StartCountdown = 14,
            Label = "x2",
            ColorTint = new Color(1f, 0.65f, 0.08f)
        });
        return data;
    }
}
