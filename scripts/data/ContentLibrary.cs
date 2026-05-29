using BridgeShooter.Enemies;
using BridgeShooter.Pickups;
using BridgeShooter.Spawning;
using BridgeShooter.Weapons;
using Godot;

namespace BridgeShooter.Data;

public static class ContentLibrary
{
    private static WeaponData[]? _weaponChain;

    public static WeaponData GetStartingWeapon() => GetWeaponTier(1);

    public static WeaponData GetWeaponTier(int tier)
    {
        _weaponChain ??= CreateWeaponChain();
        var index = Mathf.Clamp(tier, 1, _weaponChain.Length) - 1;
        return _weaponChain[index];
    }

    public static LevelData GetLevel(int levelIndex)
    {
        var path = $"res://data/levels/Level{levelIndex:00}.tres";
        if (ResourceLoader.Exists(path))
        {
            var loaded = GD.Load<LevelData>(path);
            if (loaded is not null)
            {
                return loaded;
            }
        }

        return CreateBuiltInLevel(levelIndex);
    }

    public static EnemyData GetEnemy(int levelIndex, bool shooter)
    {
        var path = shooter ? $"res://data/enemies/Shooter_L{levelIndex:00}.tres" : $"res://data/enemies/Walker_L{levelIndex:00}.tres";
        if (ResourceLoader.Exists(path))
        {
            var loaded = GD.Load<EnemyData>(path);
            if (loaded is not null)
            {
                return loaded;
            }
        }

        var baseData = shooter ? EnemyData.Shooter() : EnemyData.Walker();
        baseData.MaxHp += Mathf.Max(0, levelIndex - 1) * (shooter ? 6 : 8);
        baseData.MoveSpeed += Mathf.Max(0, levelIndex - 1) * (shooter ? 0.1f : 0.16f);
        baseData.ScoreReward += Mathf.Max(0, levelIndex - 1) * (shooter ? 35 : 25);
        baseData.ContactDamage += Mathf.Max(0, levelIndex - 1) * (shooter ? 1 : 2);
        return baseData;
    }

    public static GatePairData PickGatePair(int levelIndex, RandomNumberGenerator rng)
    {
        var path = $"res://data/gates/GatePair_L{levelIndex:00}.tres";
        if (ResourceLoader.Exists(path))
        {
            var loaded = GD.Load<GatePairData>(path);
            if (loaded is not null)
            {
                return loaded;
            }
        }

        var options = CreateBuiltInGatePairs(levelIndex);
        return options[rng.RandiRange(0, options.Length - 1)];
    }

    private static WeaponData[] CreateWeaponChain()
    {
        var weapons = new[]
        {
            new WeaponData { DisplayName = "Pistol", Tier = 1, Damage = 8, FireRate = 4.5f, SpreadDegrees = 2.5f, ProjectilesPerShot = 1 },
            new WeaponData { DisplayName = "SMG", Tier = 2, Damage = 7, FireRate = 9f, SpreadDegrees = 5f, ProjectilesPerShot = 1 },
            new WeaponData { DisplayName = "Rifle", Tier = 3, Damage = 14, FireRate = 7f, SpreadDegrees = 2f, ProjectilesPerShot = 1 },
            new WeaponData { DisplayName = "Shotgun", Tier = 4, Damage = 9, FireRate = 2.4f, SpreadDegrees = 16f, ProjectilesPerShot = 5 },
            new WeaponData { DisplayName = "Minigun", Tier = 5, Damage = 10, FireRate = 14f, SpreadDegrees = 8f, ProjectilesPerShot = 2 }
        };

        for (var i = 0; i < weapons.Length - 1; i++)
        {
            weapons[i].NextTier = weapons[i + 1];
        }

        return weapons;
    }

    private static LevelData CreateBuiltInLevel(int levelIndex)
    {
        var clampedLevel = Mathf.Clamp(levelIndex, 1, 5);
        var level = new LevelData
        {
            LevelIndex = clampedLevel,
            OneStarScore = 350 + clampedLevel * 130,
            TwoStarScore = 750 + clampedLevel * 210,
            ThreeStarScore = 1200 + clampedLevel * 320
        };

        level.Waves.Add(new Wave
        {
            WalkerCount = 6 + clampedLevel * 2,
            ShooterCount = Mathf.Max(0, clampedLevel - 1),
            GatePairCount = 2 + clampedLevel,
            EnemySpawnInterval = Mathf.Max(0.55f, 1.25f - clampedLevel * 0.08f),
            GateSpawnInterval = Mathf.Max(2.75f, 4.4f - clampedLevel * 0.18f)
        });

        if (clampedLevel >= 3)
        {
            level.Waves.Add(new Wave
            {
                WalkerCount = 4 + clampedLevel,
                ShooterCount = clampedLevel - 2,
                GatePairCount = 1 + clampedLevel / 2,
                EnemySpawnInterval = Mathf.Max(0.45f, 1.05f - clampedLevel * 0.07f),
                GateSpawnInterval = Mathf.Max(2.45f, 3.8f - clampedLevel * 0.12f)
            });
        }

        return level;
    }

    private static GatePairData[] CreateBuiltInGatePairs(int levelIndex)
    {
        var difficulty = Mathf.Max(0, levelIndex - 1);
        return new[]
        {
            CreateGatePair(
                5.4f + difficulty * 0.15f,
                Gate(0, GateEffectType.UpgradeWeapon, 1f, 9 + difficulty * 2, "UP", new Color(0.1f, 0.55f, 1f)),
                Gate(2, GateEffectType.MultiplyProjectiles, 2f, 13 + difficulty * 2, "x2", new Color(1f, 0.65f, 0.08f))),
            CreateGatePair(
                5.8f + difficulty * 0.12f,
                Gate(0, GateEffectType.FireRateBoost, 1.45f + difficulty * 0.08f, 12 + difficulty * 2, "RATE", new Color(0.2f, 0.95f, 0.38f)),
                Gate(2, GateEffectType.DoubleDamage, 2f, 16 + difficulty * 2, "x2 DMG", new Color(0.95f, 0.18f, 0.18f))),
            CreateGatePair(
                5.6f + difficulty * 0.14f,
                Gate(0, GateEffectType.MultiplyProjectiles, 3f, 18 + difficulty * 3, "x3", new Color(0.94f, 0.42f, 1f)),
                Gate(2, GateEffectType.UpgradeWeapon, 1f, 14 + difficulty * 2, "UP", new Color(0.1f, 0.55f, 1f)))
        };
    }

    private static GatePairData CreateGatePair(float moveSpeed, params BarrelGateData[] gates)
    {
        var pair = new GatePairData { MoveSpeed = moveSpeed };
        foreach (var gate in gates)
        {
            pair.Gates.Add(gate);
        }

        return pair;
    }

    private static BarrelGateData Gate(int lane, GateEffectType effect, float magnitude, int countdown, string label, Color color)
    {
        return new BarrelGateData
        {
            LaneIndex = lane,
            EffectType = effect,
            Magnitude = magnitude,
            StartCountdown = countdown,
            Label = label,
            ColorTint = color
        };
    }
}