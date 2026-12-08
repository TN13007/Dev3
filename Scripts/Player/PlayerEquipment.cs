using Godot;

namespace Dev3.Player;

/// <summary>
/// Tracks the currently equipped item and delegates use requests to it.
/// </summary>
public partial class PlayerEquipment : Node
{
    private readonly EquipmentState _equipmentState = new();
    private IEquipmentMount? _mount;

    /// <summary>
    /// Supplies the equipment mount owned by the player aim pivot.
    /// </summary>
    /// <param name="mount">The child component exposing the mounted item and its visuals.</param>
    public void Initialize(IEquipmentMount mount)
    {
        _mount = mount;
        _mount.SetEquippedVisualsVisible(false);
    }

    /// <summary>
    /// Equips the pistol if no item is currently equipped.
    /// </summary>
    /// <returns>True when the pistol was equipped; otherwise, false.</returns>
    public bool EquipPistol()
    {
        if (_mount is null || !_equipmentState.TryEquip(_mount.UsableItem))
        {
            return false;
        }

        _mount.SetEquippedVisualsVisible(true);
        return true;
    }

    /// <summary>
    /// Uses the currently equipped item when one is available.
    /// </summary>
    public void Use()
    {
        _equipmentState.Use();
    }
}
