using Godot;

namespace BridgeShooter.Player;

public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(int amount, Node? source = null);
}
