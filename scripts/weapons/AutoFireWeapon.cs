using BridgeShooter.Core;
using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Weapons;

public partial class AutoFireWeapon : WeaponBase
{
    private float _cooldown;

    public override void _Process(double delta)
    {
        if (Holder is null || Data is null || GameManager.Instance?.State != GameState.Playing)
        {
            return;
        }

        _cooldown -= (float)delta;
        if (_cooldown > 0f)
        {
            return;
        }

        Fire();
        _cooldown = 1f / Mathf.Max(0.01f, Data.FireRate * Holder.FireRateMultiplier);
    }

    private void Fire()
    {
        var shotCount = Holder.GetShotCount();
        var muzzle = Holder.GetMuzzleTransform();
        var baseDirection = muzzle.Basis.Z.Normalized();
        var totalSpread = Data.SpreadDegrees;
        var sceneRoot = GetTree().CurrentScene ?? GetTree().Root;

        for (var i = 0; i < shotCount; i++)
        {
            var spreadFactor = shotCount == 1 ? 0f : (i / (float)(shotCount - 1) - 0.5f);
            var yaw = Mathf.DegToRad(spreadFactor * totalSpread);
            var direction = baseDirection.Rotated(Vector3.Up, yaw).Normalized();
            var projectile = Data.ProjectileScene?.Instantiate<Projectile>() ?? new Projectile();
            sceneRoot.AddChild(projectile);
            projectile.GlobalPosition = muzzle.Origin;
            projectile.Initialize(direction, Data.ProjectileSpeed, Holder.GetDamage(), Holder);
        }

        if (Data.MuzzleVfx is not null)
        {
            var vfx = Data.MuzzleVfx.Instantiate<Node3D>();
            sceneRoot.AddChild(vfx);
            vfx.GlobalTransform = muzzle;
        }

        Holder.NotifyShotFired();
        AudioManager.Instance?.PlaySfx(Data.FireSfx, muzzle.Origin);
    }
}
