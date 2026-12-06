using Godot;
using Dev3.World;

namespace Dev3.Player;

/// <summary>
/// Owns the pistol's hitscan firing behavior and muzzle flash.
/// </summary>
public partial class Pistol : Node2D
{
    private RayCast2D _shotRay = null!;
    private MuzzleFlash _muzzleFlash = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _shotRay = GetNode<RayCast2D>("ShotRay");
        _muzzleFlash = GetNode<MuzzleFlash>("MuzzleFlash");

        CollisionObject2D player = GetParent().GetParent<CollisionObject2D>();
        _shotRay.AddException(player);
    }

    /// <summary>
    /// Fires one hitscan shot and applies damage to an enemy hit by the ray.
    /// </summary>
    public void Use()
    {
        _shotRay.ForceRaycastUpdate();
        _muzzleFlash.Play();

        if (_shotRay.GetCollider() is Enemy enemy)
        {
            enemy.TakeDamage(1);
        }
    }
}
