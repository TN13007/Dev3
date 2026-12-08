using Dev3.World;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Owns the pistol's hitscan firing behavior and muzzle flash.
/// </summary>
public partial class Pistol : Node2D, IUsable
{
    private RayCast2D? _shotRay;
    private MuzzleFlash? _muzzleFlash;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _shotRay = GetNodeOrNull<RayCast2D>("ShotRay");
        _muzzleFlash = GetNodeOrNull<MuzzleFlash>("MuzzleFlash");

        if (_shotRay is null)
        {
            GD.PushError($"{nameof(Pistol)} at '{GetPath()}' requires child 'ShotRay' of type RayCast2D.");
        }

        if (_muzzleFlash is null)
        {
            GD.PushError($"{nameof(Pistol)} at '{GetPath()}' requires child 'MuzzleFlash' of type MuzzleFlash.");
        }
    }

    /// <summary>
    /// Excludes the owning actor from this pistol's hitscan query.
    /// </summary>
    /// <param name="shooter">The actor that owns this pistol.</param>
    public void Initialize(CollisionObject2D shooter)
    {
        _shotRay?.AddException(shooter);
    }

    /// <inheritdoc/>
    public void Use()
    {
        if (_shotRay is null || _muzzleFlash is null)
        {
            return;
        }

        _shotRay.ForceRaycastUpdate();
        _muzzleFlash.Play();

        if (_shotRay.GetCollider() is IDamageReceiver damageReceiver)
        {
            damageReceiver.TakeDamage(1);
        }
    }
}
