using Godot;

namespace Dev3.World;

/// <summary>
/// Detects nearby player bodies and emits an interaction request when E is pressed.
/// </summary>
public partial class InteractableObject : Area2D
{
    /// <summary>
    /// Raised when an overlapping body requests interaction with this object.
    /// </summary>
    [Signal]
    public delegate void InteractedEventHandler(Node2D actor);

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (!Input.IsActionJustPressed("interact"))
        {
            return;
        }

        foreach (Node2D body in GetOverlappingBodies())
        {
            EmitSignal(SignalName.Interacted, body);
            return;
        }
    }
}
