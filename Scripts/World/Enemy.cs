using Godot;

namespace Dev3.World;

/// <summary>
/// Chases an explicitly supplied target and is removed when its health reaches zero.
/// </summary>
public partial class Enemy : CharacterBody2D, IDamageReceiver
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

    private CharacterBody2D? _target;
    private int _health;

    /// <summary>
    /// Gets the enemy's current health.
    /// </summary>
    public int Health => _health;

    /// <summary>
    /// Supplies the actor this enemy should chase.
    /// </summary>
    /// <param name="target">The target actor.</param>
    public void Initialize(CharacterBody2D target)
    {
        _target = target;
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (MaxHealth <= 0)
        {
            GD.PushError(
                $"{nameof(Enemy)} at '{GetPath()}' has invalid MaxHealth '{MaxHealth}'. "
                + "MaxHealth must be greater than zero.");
            SetPhysicsProcess(false);
            return;
        }

        if (!float.IsFinite(Speed) || Speed < 0.0f)
        {
            GD.PushError(
                $"{nameof(Enemy)} at '{GetPath()}' has invalid Speed '{Speed}'. "
                + "Speed must be a finite value greater than or equal to zero.");
            SetPhysicsProcess(false);
            return;
        }

        _health = MaxHealth;
        MotionMode = MotionModeEnum.Floating;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_target is null || !GodotObject.IsInstanceValid(_target))
        {
            return;
        }

        Vector2 direction = GlobalPosition.DirectionTo(_target.GlobalPosition);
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
