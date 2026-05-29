using BridgeShooter.Core;
using BridgeShooter.Player;
using BridgeShooter.Visuals;
using Godot;

namespace BridgeShooter.Enemies;

public partial class EnemyAI : CharacterBody3D, IDamageable
{
    [Signal]
    public delegate void DiedEventHandler();

    public EnemyData Data { get; private set; } = EnemyData.Walker();
    public bool IsAlive => _hp > 0;

    private PlayerController? _player;
    private int _hp;
    private int _maxHp;
    private float _attackCooldown;
    private float _shootCooldown;
    private CharacterVisualController? _visual;
    private Label3D? _healthLabel;

    public override void _Ready()
    {
        AddToGroup("enemies");
        _hp = Data.MaxHp;
        _maxHp = Data.MaxHp;
        EnsureDebugGeometry();
        UpdateHealthLabel();
    }

    public void Initialize(EnemyData data, PlayerController player)
    {
        Data = data;
        _player = player;
        _hp = data.MaxHp;
        _maxHp = data.MaxHp;
        EnsureDebugGeometry();
        UpdateHealthLabel();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsAlive || _player is null || !_player.IsAlive)
        {
            return;
        }

        _attackCooldown -= (float)delta;
        _shootCooldown -= (float)delta;

        var toPlayer = _player.GlobalPosition - GlobalPosition;
        var distance = toPlayer.Length();

        if (Data.IsShooter && distance <= Data.ShootRange)
        {
            Velocity = Vector3.Zero;
            _visual?.SetLocomotion(0f);
            if (_shootCooldown <= 0f)
            {
                _visual?.PlayShoot();
                FireAtPlayer(toPlayer.Normalized());
                _shootCooldown = Data.ShootInterval;
            }
        }
        else if (distance > 1.25f)
        {
            var direction = new Vector3(toPlayer.X * 0.4f, 0f, toPlayer.Z).Normalized();
            Velocity = direction * Data.MoveSpeed;
            MoveAndSlide();
            _visual?.SetLocomotion(Velocity.Length() / Mathf.Max(0.1f, Data.MoveSpeed));
            LookAt(new Vector3(_player.GlobalPosition.X, GlobalPosition.Y, _player.GlobalPosition.Z), Vector3.Up);
        }
        else if (_attackCooldown <= 0f)
        {
            _player.TakeDamage(Data.ContactDamage, this);
            _attackCooldown = 0.9f;
        }
    }

    public void TakeDamage(int amount, Node? source = null)
    {
        if (!IsAlive)
        {
            return;
        }

        _hp = Mathf.Max(0, _hp - amount);
        _visual?.PlayHit();
        UpdateHealthLabel();
        if (_hp == 0)
        {
            GameManager.Instance?.AddScore(Data.ScoreReward);
            EmitSignal(SignalName.Died);
            DieWithFeedback();
        }
    }

    private void DieWithFeedback()
    {
        _visual?.PlayDeath();
        FeedbackFactory.SpawnFlash(this, GlobalPosition + Vector3.Up * 0.8f, new Color(1f, 0.22f, 0.12f), 0.36f, 0.22, $"+{Data.ScoreReward}");
        CollisionLayer = 0;
        CollisionMask = 0;
        SetPhysicsProcess(false);
        var timer = GetTree().CreateTimer(0.45);
        timer.Timeout += QueueFree;
    }

    private void FireAtPlayer(Vector3 direction)
    {
        var projectile = Data.ProjectileScene?.Instantiate<EnemyProjectile>() ?? new EnemyProjectile();
        (GetTree().CurrentScene ?? GetTree().Root).AddChild(projectile);
        projectile.GlobalPosition = GlobalPosition + Vector3.Up * 1.15f;
        projectile.Initialize(direction, 17f, 8, this);
    }

    private void EnsureDebugGeometry()
    {
        if (GetNodeOrNull<CollisionShape3D>("CollisionShape3D") is null)
        {
            AddChild(new CollisionShape3D
            {
                Name = "CollisionShape3D",
                Shape = new CapsuleShape3D { Radius = 0.45f, Height = 1.6f }
            });
        }

        if (GetNodeOrNull<Node3D>("CharacterVisual") is null)
        {
            var tint = Data.IsShooter ? new Color(0.4f, 0.15f, 0.85f) : new Color(0.75f, 0.12f, 0.08f);
            var visual = AssetCatalog.CreateEnemyVisual("CharacterVisual", tint, Data.IsShooter);
            visual.Scale *= Data.IsShooter ? 0.9f : 0.98f;
            AddChild(visual);
        }

        _visual = GetNodeOrNull<CharacterVisualController>("CharacterVisual");

        _healthLabel = GetNodeOrNull<Label3D>("HealthLabel");
        if (_healthLabel is null)
        {
            _healthLabel = new Label3D
            {
                Name = "HealthLabel",
                Position = new Vector3(0f, 1.55f, 0f),
                FontSize = 28,
                Modulate = Colors.White,
                OutlineSize = 4,
                OutlineModulate = Colors.Black
            };
            AddChild(_healthLabel);
        }
    }

    private void UpdateHealthLabel()
    {
        if (_healthLabel is null)
        {
            return;
        }

        _healthLabel.Text = $"{_hp}/{Mathf.Max(1, _maxHp)}";
        _healthLabel.Modulate = _hp <= _maxHp * 0.35f ? new Color(1f, 0.35f, 0.22f) : Colors.White;
    }
}
