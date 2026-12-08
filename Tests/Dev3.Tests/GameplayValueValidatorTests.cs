using Dev3.Validation;
using Xunit;

namespace Dev3.Tests;

public sealed class GameplayValueValidatorTests
{
    [Theory]
    [InlineData(0.0f, true)]
    [InlineData(1.0f, true)]
    [InlineData(-0.1f, false)]
    public void IsValidSpeed_AcceptsOnlyFiniteNonNegativeValues(float speed, bool expected)
    {
        Assert.Equal(expected, GameplayValueValidator.IsValidSpeed(speed));
    }

    [Fact]
    public void IsValidSpeed_RejectsNonFiniteValues()
    {
        Assert.False(GameplayValueValidator.IsValidSpeed(float.NaN));
        Assert.False(GameplayValueValidator.IsValidSpeed(float.PositiveInfinity));
        Assert.False(GameplayValueValidator.IsValidSpeed(float.NegativeInfinity));
    }

    [Theory]
    [InlineData(0.0f, false)]
    [InlineData(0.1f, true)]
    [InlineData(36.0f, true)]
    [InlineData(-0.1f, false)]
    public void IsValidRadius_AcceptsOnlyFinitePositiveValues(float radius, bool expected)
    {
        Assert.Equal(expected, GameplayValueValidator.IsValidRadius(radius));
    }

    [Fact]
    public void IsValidRadius_RejectsNonFiniteValues()
    {
        Assert.False(GameplayValueValidator.IsValidRadius(float.NaN));
        Assert.False(GameplayValueValidator.IsValidRadius(float.PositiveInfinity));
        Assert.False(GameplayValueValidator.IsValidRadius(float.NegativeInfinity));
    }
}
