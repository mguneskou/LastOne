using BridgeShooter.Core;
using BridgeShooter.Visuals;
using Godot;

namespace BridgeShooter.Player;

public partial class PlayerController : CharacterBody3D, IDamageable
{
    [Export]
    public LaneLayout? Layout { get; set; }

    [Export]
    public float LaneChangeSpeed { get; set; } = 10f;

    [Export]
    public float HeadLookYawLimitDegrees { get; set; } = 35f;

    [Export]
    public NodePath? WeaponHolderPath { get; set; }

    public int CurrentLaneIndex { get; private set; } = 1;
    public WeaponHolder? WeaponHolder { get; private set; }
    public PlayerHealth? Health { get; private set; }
    public bool IsAlive => Health?.IsAlive ?? true;

    private float _lookYaw;
    private CharacterVisualController? _visual;

    public override void _Ready()
    {
        Layout ??= LaneLayout.CreateDefault();
        CurrentLaneIndex = Mathf.Clamp(Layout.GetNearestLane(GlobalPosition.X), 0, Layout.LaneCount - 1);
        Health = GetNodeOrNull<PlayerHealth>("PlayerHealth");
        WeaponHolder = ResolveWeaponHolder();
        _visual = GetNodeOrNull<CharacterVisualController>("CharacterVisual");
        GameManager.Instance?.RegisterPlayer(this);
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            var sensitivity = SaveSystem.Current.Settings.MouseSensitivity;
            _lookYaw = Mathf.Clamp(_lookYaw - mouseMotion.Relative.X * 0.05f * sensitivity, -HeadLookYawLimitDegrees, HeadLookYawLimitDegrees);
            RotationDegrees = new Vector3(RotationDegrees.X, _lookYaw * 0.12f, RotationDegrees.Z);
        }

        if (@event.IsActionPressed("pause"))
        {
            GameManager.Instance?.SetPaused(true);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Layout is null || Health?.IsAlive == false)
        {
            return;
        }

        if (Input.IsActionJustPressed("move_left"))
        {
            CurrentLaneIndex = Mathf.Max(0, CurrentLaneIndex - 1);
        }

        if (Input.IsActionJustPressed("move_right"))
        {
            CurrentLaneIndex = Mathf.Min(Layout.LaneCount - 1, CurrentLaneIndex + 1);
        }

        var targetX = Layout.GetLaneX(CurrentLaneIndex);
        var position = GlobalPosition;
        var nextX = Mathf.MoveToward(position.X, targetX, LaneChangeSpeed * (float)delta);
        Velocity = new Vector3((nextX - position.X) / Mathf.Max((float)delta, 0.0001f), 0f, 0f);
        MoveAndSlide();

        _visual?.SetLocomotion(Mathf.Abs(Velocity.X) / Mathf.Max(1f, LaneChangeSpeed));

        position = GlobalPosition;
        position.X = Mathf.Clamp(position.X, Layout.MinX, Layout.MaxX);
        position.Z = Layout.PlayerZ;
        GlobalPosition = position;
    }

    public int GetCurrentLane() => Layout?.GetNearestLane(GlobalPosition.X) ?? CurrentLaneIndex;

    public void TakeDamage(int amount, Node? source = null)
    {
        Health?.TakeDamage(amount, source);
        _visual?.PlayHit();
    }

    public void NotifyShotFired()
    {
        _visual?.PlayShoot();
    }

    private WeaponHolder? ResolveWeaponHolder()
    {
        if (WeaponHolderPath is { IsEmpty: false })
        {
            return GetNodeOrNull<WeaponHolder>(WeaponHolderPath);
        }

        return GetNodeOrNull<WeaponHolder>("WeaponHolder") ?? FindChild("WeaponHolder", true, false) as WeaponHolder;
    }
}
