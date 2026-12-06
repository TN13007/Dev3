using Godot;

namespace Dev3.Player;

/// <summary>
/// Draws the player's temporary circular placeholder visual.
/// </summary>
public partial class PlayerCircleVisual : Node2D
{
    private const float Radius = 16.0f;
    private static readonly Color FillColor = new(0.20f, 0.72f, 0.92f);
    private static readonly Color OutlineColor = new(0.78f, 0.94f, 1.0f);

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, Radius, FillColor);
        DrawArc(
            Vector2.Zero,
            Radius,
            0.0f,
            Mathf.Tau,
            48,
            OutlineColor,
            2.0f,
            true);
    }
}
