using Dev3.Player;
using Godot;

namespace Dev3.Composition;

/// <summary>
/// Composes the player's direct child components without reaching into their subtrees.
/// </summary>
public partial class PlayerComposition : CharacterBody2D, IPistolPickupReceiver
{
    private PlayerEquipment? _equipment;

    /// <inheritdoc/>
    public override void _Ready()
    {
        PlayerController? controller = GetRequiredChild<PlayerController>("PlayerController");
        PlayerMovement? movement = GetRequiredChild<PlayerMovement>("PlayerMovement");
        _equipment = GetRequiredChild<PlayerEquipment>("PlayerEquipment");
        Area2D? interactionDetector = GetRequiredChild<Area2D>("InteractionDetector");
        PlayerAim? aimPivot = GetRequiredChild<PlayerAim>("AimPivot");

        if (controller is null
            || movement is null
            || _equipment is null
            || interactionDetector is null
            || aimPivot is null)
        {
            return;
        }

        movement.Initialize(this);
        aimPivot.Initialize(this);
        _equipment.Initialize(aimPivot);
        controller.Initialize(this, movement, aimPivot, _equipment, interactionDetector);
    }

    /// <inheritdoc/>
    public bool TryEquipPistol()
    {
        return _equipment is not null && _equipment.EquipPistol();
    }

    private T? GetRequiredChild<T>(string childName) where T : Node
    {
        T? child = GetNodeOrNull<T>(childName);

        if (child is null)
        {
            GD.PushError(
                $"{nameof(PlayerComposition)} at '{GetPath()}' requires direct child '{childName}' "
                + $"of type {typeof(T).Name}.");
        }

        return child;
    }
}
