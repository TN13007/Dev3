namespace Dev3.World;

/// <summary>
/// Represents an object that can receive damage without exposing its concrete type.
/// </summary>
public interface IDamageReceiver
{
    /// <summary>
    /// Applies damage to the receiver.
    /// </summary>
    /// <param name="damage">The positive amount of damage requested.</param>
    void TakeDamage(int damage);
}
