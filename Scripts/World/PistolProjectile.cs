using Godot;

namespace Dev3.World;

/// <summary>
/// Moves a simple projectile forward and removes it on impact or timeout.
/// </summary>
public partial class PistolProjectile : Area2D
{
    private Vector2 _direction = Vector2.Right;
    private float _elapsedTime;

    /// <summary>
    /// Gets or sets the projectile movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 720.0f;

    /// <summary>
    /// Gets or sets the maximum projectile lifetime in seconds.
    /// </summary>
    [Export]
    public float LifetimeSeconds { get; set; } = 1.5f;

    /// <summary>
    /// Sets the normalized direction in which this projectile travels.
    /// </summary>
    /// <param name="direction">The direction to travel.</param>
    public void SetDirection(Vector2 direction)
    {
        if (direction.IsZeroApprox())
        {
            return;
        }

        _direction = direction.Normalized();
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += _direction * Speed * (float)delta;
        _elapsedTime += (float)delta;

        if (_elapsedTime >= LifetimeSeconds)
        {
            QueueFree();
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawCircle(Vector2.Zero, 4.0f, new Color(1.0f, 0.78f, 0.28f));
        DrawArc(Vector2.Zero, 4.0f, 0.0f, Mathf.Tau, 24, new Color(1.0f, 0.94f, 0.68f), 1.0f);
    }

    private void OnBodyEntered(Node2D body)
    {
        QueueFree();
    }
}
