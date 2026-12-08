using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Draws a vertical reference line through the center of the screen.
/// </summary>
public partial class ScreenCenterGuide : Node2D
{
    private static readonly Color GuideColor = new(0.25f, 0.85f, 1.0f, 0.55f);
    private Vector2 _lastViewportSize;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _lastViewportSize = GetViewportRect().Size;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Vector2 viewportSize = GetViewportRect().Size;

        if (viewportSize == _lastViewportSize)
        {
            return;
        }

        _lastViewportSize = viewportSize;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Vector2 viewportSize = GetViewportRect().Size;
        float centerX = viewportSize.X * 0.5f;

        DrawLine(
            new Vector2(centerX, 0.0f),
            new Vector2(centerX, viewportSize.Y),
            GuideColor,
            1.0f,
            true);
    }
}
