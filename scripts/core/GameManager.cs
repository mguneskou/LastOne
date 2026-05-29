using BridgeShooter.Player;
using BridgeShooter.Ui;
using Godot;

namespace BridgeShooter.Core;

public partial class GameManager : Node
{
    public static GameManager? Instance { get; private set; }

    [Signal]
    public delegate void ScoreChangedEventHandler(int score);

    [Signal]
    public delegate void StateChangedEventHandler(GameState state);

    [Signal]
    public delegate void LevelCompletedEventHandler(int levelIndex, int score, int stars);

    public GameState State { get; private set; } = GameState.Boot;
    public int CurrentLevelIndex { get; private set; } = 1;
    public int Score { get; private set; }
    public int LastEarnedStars { get; private set; }
    public PlayerController? Player { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        EnsureDefaultInputMap();
        SaveSystem.Load();
        SetState(GameState.Menu);
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RegisterPlayer(PlayerController player)
    {
        Player = player;
    }

    public void StartLevel(int levelIndex)
    {
        CurrentLevelIndex = Mathf.Max(1, levelIndex);
        Score = 0;
        LastEarnedStars = 0;
        EmitSignal(SignalName.ScoreChanged, Score);
        SetPaused(false);
        SetState(GameState.Playing);
        GetTree().ChangeSceneToFile($"res://scenes/Level{CurrentLevelIndex:00}.tscn");
    }

    public void ReturnToMenu()
    {
        SetPaused(false);
        SetState(GameState.Menu);
        GetTree().ChangeSceneToFile("res://scenes/MainMenu.tscn");
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Score += amount;
        EmitSignal(SignalName.ScoreChanged, Score);
    }

    public void CompleteLevel(int oneStarScore = 500, int twoStarScore = 900, int threeStarScore = 1400)
    {
        var stars = Score >= threeStarScore ? 3 : Score >= twoStarScore ? 2 : Score >= oneStarScore ? 1 : 0;
        LastEarnedStars = stars;
        SaveSystem.RecordLevelResult(CurrentLevelIndex, stars);
        SaveSystem.Save();
        EmitSignal(SignalName.LevelCompleted, CurrentLevelIndex, Score, stars);
        SetState(GameState.Results);
        GetTree().ChangeSceneToFile("res://scenes/ui/Results.tscn");
    }

    public void OnPlayerDied()
    {
        SetState(GameState.Results);
        GetTree().ChangeSceneToFile("res://scenes/ui/Results.tscn");
    }

    public void SetPaused(bool paused)
    {
        GetTree().Paused = paused;
        SetState(paused ? GameState.Paused : GameState.Playing);
        UpdatePauseOverlay(paused);
    }

    public void SetState(GameState state)
    {
        State = state;
        EmitSignal(SignalName.StateChanged, (int)state);
    }

    private static void EnsureDefaultInputMap()
    {
        EnsureKeyAction("move_left", Key.A, Key.Left);
        EnsureKeyAction("move_right", Key.D, Key.Right);
        EnsureKeyAction("pause", Key.Escape, Key.P);
    }

    private static void EnsureKeyAction(string actionName, params Key[] keys)
    {
        if (!InputMap.HasAction(actionName))
        {
            InputMap.AddAction(actionName);
        }

        foreach (var key in keys)
        {
            var exists = false;
            foreach (var existingEvent in InputMap.ActionGetEvents(actionName))
            {
                if (existingEvent is InputEventKey existingKey && existingKey.PhysicalKeycode == key)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                continue;
            }

            var inputEvent = new InputEventKey { PhysicalKeycode = key };
            InputMap.ActionAddEvent(actionName, inputEvent);
        }
    }

    private void UpdatePauseOverlay(bool paused)
    {
        var currentScene = GetTree().CurrentScene;
        if (currentScene is null)
        {
            return;
        }

        var existing = currentScene.GetNodeOrNull<PauseMenu>("PauseMenuOverlay");
        if (paused)
        {
            if (existing is not null)
            {
                return;
            }

            var pauseMenu = new PauseMenu { Name = "PauseMenuOverlay", ProcessMode = ProcessModeEnum.Always };
            currentScene.AddChild(pauseMenu);
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        else
        {
            existing?.QueueFree();
            if (State == GameState.Playing)
            {
                Input.MouseMode = Input.MouseModeEnum.Captured;
            }
        }
    }
}
