using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Ui;

public partial class SettingsUI : Control
{
    public override void _Ready()
    {
        BuildUi();
    }

    public void SetMasterVolume(float value)
    {
        SaveSystem.Current.Settings.MasterVolume = value;
        AudioManager.SetBusVolume("Master", value);
        SaveSystem.Save();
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
            OffsetLeft = -240f,
            OffsetTop = -210f,
            OffsetRight = 240f,
            OffsetBottom = 210f
        };
        AddChild(box);

        var title = new Label { Text = "Settings", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 30);
        box.AddChild(title);

        box.AddChild(CreateSlider("Master", SaveSystem.Current.Settings.MasterVolume, value =>
        {
            SaveSystem.Current.Settings.MasterVolume = value;
            AudioManager.SetBusVolume("Master", value);
            SaveSystem.Save();
        }));

        box.AddChild(CreateSlider("SFX", SaveSystem.Current.Settings.SfxVolume, value =>
        {
            SaveSystem.Current.Settings.SfxVolume = value;
            AudioManager.SetBusVolume("SFX", value);
            SaveSystem.Save();
        }));

        box.AddChild(CreateSlider("Music", SaveSystem.Current.Settings.MusicVolume, value =>
        {
            SaveSystem.Current.Settings.MusicVolume = value;
            AudioManager.SetBusVolume("Music", value);
            SaveSystem.Save();
        }));

        box.AddChild(CreateSlider("Mouse", SaveSystem.Current.Settings.MouseSensitivity, value =>
        {
            SaveSystem.Current.Settings.MouseSensitivity = value;
            SaveSystem.Save();
        }));

        var fullscreen = new CheckButton { Text = "Fullscreen", ButtonPressed = SaveSystem.Current.Settings.Fullscreen };
        fullscreen.Toggled += enabled =>
        {
            SaveSystem.Current.Settings.Fullscreen = enabled;
            DisplayServer.WindowSetMode(enabled ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
            SaveSystem.Save();
        };
        box.AddChild(fullscreen);

        var back = new Button { Text = "Back", CustomMinimumSize = new Vector2(220f, 42f) };
        back.Pressed += () => GameManager.Instance?.ReturnToMenu();
        box.AddChild(back);
    }

    private static VBoxContainer CreateSlider(string label, float value, Action<float> onChanged)
    {
        var container = new VBoxContainer();
        container.AddChild(new Label { Text = label });
        var slider = new HSlider
        {
            MinValue = 0,
            MaxValue = 1,
            Step = 0.01,
            Value = value,
            CustomMinimumSize = new Vector2(360f, 24f)
        };
        slider.ValueChanged += changedValue => onChanged((float)changedValue);
        container.AddChild(slider);
        return container;
    }
}
