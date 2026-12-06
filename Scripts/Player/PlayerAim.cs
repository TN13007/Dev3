using Godot;

namespace Dev3.Player;

/// <summary>
/// Rotates the player's hand pivot toward the mouse cursor.
/// </summary>
public partial class PlayerAim : Node2D
{
    private const float MinimumAimDistanceSquared = 4.0f;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Vector2 aimDirection = GetGlobalMousePosition() - GlobalPosition;

        if (aimDirection.LengthSquared() <= MinimumAimDistanceSquared)
        {
            return;
        }

        GlobalRotation = aimDirection.Angle();
    }
}
