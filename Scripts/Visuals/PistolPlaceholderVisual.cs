using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Draws a simple top-down pistol placeholder facing the positive X direction.
/// </summary>
public partial class PistolPlaceholderVisual : Node2D
{
    private static readonly Color SlideColor = new(0.19f, 0.22f, 0.26f);
    private static readonly Color SlideHighlight = new(0.48f, 0.54f, 0.60f);
    private static readonly Color GripColor = new(0.10f, 0.12f, 0.15f);
    private static readonly Color DetailColor = new(0.66f, 0.72f, 0.76f);

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawRect(new Rect2(2.0f, -3.5f, 25.0f, 7.0f), SlideColor);
        DrawRect(new Rect2(5.0f, -2.0f, 18.0f, 1.2f), SlideHighlight);
        DrawRect(new Rect2(7.0f, 2.0f, 8.0f, 10.0f), GripColor);
        DrawRect(new Rect2(8.0f, 3.0f, 5.0f, 1.2f), DetailColor);
        DrawRect(new Rect2(25.0f, -1.5f, 3.0f, 3.0f), GripColor);
    }
}
