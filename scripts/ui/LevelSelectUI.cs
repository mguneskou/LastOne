using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Ui;

public partial class LevelSelectUI : Control
{
    public override void _Ready()
    {
        BuildUi();
    }

    private void BuildUi()
    {
        AddChild(new ColorRect { Color = new Color(0.025f, 0.03f, 0.035f), AnchorRight = 1f, AnchorBottom = 1f });

        var box = new VBoxContainer
        {
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -220f,
            OffsetTop = -180f,
            OffsetRight = 220f,
            OffsetBottom = 180f
        };
        AddChild(box);

        var title = new Label { Text = "Level Select", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 30);
        box.AddChild(title);

        var grid = new GridContainer { Columns = 3 };
        box.AddChild(grid);

        for (var level = 1; level <= 5; level++)
        {
            var stars = SaveSystem.Current.PerLevelStars.TryGetValue(level, out var starCount) ? new string('*', starCount) : "-";
            var button = new Button
            {
                Text = $"Level {level}\n{stars}",
                Disabled = SaveSystem.Current.HighestUnlockedLevel < level,
                CustomMinimumSize = new Vector2(130f, 68f)
            };
            var capturedLevel = level;
            button.Pressed += () => GameManager.Instance?.StartLevel(capturedLevel);
            grid.AddChild(button);
        }

        var back = new Button { Text = "Back", CustomMinimumSize = new Vector2(220f, 42f) };
        back.Pressed += () => GameManager.Instance?.ReturnToMenu();
        box.AddChild(back);
    }
}
