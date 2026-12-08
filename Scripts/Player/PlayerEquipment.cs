using Godot;

namespace Dev3.Player;

/// <summary>
/// Tracks the currently equipped item and delegates use requests to it.
/// </summary>
public partial class PlayerEquipment : Node
{
    private readonly EquipmentState _equipmentState = new();
    private Pistol? _pistol;
    private Node2D? _leftHand;
    private Node2D? _rightHand;

    /// <summary>
    /// Supplies the pistol and held visuals owned by the player scene.
    /// </summary>
    /// <param name="pistol">The pistol item.</param>
    /// <param name="leftHand">The left-hand visual.</param>
    /// <param name="rightHand">The right-hand visual.</param>
    public void Initialize(Pistol pistol, Node2D leftHand, Node2D rightHand)
    {
        _pistol = pistol;
        _leftHand = leftHand;
        _rightHand = rightHand;
        SetHeldVisualsVisible(false);
    }

    /// <summary>
    /// Equips the pistol if no item is currently equipped.
    /// </summary>
    /// <returns>True when the pistol was equipped; otherwise, false.</returns>
    public bool EquipPistol()
    {
        if (_pistol is null || !_equipmentState.TryEquip(_pistol))
        {
            return false;
        }

        SetHeldVisualsVisible(true);
        return true;
    }

    /// <summary>
    /// Uses the currently equipped item when one is available.
    /// </summary>
    public void Use()
    {
        _equipmentState.Use();
    }

    private void SetHeldVisualsVisible(bool visible)
    {
        if (_pistol is null || _leftHand is null || _rightHand is null)
        {
            return;
        }

        _pistol.Visible = visible;
        _leftHand.Visible = visible;
        _rightHand.Visible = visible;
    }
}
