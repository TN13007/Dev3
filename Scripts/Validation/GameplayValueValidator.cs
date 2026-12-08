namespace Dev3.Validation;

/// <summary>
/// Validates finite gameplay values at the boundary where configuration enters runtime behavior.
/// </summary>
public static class GameplayValueValidator
{
    /// <summary>
    /// Determines whether a speed is finite and non-negative.
    /// </summary>
    /// <param name="speed">The speed to validate.</param>
    /// <returns>True when the speed can be used safely; otherwise, false.</returns>
    public static bool IsValidSpeed(float speed)
    {
        return float.IsFinite(speed) && speed >= 0.0f;
    }

    /// <summary>
    /// Determines whether a radius is finite and greater than zero.
    /// </summary>
    /// <param name="radius">The radius to validate.</param>
    /// <returns>True when the radius can define a valid interaction area; otherwise, false.</returns>
    public static bool IsValidRadius(float radius)
    {
        return float.IsFinite(radius) && radius > 0.0f;
    }
}
