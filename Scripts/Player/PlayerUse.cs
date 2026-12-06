using Godot;

namespace Dev3.Player;

/// <summary>
/// Forwards the player's use input to the currently equipped item.
/// </summary>
public partial class PlayerUse : Node
{
    private PlayerEquipment _equipment = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _equipment = GetNode<PlayerEquipment>("../PlayerEquipment");
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("use"))
        {
            _equipment.Use();
        }
    }
}
