using Godot;
using Dev3.Player;

namespace Dev3.World;

/// <summary>
/// Allows the player to collect this pistol by pressing the interact action nearby.
/// </summary>
public partial class PistolPickup : Area2D
{
    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (!Input.IsActionJustPressed("interact"))
        {
            return;
        }

        foreach (Node2D body in GetOverlappingBodies())
        {
            PlayerEquipment? equipment = body.GetNodeOrNull<PlayerEquipment>("PlayerEquipment");

            if (equipment is null || !equipment.EquipPistol())
            {
                continue;
            }

            QueueFree();
            return;
        }
    }
}
