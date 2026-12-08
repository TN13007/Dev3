namespace Dev3.Player;

/// <summary>
/// Exposes the player capability required to receive a pistol pickup.
/// </summary>
public interface IPistolPickupReceiver
{
    /// <summary>
    /// Attempts to equip the pistol.
    /// </summary>
    /// <returns>True when the pistol was equipped; otherwise, false.</returns>
    bool TryEquipPistol();
}
