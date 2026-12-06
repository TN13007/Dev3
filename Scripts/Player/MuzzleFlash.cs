using Godot;

namespace Dev3.Player;

/// <summary>
/// Draws a short muzzle flash when the pistol fires.
/// </summary>
public partial class MuzzleFlash : Node2D
{
    private const float FlashDuration = 0.075f;

    private float _remainingTime;

    /// <summary>
    /// Starts the muzzle flash animation.
    /// </summary>
    public void Play()
    {
        _remainingTime = FlashDuration;
        Visible = true;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        Visible = false;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        _remainingTime -= (float)delta;

        if (_remainingTime <= 0.0f)
        {
            Visible = false;
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Color outerColor = new(1.0f, 0.48f, 0.08f, 0.9f);
        Color innerColor = new(1.0f, 0.92f, 0.55f, 1.0f);

        Vector2[] flashPoints =
        [
            new Vector2(-2.0f, -3.0f),
            new Vector2(5.0f, -2.0f),
            new Vector2(12.0f, 0.0f),
            new Vector2(5.0f, 2.0f),
            new Vector2(-2.0f, 3.0f)
        ];

        DrawColoredPolygon(flashPoints, outerColor);
        DrawCircle(new Vector2(1.0f, 0.0f), 2.0f, innerColor);
    }
}
