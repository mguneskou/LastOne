using Godot;

namespace BridgeShooter.Spawning;

[GlobalClass]
public partial class Wave : Resource
{
    [Export]
    public int WalkerCount { get; set; } = 8;

    [Export]
    public int ShooterCount { get; set; } = 1;

    [Export]
    public int GatePairCount { get; set; } = 3;

    [Export]
    public float EnemySpawnInterval { get; set; } = 1.15f;

    [Export]
    public float GateSpawnInterval { get; set; } = 4.2f;
}
