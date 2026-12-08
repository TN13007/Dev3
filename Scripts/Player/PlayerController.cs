using Dev3.World;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Reads player input and forwards movement, interaction and item-use requests.
/// </summary>
public partial class PlayerController : Node
{
    private PlayerMovement? _movement;
    private PlayerAim? _aim;
    private PlayerEquipment? _equipment;
    private Area2D? _interactionDetector;
    private Node2D? _actor;

    /// <summary>
    /// Supplies the dependencies selected by the player scene composition.
    /// </summary>
    /// <param name="actor">The player actor passed to interaction targets.</param>
    /// <param name="movement">The player's movement component.</param>
    /// <param name="aim">The component that owns the mech's facing direction.</param>
    /// <param name="equipment">The player's equipment component.</param>
    /// <param name="interactionDetector">The area used to find nearby interactables.</param>
    public void Initialize(
        Node2D actor,
        PlayerMovement movement,
        PlayerAim aim,
        PlayerEquipment equipment,
        Area2D interactionDetector)
    {
        _actor = actor;
        _movement = movement;
        _aim = aim;
        _equipment = equipment;
        _interactionDetector = interactionDetector;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_movement is null
            || _aim is null
            || _equipment is null
            || _interactionDetector is null
            || _actor is null)
        {
            return;
        }

        Vector2 direction = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down");

        _movement.SetDirections(direction, _aim.FacingDirection);

        if (Input.IsActionJustPressed("boost"))
        {
            _movement.SetBoostHeld(true);
            _movement.StartDash();
        }

        if (Input.IsActionJustReleased("boost"))
        {
            _movement.SetBoostHeld(false);
        }

        if (Input.IsActionJustPressed("interact"))
        {
            TryInteract();
        }

        if (Input.IsActionJustPressed("use"))
        {
            _equipment.Use();
        }
    }

    private void TryInteract()
    {
        Area2D? interactionDetector = _interactionDetector;
        Node2D? actor = _actor;

        if (interactionDetector is null || actor is null)
        {
            return;
        }

        foreach (Area2D area in interactionDetector.GetOverlappingAreas())
        {
            if (area is not InteractableObject interactable)
            {
                continue;
            }

            if (interactable.TryInteract(actor))
            {
                return;
            }
        }
    }
}
