using Godot;
using Dev3.World;

namespace Dev3.Player;

/// <summary>
/// Performs a hitscan shot when the equipped pistol is fired.
/// </summary>
public partial class PlayerShooting : Node
{
    private PlayerEquipment _equipment = null!;
    private RayCast2D _shotRay = null!;
    private MuzzleFlash _muzzleFlash = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _equipment = GetNode<PlayerEquipment>("../PlayerEquipment");
        _shotRay = GetNode<RayCast2D>("../AimPivot/ShotRay");
        _muzzleFlash = GetNode<MuzzleFlash>("../AimPivot/MuzzleFlash");
        _shotRay.AddException(GetParent<CollisionObject2D>());
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (!Input.IsActionJustPressed("shoot") || !_equipment.HasPistol)
        {
            return;
        }

        _shotRay.ForceRaycastUpdate();
        _muzzleFlash.Play();

        if (_shotRay.GetCollider() is Enemy enemy)
        {
            enemy.TakeDamage(1);
        }
    }
}
