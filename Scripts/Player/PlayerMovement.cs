using Dev3.Validation;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Applies normalized world-space movement to an explicitly supplied CharacterBody2D.
/// </summary>
public partial class PlayerMovement : Node
{
    /// <summary>
    /// Gets or sets the player's movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 320.0f;

    private CharacterBody2D? _body;
    private Vector2 _direction;

    /// <summary>
    /// Supplies the body controlled by this movement component.
    /// </summary>
    /// <param name="body">The player body to move.</param>
    public void Initialize(CharacterBody2D body)
    {
        _body = body;
        _body.MotionMode = CharacterBody2D.MotionModeEnum.Floating;

        if (!GameplayValueValidator.IsValidSpeed(Speed))
        {
            GD.PushError(
                $"{nameof(PlayerMovement)} at '{GetPath()}' has invalid Speed '{Speed}'. "
                + "Speed must be a finite value greater than or equal to zero.");
            SetPhysicsProcess(false);
        }
    }

    /// <summary>
    /// Sets the desired world-space movement direction. Values longer than one are normalized.
    /// </summary>
    /// <param name="direction">The desired movement direction in world space.</param>
    public void SetDirection(Vector2 direction)
    {
        _direction = direction.LimitLength(1.0f);
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_body is null)
        {
            return;
        }

        _body.Velocity = _direction * Speed;
        _body.MoveAndSlide();
    }
}
