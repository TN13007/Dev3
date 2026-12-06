using Godot;

namespace Dev3.Player;

/// <summary>
/// Tracks the currently equipped item and delegates use requests to it.
/// </summary>
public partial class PlayerEquipment : Node
{
    private Pistol _pistol = null!;
    private IUsable? _currentItem;
    private Node2D _leftHand = null!;
    private Node2D _rightHand = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _pistol = GetNode<Pistol>("../AimPivot/Pistol");
        _leftHand = GetNode<Node2D>("../AimPivot/LeftHand");
        _rightHand = GetNode<Node2D>("../AimPivot/RightHand");

        SetHeldVisualsVisible(false);
    }

    /// <summary>
    /// Equips the pistol if no item is currently equipped.
    /// </summary>
    /// <returns>True when the pistol was equipped; otherwise, false.</returns>
    public bool EquipPistol()
    {
        if (_currentItem is not null)
        {
            return false;
        }

        _currentItem = _pistol;
        SetHeldVisualsVisible(true);
        return true;
    }

    /// <summary>
    /// Uses the currently equipped item when one is available.
    /// </summary>
    public void Use()
    {
        _currentItem?.Use();
    }

    private void SetHeldVisualsVisible(bool visible)
    {
        _pistol.Visible = visible;
        _leftHand.Visible = visible;
        _rightHand.Visible = visible;
    }
}
