using Godot;

namespace Dev3.Camera;

/// <summary>
/// Follows the player at a fixed offset without inheriting its rotation or reading mouse input.
/// </summary>
public partial class PlayerCamera : Camera2D
{
    /// <inheritdoc/>
    public override void _Ready()
    {
        Position = Vector2.Zero;
        Offset = Vector2.Zero;
        IgnoreRotation = true;
        PositionSmoothingEnabled = false;
        MakeCurrent();
    }
}
