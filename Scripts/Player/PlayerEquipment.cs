using Godot;

namespace Dev3.Player;

/// <summary>
/// Tracks the player's equipped pistol and delegates item use to it.
/// </summary>
public partial class PlayerEquipment : Node
{
    private Pistol _pistol = null!;
    private Node2D _leftHand = null!;
    private Node2D _rightHand = null!;

    /// <summary>
    /// Gets whether the player has collected the pistol.
    /// </summary>
    public bool HasPistol { get; private set; }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _pistol = GetNode<Pistol>("../AimPivot/Pistol");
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

    /// <summary>
    /// Uses the currently equipped item when one is available.
    /// </summary>
    public void Use()
    {
        if (!HasPistol)
        {
            return;
        }

        _pistol.Use();
    }

    private void SetHeldVisualsVisible(bool visible)
    {
        _pistol.Visible = visible;
        _leftHand.Visible = visible;
        _rightHand.Visible = visible;
    }
}
