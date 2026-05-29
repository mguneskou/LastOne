using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Data;

public static class AssetReadiness
{
    private static readonly AssetTarget[] FinalTargets =
    {
        new("Hero", AssetCatalog.HeroPath),
        new("Walker", AssetCatalog.WalkerEnemyPath),
        new("Shooter", AssetCatalog.ShooterEnemyPath),
        new("Pistol", AssetCatalog.PistolPath),
        new("SMG", AssetCatalog.SmgPath),
        new("Rifle", AssetCatalog.RiflePath),
        new("Shotgun", AssetCatalog.ShotgunPath),
        new("Minigun", AssetCatalog.MinigunPath),
        new("Bridge Kit", "res://art/game/environment/bridge_kit.glb")
    };

    public static AssetReadinessSummary GetSummary()
    {
        var available = FinalTargets.Count(target => ResourceLoader.Exists(target.GodotPath));
        return new AssetReadinessSummary(available, FinalTargets.Length, FinalTargets.Where(target => !ResourceLoader.Exists(target.GodotPath)).ToArray());
    }

    public static string GetMenuStatusText()
    {
        var summary = GetSummary();
        return summary.MissingCount == 0
            ? "Final art: ready"
            : $"Final art: {summary.AvailableCount}/{summary.TotalCount} imported - placeholders active";
    }
}

public sealed record AssetReadinessSummary(int AvailableCount, int TotalCount, AssetTarget[] Missing)
{
    public int MissingCount => Missing.Length;
}

public sealed record AssetTarget(string Label, string GodotPath);
