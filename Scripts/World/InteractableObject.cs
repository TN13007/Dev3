using Godot;

namespace Dev3.World;

/// <summary>
/// Detects nearby player bodies and emits an interaction request when E is pressed.
/// </summary>
public partial class InteractableObject : Area2D
{
    /// <summary>
    /// Gets or sets the radius in which this object can be interacted with.
    /// </summary>
    [Export(PropertyHint.Range, "1,256,1")]
    public float InteractionRadius { get; set; } = 36.0f;

    /// <summary>
    /// Raised when an overlapping body requests interaction with this object.
    /// </summary>
    [Signal]
    public delegate void InteractedEventHandler(Node2D actor);

    /// <inheritdoc/>
    public override void _Ready()
    {
        CollisionShape2D collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
        CircleShape2D interactionShape = (CircleShape2D)collisionShape.Shape!.Duplicate();
        interactionShape.Radius = InteractionRadius;
        collisionShape.Shape = interactionShape;
    }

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
