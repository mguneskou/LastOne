using BridgeShooter.Core;
using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Pickups;

public partial class BarrelGateSpawner : Node3D
{
    public GatePair Spawn(LaneLayout layout, GatePairData? data, PlayerController player)
    {
        var pair = new GatePair { Name = "GatePair" };
        AddChild(pair);
        pair.Initialize(layout, data ?? GatePairData.CreateDefault(), player);
        return pair;
    }
}
