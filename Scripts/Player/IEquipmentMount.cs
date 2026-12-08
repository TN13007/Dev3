namespace Dev3.Player;

/// <summary>
/// Exposes the equipment slot and visuals owned by a player aim pivot.
/// </summary>
public interface IEquipmentMount
{
    /// <summary>
    /// Gets the usable item attached to this mount, when available.
    /// </summary>
    IUsable? UsableItem { get; }

    /// <summary>
    /// Shows or hides the visuals associated with the mounted item.
    /// </summary>
    /// <param name="visible">Whether the mounted item visuals should be visible.</param>
    void SetEquippedVisualsVisible(bool visible);
}
