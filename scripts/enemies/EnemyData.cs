using Godot;

namespace BridgeShooter.Enemies;

[GlobalClass]
public partial class EnemyData : Resource
{
    [Export]
    public PackedScene? Scene { get; set; }

    [Export]
    public int MaxHp { get; set; } = 30;

    [Export]
    public float MoveSpeed { get; set; } = 2.2f;

    [Export]
    public int ContactDamage { get; set; } = 10;

    [Export]
    public bool IsShooter { get; set; }

    [Export]
    public float ShootRange { get; set; } = 14f;

    [Export]
    public float ShootInterval { get; set; } = 1.8f;

    [Export]
    public PackedScene? ProjectileScene { get; set; }

    [Export]
    public int ScoreReward { get; set; } = 100;

    public static EnemyData Walker() => new() { MaxHp = 28, MoveSpeed = 2.35f, ContactDamage = 12, ScoreReward = 100 };

    public static EnemyData Shooter() => new() { MaxHp = 22, MoveSpeed = 1.65f, ContactDamage = 6, IsShooter = true, ScoreReward = 160 };
}
