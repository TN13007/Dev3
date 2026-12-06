using Godot;

namespace Dev3.Camera;

/// <summary>
/// Keeps the camera on the player and smoothly offsets the view toward the mouse.
/// </summary>
public partial class MouseOffsetCamera : Camera2D
{
    /// <summary>
    /// Gets or sets the maximum camera offset in pixels.
    /// </summary>
    [Export(PropertyHint.Range, "0, 400, 1")]
    public float MaxOffsetPixels { get; set; } = 150.0f;

    /// <summary>
    /// Gets or sets the camera offset interpolation sharpness.
    /// </summary>
    [Export(PropertyHint.Range, "0.1, 20, 0.1")]
    public float FollowSharpness { get; set; } = 7.0f;

    /// <inheritdoc/>
    public override void _Ready()
    {
        MakeCurrent();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Vector2 viewportCenter = GetViewportRect().Size * 0.5f;
        Vector2 mouseDisplacement = GetViewport().GetMousePosition() - viewportCenter;
        Vector2 targetOffset = mouseDisplacement.LimitLength(MaxOffsetPixels);
        float interpolation = 1.0f - Mathf.Exp(-FollowSharpness * (float)delta);

        Offset = Offset.Lerp(targetOffset, interpolation);
    }
}
