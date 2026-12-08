using Dev3.Player;
using Xunit;

namespace Dev3.Tests;

public sealed class EquipmentStateTests
{
    [Fact]
    public void TryEquip_EquipsFirstItem()
    {
        EquipmentState equipment = new();
        FakeUsable item = new();

        bool equipped = equipment.TryEquip(item);

        Assert.True(equipped);
        Assert.True(equipment.HasEquippedItem);
    }

    [Fact]
    public void TryEquip_RejectsNullAndConflictingItems()
    {
        EquipmentState equipment = new();
        FakeUsable first = new();
        FakeUsable second = new();

        Assert.False(equipment.TryEquip(null));
        Assert.True(equipment.TryEquip(first));
        Assert.False(equipment.TryEquip(second));
    }

    [Fact]
    public void Use_OnlyUsesTheEquippedItem()
    {
        EquipmentState equipment = new();
        FakeUsable equipped = new();
        FakeUsable rejected = new();
        equipment.TryEquip(equipped);
        equipment.TryEquip(rejected);

        equipment.Use();

        Assert.Equal(1, equipped.UseCount);
        Assert.Equal(0, rejected.UseCount);
    }

    [Fact]
    public void Use_DoesNothingWhenNoItemIsEquipped()
    {
        EquipmentState equipment = new();

        equipment.Use();

        Assert.False(equipment.HasEquippedItem);
    }

    private sealed class FakeUsable : IUsable
    {
        public int UseCount { get; private set; }

        public void Use()
        {
            UseCount++;
        }
    }
}
