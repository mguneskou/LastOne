using System.Text.Json;
using Godot;

namespace BridgeShooter.Core;

public static class SaveSystem
{
    private const string SavePath = "user://save.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static SaveData Current { get; private set; } = new();

    public static void Load()
    {
        var path = ProjectSettings.GlobalizePath(SavePath);
        if (!File.Exists(path))
        {
            Current = new SaveData();
            Save();
            return;
        }

        try
        {
            var json = File.ReadAllText(path);
            Current = JsonSerializer.Deserialize<SaveData>(json, Options) ?? new SaveData();
        }
        catch (Exception ex)
        {
            GD.PushWarning($"Save load failed, starting fresh: {ex.Message}");
            Current = new SaveData();
        }
    }

    public static void Save()
    {
        var path = ProjectSettings.GlobalizePath(SavePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        File.WriteAllText(path, JsonSerializer.Serialize(Current, Options));
    }

    public static void RecordLevelResult(int levelIndex, int stars)
    {
        Current.HighestUnlockedLevel = Math.Max(Current.HighestUnlockedLevel, levelIndex + 1);
        if (!Current.PerLevelStars.TryGetValue(levelIndex, out var existing) || stars > existing)
        {
            Current.PerLevelStars[levelIndex] = stars;
        }
    }
}

public sealed class SaveData
{
    public int HighestUnlockedLevel { get; set; } = 1;
    public Dictionary<int, int> PerLevelStars { get; set; } = new();
    public GameSettings Settings { get; set; } = new();
}

public sealed class GameSettings
{
    public float MasterVolume { get; set; } = 0.85f;
    public float SfxVolume { get; set; } = 0.9f;
    public float MusicVolume { get; set; } = 0.7f;
    public float MouseSensitivity { get; set; } = 0.65f;
    public bool Fullscreen { get; set; }
    public int QualityPreset { get; set; } = 1;
}
