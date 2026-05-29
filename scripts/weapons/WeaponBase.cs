using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Weapons;

public abstract partial class WeaponBase : Node3D
{
    protected WeaponHolder Holder { get; private set; } = null!;
    protected WeaponData Data { get; private set; } = null!;

    public virtual void Configure(WeaponHolder holder, WeaponData data)
    {
        Holder = holder;
        Data = data;
    }
}
