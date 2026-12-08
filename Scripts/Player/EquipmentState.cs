namespace Dev3.Player;

/// <summary>
/// Tracks one equipped usable item and forwards use requests to it.
/// </summary>
public sealed class EquipmentState
{
    private IUsable? _currentItem;

    /// <summary>
    /// Gets whether an item is currently equipped.
    /// </summary>
    public bool HasEquippedItem => _currentItem is not null;

    /// <summary>
    /// Attempts to equip an item when the equipment slot is empty.
    /// </summary>
    /// <param name="item">The item to equip.</param>
    /// <returns>True when the item was equipped; otherwise, false.</returns>
    public bool TryEquip(IUsable? item)
    {
        if (item is null || _currentItem is not null)
        {
            return false;
        }

        _currentItem = item;
        return true;
    }

    /// <summary>
    /// Uses the equipped item when one is available.
    /// </summary>
    public void Use()
    {
        _currentItem?.Use();
    }
}
