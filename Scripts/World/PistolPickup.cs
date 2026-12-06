using Godot;
using Dev3.Player;

namespace Dev3.World;

/// <summary>
/// Handles the pistol-specific result when the reusable interaction area is activated.
/// </summary>
public partial class PistolPickup : Node2D
{
    private InteractableObject _interactionArea = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _interactionArea = GetNode<InteractableObject>("InteractionArea");
        _interactionArea.Interacted += OnInteracted;
    }

    private void OnInteracted(Node2D actor)
    {
        PlayerEquipment? equipment = actor.GetNodeOrNull<PlayerEquipment>("PlayerEquipment");

        if (equipment is null || !equipment.EquipPistol())
        {
            return;
        }

        QueueFree();
    }
}
