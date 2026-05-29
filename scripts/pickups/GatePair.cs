using BridgeShooter.Core;
using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Pickups;

public partial class GatePair : Node3D
{
    private readonly List<BarrelGate> _gates = new();
    private LaneLayout _layout = LaneLayout.CreateDefault();
    private GatePairData _data = GatePairData.CreateDefault();
    private PlayerController? _player;
    private bool _resolved;

    public void Initialize(LaneLayout layout, GatePairData data, PlayerController player)
    {
        _layout = layout;
        _data = data;
        _player = player;
        GlobalPosition = new Vector3(0f, 0.95f, layout.GateSpawnZ);
        BuildGates();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_resolved)
        {
            return;
        }

        GlobalPosition += new Vector3(0f, 0f, -_data.MoveSpeed * (float)delta);
        if (GlobalPosition.Z <= _layout.PlayerZ + 0.45f)
        {
            ResolveCrossing();
        }
        else if (GlobalPosition.Z < _layout.PlayerZ - 5f)
        {
            QueueFree();
        }
    }

    private void BuildGates()
    {
        foreach (var gate in _gates)
        {
            gate.QueueFree();
        }

        _gates.Clear();
        var sourceGates = _data.Gates.Count > 0 ? _data.Gates : GatePairData.CreateDefault().Gates;
        foreach (var gateData in sourceGates)
        {
            var lane = Mathf.Clamp(gateData.LaneIndex, 0, _layout.LaneCount - 1);
            var gate = new BarrelGate
            {
                Name = $"Gate_Lane{lane}",
                Position = new Vector3(_layout.GetLaneX(lane), 0f, 0f),
                CollisionLayer = 1u << 4,
                CollisionMask = 1u << 1
            };
            AddChild(gate);
            gate.Initialize(gateData);
            _gates.Add(gate);
        }
    }

    private void ResolveCrossing()
    {
        _resolved = true;
        if (_player?.WeaponHolder is not null)
        {
            var playerLane = _player.GetCurrentLane();
            var selectedGate = _gates.FirstOrDefault(g => g.Data.LaneIndex == playerLane);
            selectedGate?.ApplyTo(_player.WeaponHolder);
        }

        QueueFree();
    }
}
