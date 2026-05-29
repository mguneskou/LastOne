using Godot;

namespace BridgeShooter.Core;

public sealed class ObjectPool<T> where T : Node
{
    private readonly PackedScene _scene;
    private readonly Node _parent;
    private readonly Stack<T> _items = new();

    public ObjectPool(PackedScene scene, Node parent, int prewarm = 0)
    {
        _scene = scene;
        _parent = parent;

        for (var i = 0; i < prewarm; i++)
        {
            var item = CreateInstance();
            Return(item);
        }
    }

    public T Rent()
    {
        var item = _items.Count > 0 ? _items.Pop() : CreateInstance();
        item.ProcessMode = Node.ProcessModeEnum.Inherit;
        item.SetProcess(true);
        item.SetPhysicsProcess(true);
        return item;
    }

    public void Return(T item)
    {
        if (item.GetParent() is not null)
        {
            item.GetParent().RemoveChild(item);
        }

        item.ProcessMode = Node.ProcessModeEnum.Disabled;
        _items.Push(item);
    }

    private T CreateInstance()
    {
        var instance = _scene.Instantiate<T>();
        _parent.AddChild(instance);
        return instance;
    }
}
