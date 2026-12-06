using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Draws a simple top-down pistol placeholder facing the positive X direction.
/// </summary>
public partial class PistolPlaceholderVisual : Node2D
{
    private static readonly Color SlideColor = new(0.18f, 0.21f, 0.25f);
    private static readonly Color SlideHighlight = new(0.55f, 0.62f, 0.68f);
    private static readonly Color GripColor = new(0.08f, 0.10f, 0.13f);
    private static readonly Color GripHighlight = new(0.30f, 0.35f, 0.39f);
    private static readonly Color OutlineColor = new(0.035f, 0.045f, 0.055f);

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawRect(new Rect2(0.0f, -3.5f, 29.0f, 7.0f), SlideColor);
        DrawRect(new Rect2(3.0f, -2.3f, 21.0f, 1.1f), SlideHighlight);
        DrawRect(new Rect2(26.0f, -2.0f, 3.0f, 4.0f), OutlineColor);

        Vector2[] gripPoints =
        [
            new Vector2(7.0f, 3.5f),
            new Vector2(17.0f, 3.5f),
            new Vector2(14.0f, 14.0f),
            new Vector2(5.0f, 12.0f)
        ];

        DrawColoredPolygon(gripPoints, GripColor);
        DrawPolyline(
            [.. gripPoints, gripPoints[0]],
            OutlineColor,
            1.2f);

        DrawLine(new Vector2(8.0f, 6.0f), new Vector2(7.0f, 10.5f), GripHighlight, 1.2f);
    }
}
