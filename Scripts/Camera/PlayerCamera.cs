using Godot;

namespace Dev3.Camera;

/// <summary>
/// Owns the player's view composition and exposes its world-space reference frame.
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

    /// <summary>
    /// Gets the camera's forward direction in world space.
    /// </summary>
    public Vector2 ForwardDirection => ToWorldDirection(Vector2.Up);

    /// <inheritdoc/>
    public override void _Ready()
    {
        Position = new Vector2(0.0f, -PlayerScreenVerticalOffset);
        Offset = Vector2.Zero;
        IgnoreRotation = false;
        PositionSmoothingEnabled = false;
        MakeCurrent();
    }

    /// <summary>
    /// Converts a direction expressed in camera-local coordinates into world space.
    /// The returned vector is normalized when the input is non-zero.
    /// </summary>
    /// <param name="localDirection">A direction relative to the camera's orientation.</param>
    /// <returns>The equivalent normalized world-space direction.</returns>
    public Vector2 ToWorldDirection(Vector2 localDirection)
    {
        return localDirection.Rotated(GlobalRotation).LimitLength(1.0f);
    }
}
