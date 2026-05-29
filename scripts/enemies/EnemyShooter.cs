using Godot;

namespace BridgeShooter.Enemies;

public partial class EnemyShooter : Node
{
    [Export]
    public float ShootInterval { get; set; } = 1.8f;

    [Export]
    public float Range { get; set; } = 14f;
}
