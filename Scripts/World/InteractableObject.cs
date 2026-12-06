using Godot;

namespace Dev3.World;

/// <summary>
/// Exposes an interaction request for nearby player-controlled actors.
/// </summary>
public partial class InteractableObject : Area2D
{
    /// <summary>
    /// Gets or sets the radius in which this object can be interacted with.
    /// </summary>
    [Export(PropertyHint.Range, "1,256,1")]
    public float InteractionRadius { get; set; } = 36.0f;

    /// <summary>
    /// Raised when an actor requests interaction with this object.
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

    /// <summary>
    /// Requests interaction with this object on behalf of an actor.
    /// </summary>
    /// <param name="actor">The actor requesting the interaction.</param>
    public void Interact(Node2D actor)
    {
        EmitSignal(SignalName.Interacted, actor);
    }
}
