using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Ui;

public partial class ResultsUI : Control
{
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        BuildUi();
    }

    private void BuildUi()
    {
        var manager = GameManager.Instance;
        var background = new ColorRect { Color = new Color(0.025f, 0.03f, 0.035f), AnchorRight = 1f, AnchorBottom = 1f };
        AddChild(background);

        var box = new VBoxContainer
        {
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -180f,
            OffsetTop = -150f,
            OffsetRight = 180f,
            OffsetBottom = 150f
        };
        AddChild(box);

        var score = new Label
        {
            Text = $"Score {manager?.Score ?? 0}",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        score.AddThemeFontSizeOverride("font_size", 30);
        box.AddChild(score);

        var stars = new Label
        {
            Text = $"Stars {new string('*', manager?.LastEarnedStars ?? 0)}",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        stars.AddThemeFontSizeOverride("font_size", 22);
        box.AddChild(stars);

        var retry = Button("Retry");
        retry.Pressed += () => manager?.StartLevel(manager.CurrentLevelIndex);
        box.AddChild(retry);

        var next = Button("Next Level");
        next.Pressed += () => manager?.StartLevel((manager?.CurrentLevelIndex ?? 1) + 1);
        box.AddChild(next);

        var menu = Button("Menu");
        menu.Pressed += () => manager?.ReturnToMenu();
        box.AddChild(menu);
    }

    private static Button Button(string text) => new() { Text = text, CustomMinimumSize = new Vector2(260f, 44f) };
}
