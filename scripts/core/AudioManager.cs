using Godot;

namespace BridgeShooter.Core;

public partial class AudioManager : Node
{
    public static AudioManager? Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        ApplySavedVolumes();
    }

    public void PlaySfx(AudioStream? stream, Vector3? worldPosition = null)
    {
        if (stream is null)
        {
            return;
        }

        Node player;
        if (worldPosition.HasValue)
        {
            var spatial = new AudioStreamPlayer3D { Stream = stream, GlobalPosition = worldPosition.Value, Bus = "SFX" };
            spatial.Finished += spatial.QueueFree;
            player = spatial;
        }
        else
        {
            var flat = new AudioStreamPlayer { Stream = stream, Bus = "SFX" };
            flat.Finished += flat.QueueFree;
            player = flat;
        }

        AddChild(player);
        if (player is AudioStreamPlayer3D player3D)
        {
            player3D.Play();
        }
        else if (player is AudioStreamPlayer player2D)
        {
            player2D.Play();
        }
    }

    public void ApplySavedVolumes()
    {
        var settings = SaveSystem.Current.Settings;
        SetBusVolume("Master", settings.MasterVolume);
        SetBusVolume("SFX", settings.SfxVolume);
        SetBusVolume("Music", settings.MusicVolume);
    }

    public static void SetBusVolume(string busName, float linearVolume)
    {
        var busIndex = AudioServer.GetBusIndex(busName);
        if (busIndex < 0 && busName is "SFX" or "Music")
        {
            AudioServer.AddBus();
            busIndex = AudioServer.BusCount - 1;
            AudioServer.SetBusName(busIndex, busName);
        }

        if (busIndex >= 0)
        {
            var clamped = Mathf.Clamp(linearVolume, 0.0001f, 1f);
            AudioServer.SetBusVolumeDb(busIndex, Mathf.LinearToDb(clamped));
            AudioServer.SetBusMute(busIndex, linearVolume <= 0.001f);
        }
    }
}
