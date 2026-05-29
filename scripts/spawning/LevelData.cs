using Godot;

namespace BridgeShooter.Spawning;

[GlobalClass]
public partial class LevelData : Resource
{
    [Export]
    public int LevelIndex { get; set; } = 1;

    [Export]
    public Godot.Collections.Array<Wave> Waves { get; set; } = new();

    [Export]
    public int OneStarScore { get; set; } = 500;

    [Export]
    public int TwoStarScore { get; set; } = 900;

    [Export]
    public int ThreeStarScore { get; set; } = 1400;

    public int WaveCount => Mathf.Max(1, Waves.Count);

    public Wave GetWave(int index)
    {
        if (Waves.Count > 0)
        {
            return Waves[Mathf.Clamp(index, 0, Waves.Count - 1)];
        }

        var wave = new Wave
        {
            WalkerCount = 7 + LevelIndex * 2,
            ShooterCount = Mathf.Max(0, LevelIndex - 1),
            GatePairCount = 2 + LevelIndex,
            EnemySpawnInterval = Mathf.Max(0.55f, 1.25f - LevelIndex * 0.08f),
            GateSpawnInterval = Mathf.Max(2.75f, 4.4f - LevelIndex * 0.18f)
        };
        return wave;
    }

    public Wave GetPrimaryWave() => GetWave(0);
}
