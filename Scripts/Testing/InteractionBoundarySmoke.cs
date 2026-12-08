using System.Threading.Tasks;
using Dev3.World;
using Godot;

namespace Dev3.Testing;

/// <summary>
/// Runs a small headless physics smoke test for the interaction acceptance boundary.
/// </summary>
public partial class InteractionBoundarySmoke : Node2D
{
    private int _interactionCount;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _ = RunSmokeTestAsync();
    }

    private async Task RunSmokeTestAsync()
    {
        InteractableObject interactable = CreateInteractable();
        AddChild(interactable);
        interactable.Interacted += OnInteracted;

        CharacterBody2D actor = CreateActor();
        actor.Position = new Vector2(100.0f, 0.0f);
        AddChild(actor);

        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

        bool outsideWasRejected = !interactable.TryInteract(actor);
        actor.Position = Vector2.Zero;

        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

        int nearbyBodyCount = interactable.GetOverlappingBodies().Count;
        bool nearbyWasAccepted = interactable.TryInteract(actor);
        Node2D invalidActor = new();
        AddChild(invalidActor);
        bool nonPhysicsActorWasRejected = !interactable.TryInteract(invalidActor);

        actor.Position = new Vector2(100.0f, 0.0f);
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

        bool movedOutsideWasRejected = !interactable.TryInteract(actor);
        bool signalCountWasCorrect = _interactionCount == 1;

        if (!outsideWasRejected
            || !nearbyWasAccepted
            || !nonPhysicsActorWasRejected
            || !movedOutsideWasRejected
            || !signalCountWasCorrect)
        {
            GD.PushError(
                "Interaction boundary smoke test failed. "
                + $"Outside rejected: {outsideWasRejected}; "
                + $"nearby accepted: {nearbyWasAccepted}; "
                + $"non-physics actor rejected: {nonPhysicsActorWasRejected}; "
                + $"moved outside rejected: {movedOutsideWasRejected}; "
                + $"overlapping bodies: {nearbyBodyCount}; "
                + $"signal count: {_interactionCount}.");
            GetTree().Quit(1);
            return;
        }

        GD.Print("INTERACTION_BOUNDARY_SMOKE_PASSED");
        GetTree().Quit();
    }

    private InteractableObject CreateInteractable()
    {
        InteractableObject interactable = new()
        {
            Name = "InteractableObject",
            CollisionLayer = 2,
            CollisionMask = 1,
            InteractionRadius = 36.0f
        };

        CircleShape2D shape = new();
        shape.Radius = 36.0f;

        CollisionShape2D collisionShape = new();
        collisionShape.Name = "CollisionShape2D";
        collisionShape.Shape = shape;
        interactable.AddChild(collisionShape);

        return interactable;
    }

    private CharacterBody2D CreateActor()
    {
        CharacterBody2D actor = new()
        {
            Name = "TestActor",
            CollisionLayer = 1,
            CollisionMask = 0,
            MotionMode = CharacterBody2D.MotionModeEnum.Floating
        };

        CircleShape2D shape = new();
        shape.Radius = 4.0f;

        CollisionShape2D collisionShape = new();
        collisionShape.Name = "CollisionShape2D";
        collisionShape.Shape = shape;
        actor.AddChild(collisionShape);

        return actor;
    }

    private void OnInteracted(Node2D actor)
    {
        _interactionCount++;
    }
}
