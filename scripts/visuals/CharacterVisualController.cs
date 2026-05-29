using Godot;

namespace BridgeShooter.Visuals;

public partial class CharacterVisualController : Node3D
{
    private AnimationPlayer? _animationPlayer;
    private float _locomotion;
    private float _oneShotTimer;
    private float _phase;
    private float _baseY;

    public override void _Ready()
    {
        _baseY = Position.Y;
        _animationPlayer = FindAnimationPlayer(this);
        SetLocomotion(0f);
    }

    public override void _Process(double delta)
    {
        _phase += (float)delta * Mathf.Lerp(1.7f, 6.5f, _locomotion);
        if (_oneShotTimer > 0f)
        {
            _oneShotTimer -= (float)delta;
            if (_oneShotTimer <= 0f)
            {
                PlayLocomotionClip();
            }
        }

        if (_animationPlayer is null)
        {
            Position = new Vector3(Position.X, _baseY + Mathf.Sin(_phase) * Mathf.Lerp(0.012f, 0.05f, _locomotion), Position.Z);
            RotationDegrees = new Vector3(RotationDegrees.X, Mathf.Sin(_phase * 0.5f) * Mathf.Lerp(0f, 4f, _locomotion), RotationDegrees.Z);
        }
    }

    public void SetLocomotion(float normalizedSpeed)
    {
        var next = Mathf.Clamp(normalizedSpeed, 0f, 1f);
        if (Mathf.Abs(next - _locomotion) < 0.05f && _animationPlayer?.IsPlaying() == true)
        {
            return;
        }

        _locomotion = next;
        if (_oneShotTimer <= 0f)
        {
            PlayLocomotionClip();
        }
    }

    public void PlayShoot()
    {
        if (PlayBestClip("shoot", "fire", "attack"))
        {
            _oneShotTimer = 0.22f;
        }
    }

    public void PlayHit()
    {
        if (PlayBestClip("hit", "damage", "hurt"))
        {
            _oneShotTimer = 0.3f;
        }
    }

    public void PlayDeath()
    {
        _oneShotTimer = 999f;
        if (!PlayBestClip("death", "die"))
        {
            RotationDegrees = new Vector3(75f, RotationDegrees.Y, RotationDegrees.Z);
            Position += Vector3.Down * 0.35f;
        }
    }

    private void PlayLocomotionClip()
    {
        if (_locomotion > 0.25f)
        {
            PlayBestClip("run", "walk", "strafe", "animation_0");
        }
        else
        {
            PlayBestClip("idle", "breath", "animation_0");
        }
    }

    private bool PlayBestClip(params string[] preferences)
    {
        if (_animationPlayer is null)
        {
            return false;
        }

        foreach (var preference in preferences)
        {
            foreach (var animation in _animationPlayer.GetAnimationList())
            {
                var animationName = animation.ToString();
                if (animationName.Contains(preference, StringComparison.OrdinalIgnoreCase))
                {
                    _animationPlayer.Play(animation);
                    return true;
                }
            }
        }

        var list = _animationPlayer.GetAnimationList();
        if (list.Length > 0)
        {
            _animationPlayer.Play(list[0]);
            return true;
        }

        return false;
    }

    private static AnimationPlayer? FindAnimationPlayer(Node node)
    {
        if (node is AnimationPlayer animationPlayer)
        {
            return animationPlayer;
        }

        foreach (var child in node.GetChildren())
        {
            var found = FindAnimationPlayer(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}
