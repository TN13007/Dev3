using Godot;

namespace Dev3.Player;

/// <summary>
/// Immutable snapshot of movement intent translated into world space.
/// </summary>
public readonly struct PlayerMovementInput
{
    /// <summary>
    /// Gets the requested movement direction in world space.
    /// A zero vector means there is no directional movement input.
    /// </summary>
    public Vector2 MovementDirection { get; }

    /// <summary>
    /// Gets the camera's forward direction in world space.
    /// </summary>
    public Vector2 CameraForward { get; }

    /// <summary>
    /// Gets whether a new dash press occurred in this input snapshot.
    /// </summary>
    public bool DashPressed { get; }

    /// <summary>
    /// Gets whether the boost action is currently held.
    /// </summary>
    public bool BoostHeld { get; }

    /// <summary>
    /// Creates a movement input snapshot.
    /// </summary>
    /// <param name="movementDirection">Requested movement direction in world space.</param>
    /// <param name="cameraForward">Camera forward direction in world space.</param>
    /// <param name="dashPressed">Whether dash was newly pressed.</param>
    /// <param name="boostHeld">Whether boost is currently held.</param>
    public PlayerMovementInput(
        Vector2 movementDirection,
        Vector2 cameraForward,
        bool dashPressed,
        bool boostHeld)
    {
        MovementDirection = movementDirection.LimitLength(1.0f);
        CameraForward = cameraForward.LimitLength(1.0f);
        DashPressed = dashPressed;
        BoostHeld = boostHeld;
    }
}
