using Dev3.World;
using Xunit;

namespace Dev3.Tests;

public sealed class HealthStateTests
{
    [Fact]
    public void Constructor_InitializesCurrentHealthToMaximumHealth()
    {
        HealthState health = new(3);

        Assert.Equal(3, health.MaximumHealth);
        Assert.Equal(3, health.CurrentHealth);
        Assert.False(health.IsDefeated);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveMaximumHealth(int maximumHealth)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new HealthState(maximumHealth));
    }

    [Fact]
    public void TryApplyDamage_ReducesHealthByRequestedAmount()
    {
        HealthState health = new(3);

        bool applied = health.TryApplyDamage(1);

        Assert.True(applied);
        Assert.Equal(2, health.CurrentHealth);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TryApplyDamage_IgnoresNonPositiveDamage(int damage)
    {
        HealthState health = new(3);

        bool applied = health.TryApplyDamage(damage);

        Assert.False(applied);
        Assert.Equal(3, health.CurrentHealth);
    }

    [Fact]
    public void TryApplyDamage_ClampsOverkillToZero()
    {
        HealthState health = new(3);

        bool applied = health.TryApplyDamage(10);

        Assert.True(applied);
        Assert.Equal(0, health.CurrentHealth);
        Assert.True(health.IsDefeated);
    }

    [Fact]
    public void TryApplyDamage_DoesNotChangeDefeatedHealth()
    {
        HealthState health = new(1);
        health.TryApplyDamage(1);

        bool applied = health.TryApplyDamage(1);

        Assert.False(applied);
        Assert.Equal(0, health.CurrentHealth);
    }
}
