using Godot;

namespace Dev3.World;

/// <summary>
/// Chases the player and is removed when its health reaches zero.
/// </summary>
public partial class Enemy : CharacterBody2D
{
    /// <summary>
    /// Gets or sets the enemy movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 110.0f;

    /// <summary>
    /// Gets or sets the enemy starting health.
    /// </summary>
    [Export]
    public int MaxHealth { get; set; } = 3;

    private CharacterBody2D _player = null!;
    private int _health;

    /// <summary>
    /// Gets the enemy's current health.
    /// </summary>
    public int Health => _health;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _player = GetParent().GetNode<CharacterBody2D>("Player");
        _health = MaxHealth;
        MotionMode = MotionModeEnum.Floating;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = GlobalPosition.DirectionTo(_player.GlobalPosition);
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    /// <summary>
    /// Reduces health and removes the enemy when no health remains.
    /// </summary>
    /// <param name="damage">The amount of health to remove.</param>
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || _health <= 0)
        {
            return;
        }

        _health = Mathf.Max(0, _health - damage);

        if (_health == 0)
        {
            QueueFree();
        }
    }
}
