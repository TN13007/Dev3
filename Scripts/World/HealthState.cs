namespace Dev3.World;

/// <summary>
/// Stores health and enforces damage boundaries without depending on Godot nodes.
/// </summary>
public sealed class HealthState
{
    /// <summary>
    /// Creates a health state with a positive starting value.
    /// </summary>
    /// <param name="maximumHealth">The initial and maximum health value.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when maximum health is not positive.</exception>
    public HealthState(int maximumHealth)
    {
        if (maximumHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumHealth),
                maximumHealth,
                "Maximum health must be greater than zero.");
        }

        MaximumHealth = maximumHealth;
        CurrentHealth = maximumHealth;
    }

    /// <summary>
    /// Gets the maximum health assigned at construction.
    /// </summary>
    public int MaximumHealth { get; }

    /// <summary>
    /// Gets the current health.
    /// </summary>
    public int CurrentHealth { get; private set; }

    /// <summary>
    /// Gets whether this target has no health remaining.
    /// </summary>
    public bool IsDefeated => CurrentHealth == 0;

    /// <summary>
    /// Applies a positive damage amount, clamping health at zero.
    /// </summary>
    /// <param name="damage">The requested damage amount.</param>
    /// <returns>True when damage was applied; otherwise, false.</returns>
    public bool TryApplyDamage(int damage)
    {
        if (damage <= 0 || IsDefeated)
        {
            return false;
        }

        CurrentHealth = damage >= CurrentHealth
            ? 0
            : CurrentHealth - damage;

        return true;
    }
}
