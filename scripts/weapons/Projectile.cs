using BridgeShooter.Player;
using BridgeShooter.Visuals;
using Godot;

namespace BridgeShooter.Weapons;

public partial class Projectile : Area3D
{
    [Export]
    public float LifeSeconds { get; set; } = 2.2f;

    private Vector3 _direction = Vector3.Forward;
    private float _speed = 36f;
    private int _damage = 1;
    private Node? _source;
    private float _age;

    public override void _Ready()
    {
        CollisionLayer = 1u << 1;
        CollisionMask = (1u << 2) | (1u << 4) | (1u << 5);
        EnsureDebugGeometry();
    }

    public void Initialize(Vector3 direction, float speed, int damage, Node? source)
    {
        _direction = direction.Normalized();
        _speed = speed;
        _damage = Mathf.Max(1, damage);
        _source = source;
        _age = 0f;
    }

    public override void _PhysicsProcess(double delta)
    {
        _age += (float)delta;
        if (_age >= LifeSeconds)
        {
            QueueFree();
            return;
        }

        var from = GlobalPosition;
        var to = from + _direction * _speed * (float)delta;
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.CollisionMask = CollisionMask;
        query.CollideWithAreas = true;
        query.CollideWithBodies = true;

        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count > 0)
        {
            var collider = hit["collider"].AsGodotObject() as Node;
            var hitPosition = hit.TryGetValue("position", out var value) ? value.AsVector3() : to;
            FeedbackFactory.SpawnFlash(this, hitPosition, Colors.Yellow, 0.14f, 0.1);
            ApplyDamage(collider);
            QueueFree();
            return;
        }

        GlobalPosition = to;
    }

    private void ApplyDamage(Node? node)
    {
        var current = node;
        while (current is not null)
        {
            if (current != _source && current is IDamageable damageable && damageable.IsAlive)
            {
                damageable.TakeDamage(_damage, _source);
                return;
            }

            current = current.GetParent();
        }
    }

    private void EnsureDebugGeometry()
    {
        if (GetNodeOrNull<CollisionShape3D>("CollisionShape3D") is null)
        {
            AddChild(new CollisionShape3D
            {
                Name = "CollisionShape3D",
                Shape = new SphereShape3D { Radius = 0.08f }
            });
        }

        if (GetNodeOrNull<MeshInstance3D>("MeshInstance3D") is null)
        {
            var mesh = new MeshInstance3D
            {
                Name = "MeshInstance3D",
                Mesh = new SphereMesh { Radius = 0.07f, Height = 0.14f }
            };
            mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = Colors.Yellow, EmissionEnabled = true, Emission = Colors.Orange });
            AddChild(mesh);
        }
    }
}