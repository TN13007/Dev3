using Godot;

namespace Dev3.Camera;

/// <summary>
/// Follows the player and inherits its rotation without reading mouse input.
/// </summary>
public partial class PlayerCamera : Camera2D
{
    /// <summary>
    /// Vertical screen-space distance between the player and the viewport center.
    /// The player appears this many pixels below the center of the screen.
    /// </summary>
    [ExportGroup("Screen Composition")]
    [Export(PropertyHint.Range, "0, 320, 8")]
    public float PlayerScreenVerticalOffset { get; set; } = 180.0f;

    /// <inheritdoc/>
    public override void _Ready()
    {
        Position = new Vector2(0.0f, -PlayerScreenVerticalOffset);
        Offset = Vector2.Zero;
        IgnoreRotation = false;
        PositionSmoothingEnabled = false;
        MakeCurrent();
    }
}
