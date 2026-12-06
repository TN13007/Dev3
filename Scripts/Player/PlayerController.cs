using Godot;

namespace Dev3.Player;

/// <summary>
/// Reads player movement input and forwards it to the movement component.
/// </summary>
public partial class PlayerController : Node
{
    private PlayerMovement _movement = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _movement = GetNode<PlayerMovement>("../PlayerMovement");
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down");

        _movement.SetDirection(direction);
    }
}
