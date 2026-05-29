using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Enemies;

public partial class EnemyHealth : Node, IDamageable
{
    [Export]
    public int MaxHealth { get; set; } = 30;

    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount, Node? source = null)
    {
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        if (CurrentHealth == 0)
        {
            GetParent()?.QueueFree();
        }
    }
}
