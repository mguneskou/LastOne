using BridgeShooter.Core;
using BridgeShooter.Data;
using BridgeShooter.Enemies;
using BridgeShooter.Pickups;
using BridgeShooter.Player;
using Godot;

namespace BridgeShooter.Spawning;

public partial class WaveSpawner : Node
{
    [Signal]
    public delegate void WaveChangedEventHandler(int waveIndex, int waveCount);

    private readonly RandomNumberGenerator _rng = new();
    private LaneLayout _layout = LaneLayout.CreateDefault();
    private LevelData _levelData = new();
    private PlayerController? _player;
    private Wave _wave = new();
    private int _waveIndex;
    private float _enemyTimer;
    private float _gateTimer;
    private int _spawnedWalkers;
    private int _spawnedShooters;
    private int _spawnedGates;
    private bool _completed;

    public void Initialize(LaneLayout layout, PlayerController player, LevelData levelData)
    {
        _layout = layout;
        _player = player;
        _levelData = levelData;
        _waveIndex = 0;
        _wave = levelData.GetWave(0);
        _rng.Randomize();
        EmitWaveChanged();
    }

    public override void _Process(double delta)
    {
        if (_completed || _player is null || GameManager.Instance?.State != GameState.Playing)
        {
            return;
        }

        _enemyTimer -= (float)delta;
        _gateTimer -= (float)delta;

        if (_enemyTimer <= 0f && TrySpawnEnemy())
        {
            _enemyTimer = _wave.EnemySpawnInterval;
        }

        if (_gateTimer <= 0f && _spawnedGates < _wave.GatePairCount)
        {
            SpawnGatePair();
            _spawnedGates++;
            _gateTimer = _wave.GateSpawnInterval;
        }

        var allEnemiesSpawned = _spawnedWalkers >= _wave.WalkerCount && _spawnedShooters >= _wave.ShooterCount;
        if (allEnemiesSpawned && GetTree().GetNodesInGroup("enemies").Count == 0)
        {
            if (TryAdvanceWave())
            {
                return;
            }

            _completed = true;
            GameManager.Instance?.CompleteLevel(_levelData.OneStarScore, _levelData.TwoStarScore, _levelData.ThreeStarScore);
        }
    }

    private bool TryAdvanceWave()
    {
        var nextWaveIndex = _waveIndex + 1;
        if (nextWaveIndex >= _levelData.WaveCount)
        {
            return false;
        }

        _waveIndex = nextWaveIndex;
        _wave = _levelData.GetWave(_waveIndex);
        _spawnedWalkers = 0;
        _spawnedShooters = 0;
        _spawnedGates = 0;
        _enemyTimer = 1.2f;
        _gateTimer = 1.8f;
        EmitWaveChanged();
        return true;
    }

    private void EmitWaveChanged()
    {
        EmitSignal(SignalName.WaveChanged, _waveIndex + 1, _levelData.WaveCount);
        GetTree().CallGroup("hud", "SetWave", _waveIndex + 1, _levelData.WaveCount);
    }

    private bool TrySpawnEnemy()
    {
        if (_player is null)
        {
            return false;
        }

        EnemyData data;
        if (_spawnedShooters < _wave.ShooterCount && (_spawnedWalkers >= _wave.WalkerCount || _rng.Randf() > 0.68f))
        {
            data = ContentLibrary.GetEnemy(_levelData.LevelIndex, true);
            _spawnedShooters++;
        }
        else if (_spawnedWalkers < _wave.WalkerCount)
        {
            data = ContentLibrary.GetEnemy(_levelData.LevelIndex, false);
            _spawnedWalkers++;
        }
        else
        {
            return false;
        }

        var lane = _rng.RandiRange(0, _layout.LaneCount - 1);
        var enemy = data.Scene?.Instantiate<EnemyAI>() ?? new EnemyAI();
        enemy.Name = data.IsShooter ? "ShooterEnemy" : "WalkerEnemy";
        enemy.CollisionLayer = 1u << 2;
        enemy.CollisionMask = (1u << 0) | (1u << 5);
        AddChild(enemy);
        enemy.GlobalPosition = new Vector3(_layout.GetLaneX(lane), 0.8f, _layout.EnemySpawnZ + _rng.RandfRange(-2f, 3f));
        enemy.Initialize(data, _player);
        return true;
    }

    private void SpawnGatePair()
    {
        if (_player is null)
        {
            return;
        }

        var pairData = ContentLibrary.PickGatePair(_levelData.LevelIndex, _rng);

        var spawner = GetNodeOrNull<BarrelGateSpawner>("BarrelGateSpawner");
        if (spawner is null)
        {
            spawner = new BarrelGateSpawner { Name = "BarrelGateSpawner" };
            AddChild(spawner);
        }

        spawner.Spawn(_layout, pairData, _player);
    }
}
