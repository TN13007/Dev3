using Godot;
using Dev3.World;

namespace Dev3.Player;

/// <summary>
/// Reads player input and forwards movement, interaction and item-use requests.
/// </summary>
public partial class PlayerController : Node
{
    private PlayerMovement _movement = null!;
    private PlayerEquipment _equipment = null!;
    private Area2D _interactionDetector = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _movement = GetNode<PlayerMovement>("../PlayerMovement");
        _equipment = GetNode<PlayerEquipment>("../PlayerEquipment");
        _interactionDetector = GetNode<Area2D>("../InteractionDetector");
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down");

        _movement.SetDirection(direction);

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
        foreach (Area2D area in _interactionDetector.GetOverlappingAreas())
        {
            if (area is not InteractableObject interactable)
            {
                continue;
            }

            interactable.Interact(GetParent<Node2D>());
            return;
        }
    }
}
