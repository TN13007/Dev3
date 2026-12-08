using Dev3.Validation;
using Godot;

namespace Dev3.World;

/// <summary>
/// Exposes an interaction request and validates the actor at the acceptance boundary.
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
        if (!GameplayValueValidator.IsValidRadius(InteractionRadius))
        {
            GD.PushError(
                $"{nameof(InteractableObject)} at '{GetPath()}' has invalid InteractionRadius "
                + $"'{InteractionRadius}'. The radius must be a finite value greater than zero.");
            Monitoring = false;
            return;
        }

        CollisionShape2D? collisionShape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");

        if (collisionShape?.Shape is not CircleShape2D originalShape)
        {
            GD.PushError(
                $"{nameof(InteractableObject)} at '{GetPath()}' requires child 'CollisionShape2D' "
                + "with a CircleShape2D resource.");
            Monitoring = false;
            return;
        }

        CircleShape2D interactionShape = (CircleShape2D)originalShape.Duplicate();
        interactionShape.Radius = InteractionRadius;
        collisionShape.Shape = interactionShape;
    }

    /// <summary>
    /// Attempts interaction and emits the request only when the actor is still in range.
    /// </summary>
    /// <param name="actor">The actor requesting the interaction.</param>
    /// <returns>True when the request was accepted; otherwise, false.</returns>
    public bool TryInteract(Node2D actor)
    {
        if (actor is not PhysicsBody2D body || !OverlapsBody(body))
        {
            return false;
        }

        EmitSignal(SignalName.Interacted, actor);
        return true;
    }
}
