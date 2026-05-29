using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Player;

public partial class PlayerHealth : Node, IDamageable
{
    [Signal]
    public delegate void HealthChangedEventHandler(int current, int max);

    [Export]
    public int MaxHealth { get; set; } = 100;

    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
        EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);
    }

    public void TakeDamage(int amount, Node? source = null)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);

        if (CurrentHealth == 0)
        {
            GameManager.Instance?.OnPlayerDied();
        }
    }
}
