using Dev3.Player;
using Godot;

namespace Dev3.World;

/// <summary>
/// Handles the pistol-specific result when the reusable interaction area is activated.
/// </summary>
public partial class PistolPickup : Node2D
{
    private InteractableObject? _interactionArea;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _interactionArea = GetNodeOrNull<InteractableObject>("InteractionArea");

        if (_interactionArea is null)
        {
            GD.PushError(
                $"{nameof(PistolPickup)} at '{GetPath()}' requires child 'InteractionArea' "
                + $"of type {nameof(InteractableObject)}.");
            return;
        }

        _interactionArea.Interacted += OnInteracted;
    }

    private void OnInteracted(Node2D actor)
    {
        if (actor is not IPistolPickupReceiver receiver || !receiver.TryEquipPistol())
        {
            return;
        }

        QueueFree();
    }
}
