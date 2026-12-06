using Godot;

namespace Dev3.Player;

/// <summary>
/// Tracks the player's simple weapon state and controls its held visuals.
/// </summary>
public partial class PlayerEquipment : Node
{
    private Node2D _pistolVisual = null!;
    private Node2D _leftHand = null!;
    private Node2D _rightHand = null!;

    /// <summary>
    /// Gets whether the player has collected the pistol.
    /// </summary>
    public bool HasPistol { get; private set; }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _pistolVisual = GetNode<Node2D>("../AimPivot/PistolVisual");
        _leftHand = GetNode<Node2D>("../AimPivot/LeftHand");
        _rightHand = GetNode<Node2D>("../AimPivot/RightHand");

        SetHeldVisualsVisible(false);
    }

    /// <summary>
    /// Equips the pistol if the player does not already have it.
    /// </summary>
    /// <returns>True when the pistol was equipped; otherwise, false.</returns>
    public bool EquipPistol()
    {
        if (HasPistol)
        {
            return false;
        }

        HasPistol = true;
        SetHeldVisualsVisible(true);
        return true;
    }

    private void SetHeldVisualsVisible(bool visible)
    {
        _pistolVisual.Visible = visible;
        _leftHand.Visible = visible;
        _rightHand.Visible = visible;
    }
}
