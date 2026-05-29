using BridgeShooter.Core;
using BridgeShooter.Data;
using Godot;

namespace BridgeShooter.Ui;

public partial class MainMenuUI : Control
{
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        BuildUi();
    }

    private void BuildUi()
    {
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

        var title = new Label
        {
            Text = "Bridge Shooter",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 34);
        box.AddChild(title);

        var assetStatus = new Label
        {
            Text = AssetReadiness.GetMenuStatusText(),
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(320f, 34f)
        };
        assetStatus.AddThemeFontSizeOverride("font_size", 14);
        box.AddChild(assetStatus);

        var play = CreateButton("Play Level 1");
        play.Pressed += () => GameManager.Instance?.StartLevel(1);
        box.AddChild(play);

        var levels = CreateButton("Level Select");
        levels.Pressed += () => GetTree().ChangeSceneToFile("res://scenes/ui/LevelSelect.tscn");
        box.AddChild(levels);

        var settings = CreateButton("Settings");
        settings.Pressed += () => GetTree().ChangeSceneToFile("res://scenes/ui/Settings.tscn");
        box.AddChild(settings);

        var quit = CreateButton("Quit");
        quit.Pressed += () => GetTree().Quit();
        box.AddChild(quit);
    }

    private static Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(260f, 44f)
        };
    }
}
