using Dev3.Player;
using Godot;

namespace Dev3.Composition;

/// <summary>
/// Composes the player scene and supplies its cross-component dependencies.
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
        Pistol? pistol = GetRequiredChild<Pistol>("AimPivot/Pistol");
        Node2D? leftHand = GetRequiredChild<Node2D>("AimPivot/LeftHand");
        Node2D? rightHand = GetRequiredChild<Node2D>("AimPivot/RightHand");

        if (controller is null
            || movement is null
            || _equipment is null
            || interactionDetector is null
            || pistol is null
            || leftHand is null
            || rightHand is null)
        {
            return;
        }

        movement.Initialize(this);
        _equipment.Initialize(pistol, leftHand, rightHand);
        pistol.Initialize(this);
        controller.Initialize(this, movement, _equipment, interactionDetector);
    }

    /// <inheritdoc/>
    public bool TryEquipPistol()
    {
        return _equipment is not null && _equipment.EquipPistol();
    }

    private T? GetRequiredChild<T>(string path) where T : Node
    {
        T? child = GetNodeOrNull<T>(path);

        if (child is null)
        {
            GD.PushError(
                $"{nameof(PlayerComposition)} at '{GetPath()}' requires '{path}' "
                + $"to be a child dependency of type {typeof(T).Name}.");
        }

        return child;
    }
}
