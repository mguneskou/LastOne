using Godot;

namespace BridgeShooter.Core;

public partial class SceneLoader : Node
{
    public static SceneLoader? Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public Error ChangeScene(string path)
    {
        return GetTree().ChangeSceneToFile(path);
    }
}
