using BridgeShooter.Player;
using BridgeShooter.Visuals;
using Godot;

namespace BridgeShooter.Pickups;

public partial class BarrelGate : CharacterBody3D, IDamageable
{
    public BarrelGateData Data { get; private set; } = new();
    public int Countdown { get; private set; }
    public bool Activated { get; private set; }
    public bool IsAlive => !Activated && Countdown > 0;

    private Label3D? _label;
    private StandardMaterial3D? _material;

    public override void _Ready()
    {
        EnsureDebugGeometry();
        RefreshVisuals();
    }

    public void Initialize(BarrelGateData data)
    {
        Data = data;
        Countdown = Mathf.Max(1, data.StartCountdown);
        Activated = false;
        RefreshVisuals();
    }

    public void TakeDamage(int amount, Node? source = null)
    {
        OnBulletHit(amount);
    }

    public void OnBulletHit(int damage)
    {
        if (Activated || damage <= 0)
        {
            return;
        }

        Countdown = Mathf.Max(0, Countdown - damage);
        FeedbackFactory.SpawnFlash(this, GlobalPosition + Vector3.Up * 1.05f, Data.ColorTint, 0.12f, 0.08, $"-{damage}");
        if (Countdown == 0)
        {
            Activated = true;
            FeedbackFactory.SpawnFlash(this, GlobalPosition + Vector3.Up * 0.85f, new Color(0.15f, 1f, 0.35f), 0.65f, 0.28, Data.Describe());
        }

        RefreshVisuals();
    }

    public void ApplyTo(WeaponHolder holder)
    {
        if (Activated)
        {
            holder.ApplyGateEffect(Data.EffectType, Data.Magnitude);
        }
    }

    private void EnsureDebugGeometry()
    {
        if (GetNodeOrNull<CollisionShape3D>("CollisionShape3D") is null)
        {
            AddChild(new CollisionShape3D
            {
                Name = "CollisionShape3D",
                Shape = new BoxShape3D { Size = new Vector3(1.35f, 1.8f, 0.35f) }
            });
        }

        if (GetNodeOrNull<MeshInstance3D>("MeshInstance3D") is null)
        {
            _material = new StandardMaterial3D { Roughness = 0.62f, Metallic = 0.15f };
            var mesh = new MeshInstance3D
            {
                Name = "MeshInstance3D",
                Mesh = new BoxMesh { Size = new Vector3(1.35f, 1.8f, 0.35f) }
            };
            mesh.SetSurfaceOverrideMaterial(0, _material);
            AddChild(mesh);
        }

        _label = GetNodeOrNull<Label3D>("CountdownLabel");
        if (_label is null)
        {
            _label = new Label3D
            {
                Name = "CountdownLabel",
                Position = new Vector3(0f, 1.35f, -0.24f),
                FontSize = 72,
                Modulate = Colors.White,
                OutlineSize = 8,
                OutlineModulate = Colors.Black
            };
            AddChild(_label);
        }
    }

    private void RefreshVisuals()
    {
        _label ??= GetNodeOrNull<Label3D>("CountdownLabel");
        if (_label is not null)
        {
            _label.Text = Activated ? Data.Describe() : Countdown.ToString();
        }

        _material ??= GetNodeOrNull<MeshInstance3D>("MeshInstance3D")?.GetSurfaceOverrideMaterial(0) as StandardMaterial3D;
        if (_material is not null)
        {
            _material.AlbedoColor = Activated ? new Color(0.1f, 0.95f, 0.35f) : Data.ColorTint;
            _material.EmissionEnabled = Activated;
            _material.Emission = Activated ? new Color(0.1f, 0.95f, 0.35f) : Colors.Black;
        }
    }
}
