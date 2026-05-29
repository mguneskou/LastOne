using BridgeShooter.Core;
using Godot;

namespace BridgeShooter.Ui;

public partial class HUD : CanvasLayer
{
    private Label? _score;
    private Label? _weapon;
    private Label? _wave;
    private Label? _pickup;
    private ProgressBar? _hp;
    private double _pickupTimer;

    public override void _Ready()
    {
        AddToGroup("hud");
        BuildUi();
    }

    public override void _Process(double delta)
    {
        var manager = GameManager.Instance;
        var player = manager?.Player;
        if (_score is not null)
        {
            _score.Text = $"Score {manager?.Score ?? 0}";
        }

        if (_weapon is not null && player?.WeaponHolder is not null)
        {
            var holder = player.WeaponHolder;
            _weapon.Text = $"{holder.CurrentWeapon.DisplayName}  x{holder.ProjectileMultiplier}  Dmg x{holder.DamageMultiplier:0.#}  Rate x{holder.FireRateMultiplier:0.#}";
        }

        if (_hp is not null && player?.Health is not null)
        {
            _hp.MaxValue = player.Health.MaxHealth;
            _hp.Value = player.Health.CurrentHealth;
        }

        if (_pickup is not null && _pickupTimer > 0)
        {
            _pickupTimer -= delta;
            if (_pickupTimer <= 0)
            {
                _pickup.Text = string.Empty;
            }
        }
    }

    public void ShowPickupText(string text)
    {
        if (_pickup is null)
        {
            return;
        }

        _pickup.Text = text;
        _pickupTimer = 1.6;
    }

    public void SetWave(int waveIndex, int waveCount)
    {
        if (_wave is not null)
        {
            _wave.Text = $"Wave {waveIndex}/{waveCount}";
        }
    }

    private void BuildUi()
    {
        _score = new Label { Text = "Score 0", Position = new Vector2(24f, 20f) };
        _score.AddThemeFontSizeOverride("font_size", 22);
        AddChild(_score);

        _weapon = new Label { Text = "Pistol", Position = new Vector2(24f, 50f) };
        _weapon.AddThemeFontSizeOverride("font_size", 18);
        AddChild(_weapon);

        _wave = new Label { Text = "Wave 1/1", Position = new Vector2(24f, 74f) };
        _wave.AddThemeFontSizeOverride("font_size", 18);
        AddChild(_wave);

        _hp = new ProgressBar { Position = new Vector2(24f, 108f), Size = new Vector2(220f, 20f), MinValue = 0, MaxValue = 100, Value = 100, ShowPercentage = false };
        AddChild(_hp);

        _pickup = new Label
        {
            Text = string.Empty,
            AnchorLeft = 0.5f,
            AnchorTop = 0.2f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.2f,
            OffsetLeft = -180f,
            OffsetRight = 180f,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        _pickup.AddThemeFontSizeOverride("font_size", 30);
        AddChild(_pickup);

        var crosshair = new Label
        {
            Text = "+",
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -8f,
            OffsetTop = -16f,
            OffsetRight = 8f,
            OffsetBottom = 16f,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        crosshair.AddThemeFontSizeOverride("font_size", 24);
        AddChild(crosshair);
    }
}
