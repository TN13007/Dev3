using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Draws a configurable circular placeholder for an actor or actor detail.
/// </summary>
public partial class CirclePlaceholderVisual : Node2D
{
    /// <summary>
    /// Gets or sets the circle radius in pixels.
    /// </summary>
    [Export]
    public float Radius { get; set; } = 16.0f;

    /// <summary>
    /// Gets or sets the circle fill color.
    /// </summary>
    [Export]
    public Color FillColor { get; set; } = new(0.20f, 0.72f, 0.92f);

    /// <summary>
    /// Gets or sets the circle outline color.
    /// </summary>
    [Export]
    public Color OutlineColor { get; set; } = new(0.78f, 0.94f, 1.0f);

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
