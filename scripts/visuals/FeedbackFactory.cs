using Godot;

namespace BridgeShooter.Visuals;

public static class FeedbackFactory
{
    public static void SpawnFlash(Node source, Vector3 position, Color color, float radius = 0.22f, double seconds = 0.18, string text = "")
    {
        var tree = source.GetTree();
        var parent = tree.CurrentScene ?? tree.Root;
        var container = new Node3D { Name = "FeedbackFlash", GlobalPosition = position };
        parent.AddChild(container);

        var material = new StandardMaterial3D
        {
            AlbedoColor = color,
            EmissionEnabled = true,
            Emission = color,
            Roughness = 0.25f
        };

        var mesh = new MeshInstance3D
        {
            Name = "FlashMesh",
            Mesh = new SphereMesh { Radius = radius, Height = radius * 2f }
        };
        mesh.SetSurfaceOverrideMaterial(0, material);
        container.AddChild(mesh);

        container.AddChild(new OmniLight3D
        {
            Name = "FlashLight",
            LightColor = color,
            LightEnergy = 1.8f,
            OmniRange = Mathf.Max(1.5f, radius * 8f)
        });

        if (!string.IsNullOrWhiteSpace(text))
        {
            container.AddChild(new Label3D
            {
                Name = "FeedbackText",
                Text = text,
                Position = Vector3.Up * 0.6f,
                FontSize = 42,
                Modulate = Colors.White,
                OutlineSize = 6,
                OutlineModulate = Colors.Black
            });
        }

        var timer = tree.CreateTimer(seconds);
        timer.Timeout += container.QueueFree;
    }
}