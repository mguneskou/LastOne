using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Ui;

public partial class PauseMenu : Control
{
    public override void _Ready()
    {
        AnchorRight = 1f;
        AnchorBottom = 1f;
        BuildUi();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("pause"))
        {
            Resume();
            GetViewport().SetInputAsHandled();
        }
    }

    public void Resume()
    {
        GameManager.Instance?.SetPaused(false);
        QueueFree();
    }

    private void BuildUi()
    {
        AddChild(new ColorRect
        {
            Name = "Dimmer",
            Color = new Color(0f, 0f, 0f, 0.62f),
            AnchorRight = 1f,
            AnchorBottom = 1f
        });

        var box = new VBoxContainer
        {
            Name = "Panel",
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -150f,
            OffsetTop = -110f,
            OffsetRight = 150f,
            OffsetBottom = 110f
        };
        AddChild(box);

        var title = new Label
        {
            Text = "Paused",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 30);
        box.AddChild(title);

        var resume = new Button { Text = "Resume", CustomMinimumSize = new Vector2(240f, 42f) };
        resume.Pressed += Resume;
        box.AddChild(resume);

        var menu = new Button { Text = "Main Menu", CustomMinimumSize = new Vector2(240f, 42f) };
        menu.Pressed += () => GameManager.Instance?.ReturnToMenu();
        box.AddChild(menu);
    }
}
