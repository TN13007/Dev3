using Godot;

namespace Dev3.Player;

/// <summary>
/// Fires a projectile from the equipped pistol in the current aim direction.
/// </summary>
public partial class PlayerShooting : Node
{
    private const float ProjectileSpawnOffset = 40.0f;

    /// <summary>
    /// Gets or sets the projectile scene created when the player fires.
    /// </summary>
    [Export]
    public PackedScene ProjectileScene { get; set; } = null!;

    private PlayerEquipment _equipment = null!;
    private Node2D _aimPivot = null!;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _equipment = GetNode<PlayerEquipment>("../PlayerEquipment");
        _aimPivot = GetNode<Node2D>("../AimPivot");
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (!Input.IsActionJustPressed("shoot") || !_equipment.HasPistol)
        {
            return;
        }

        Vector2 direction = Vector2.Right.Rotated(_aimPivot.GlobalRotation).Normalized();
        PistolProjectile projectile = ProjectileScene.Instantiate<PistolProjectile>();
        projectile.SetDirection(direction);

        Node sceneRoot = GetTree().CurrentScene ?? GetTree().Root;
        sceneRoot.AddChild(projectile);
        projectile.GlobalPosition = _aimPivot.GlobalPosition + direction * ProjectileSpawnOffset;
    }
}
