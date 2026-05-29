using BridgeShooter.Weapons;

namespace BridgeShooter.Enemies;

public partial class EnemyProjectile : Projectile
{
    public override void _Ready()
    {
        base._Ready();
        CollisionLayer = 1u << 3;
        CollisionMask = 1u << 0;
    }
}