using Godot;

namespace Dev3.Player;

/// <summary>
/// Applies normalized movement to the owning CharacterBody2D.
/// </summary>
public partial class PlayerMovement : Node
{
    /// <summary>
    /// Gets or sets the player's movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 320.0f;

    private CharacterBody2D _body = null!;
    private Vector2 _direction;

    /// <summary>
    /// Gets whether the player is moving after collision resolution.
    /// </summary>
    public bool IsMoving { get; private set; }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _body = GetParent<CharacterBody2D>();
        _body.MotionMode = CharacterBody2D.MotionModeEnum.Floating;
    }

    /// <summary>
    /// Sets the desired movement direction. Values longer than one are normalized.
    /// </summary>
    /// <param name="direction">The input direction in world-relative axes.</param>
    public void SetDirection(Vector2 direction)
    {
        _direction = direction.LimitLength(1.0f);
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        _body.Velocity = _direction * Speed;
        _body.MoveAndSlide();
        IsMoving = _body.Velocity.LengthSquared() > 1.0f;
    }
}
