using Godot;

namespace BridgeShooter.Core;

[GlobalClass]
public partial class LaneLayout : Resource
{
    [Export]
    public int LaneCount { get; set; } = 3;

    [Export]
    public float LaneSpacing { get; set; } = 2.35f;

    [Export]
    public float PlayerZ { get; set; } = 0f;

    [Export]
    public float GateSpawnZ { get; set; } = 28f;

    [Export]
    public float EnemySpawnZ { get; set; } = 36f;

    public static LaneLayout CreateDefault() => new();

    public float GetLaneX(int laneIndex)
    {
        var clampedIndex = Mathf.Clamp(laneIndex, 0, LaneCount - 1);
        var centerOffset = (LaneCount - 1) * 0.5f;
        return (clampedIndex - centerOffset) * LaneSpacing;
    }

    public int GetNearestLane(float x)
    {
        var bestLane = 0;
        var bestDistance = float.MaxValue;
        for (var lane = 0; lane < LaneCount; lane++)
        {
            var distance = Mathf.Abs(x - GetLaneX(lane));
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestLane = lane;
            }
        }

        return bestLane;
    }

    public float MinX => GetLaneX(0) - LaneSpacing * 0.45f;
    public float MaxX => GetLaneX(LaneCount - 1) + LaneSpacing * 0.45f;
}