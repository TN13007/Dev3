using Godot;

namespace Dev3.Arena;

/// <summary>
/// Draws a simple bounded arena and a subtle grid for movement testing.
/// </summary>
public partial class ArenaVisual : Node2D
{
    private const float HalfWidth = 900.0f;
    private const float HalfHeight = 500.0f;
    private const float GridSpacing = 64.0f;

    private static readonly Color FloorColor = new(0.075f, 0.088f, 0.105f);
    private static readonly Color GridColor = new(0.12f, 0.14f, 0.16f);
    private static readonly Color BorderColor = new(0.34f, 0.40f, 0.46f);

    /// <inheritdoc/>
    public override void _Draw()
    {
        Rect2 arena = new(
            new Vector2(-HalfWidth, -HalfHeight),
            new Vector2(HalfWidth * 2.0f, HalfHeight * 2.0f));

        DrawRect(arena, FloorColor, true);

        for (float x = -HalfWidth; x <= HalfWidth; x += GridSpacing)
        {
            DrawLine(
                new Vector2(x, -HalfHeight),
                new Vector2(x, HalfHeight),
                GridColor,
                1.0f);
        }

        for (float y = -HalfHeight; y <= HalfHeight; y += GridSpacing)
        {
            DrawLine(
                new Vector2(-HalfWidth, y),
                new Vector2(HalfWidth, y),
                GridColor,
                1.0f);
        }

        DrawRect(arena, BorderColor, false, 3.0f);
    }
}
