using Dev3.Validation;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Applies normal movement, a committed directional dash and sustained boost to an explicitly supplied body.
/// </summary>
public partial class PlayerMovement : Node
{
    /// <summary>
    /// Gets or sets the player's normal movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 320.0f;

    /// <summary>
    /// Gets or sets the speed of the initial dash in pixels per second.
    /// </summary>
    [Export]
    public float DashSpeed { get; set; } = 1050.0f;

    /// <summary>
    /// Gets or sets the duration of the initial dash in seconds.
    /// Releasing the boost input does not interrupt an active dash.
    /// </summary>
    [Export]
    public float DashDuration { get; set; } = 0.25f;

    /// <summary>
    /// Gets or sets the boost acceleration in pixels per second squared.
    /// </summary>
    [Export]
    public float BoostAcceleration { get; set; } = 700.0f;

    /// <summary>
    /// Gets or sets the maximum speed while boost is held, in pixels per second.
    /// </summary>
    [Export]
    public float MaxBoostSpeed { get; set; } = 1300.0f;

    private CharacterBody2D? _body;
    private Vector2 _movementDirection;
    private Vector2 _facingDirection = Vector2.Right;
    private Vector2 _dashDirection;
    private float _dashTimeRemaining;
    private float _boostSpeed;
    private bool _isDashing;
    private bool _isBoostHeld;

    /// <summary>
    /// Supplies the body controlled by this movement component.
    /// </summary>
    /// <param name="body">The player body to move.</param>
    public void Initialize(CharacterBody2D body)
    {
        _body = body;
        _body.MotionMode = CharacterBody2D.MotionModeEnum.Floating;
        _boostSpeed = Speed;

        if (!HasValidConfiguration())
        {
            GD.PushError(
                $"{nameof(PlayerMovement)} at '{GetPath()}' has invalid movement configuration. "
                + "Speed must be finite and non-negative; DashSpeed must be finite and greater than Speed; "
                + "DashDuration and BoostAcceleration must be finite and greater than zero; "
                + "MaxBoostSpeed must be finite and at least DashSpeed.");
            SetPhysicsProcess(false);
        }
    }

    /// <summary>
    /// Updates the movement input and the mech's current facing direction.
    /// A zero movement direction means no normal movement input is held.
    /// </summary>
    /// <param name="movementDirection">The current WASD or arrow-key direction.</param>
    /// <param name="facingDirection">The direction the mech is currently facing.</param>
    public void SetDirections(Vector2 movementDirection, Vector2 facingDirection)
    {
        _movementDirection = movementDirection.LimitLength(1.0f);

        Vector2 normalizedFacing = facingDirection.LimitLength(1.0f);
        if (!normalizedFacing.IsZeroApprox())
        {
            _facingDirection = normalizedFacing;
        }
    }

    /// <summary>
    /// Starts one dash. The direction is captured immediately and the dash completes
    /// even if the boost input is released before its duration expires.
    /// </summary>
    public void StartDash()
    {
        if (_isDashing)
        {
            return;
        }

        _dashDirection = GetRequestedDirection();
        _isDashing = true;
        _dashTimeRemaining = DashDuration;
        _boostSpeed = DashSpeed;
    }

    /// <summary>
    /// Sets whether the boost input is currently held.
    /// Releasing boost never cancels an active dash.
    /// </summary>
    /// <param name="isHeld">True while Space is held; otherwise false.</param>
    public void SetBoostHeld(bool isHeld)
    {
        _isBoostHeld = isHeld;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_body is null)
        {
            return;
        }

        float deltaSeconds = (float)delta;

        if (_isDashing)
        {
            _body.Velocity = _dashDirection * DashSpeed;
            _dashTimeRemaining -= deltaSeconds;

            if (_dashTimeRemaining <= 0.0f)
            {
                _dashTimeRemaining = 0.0f;
                _isDashing = false;
            }
        }
        else if (_isBoostHeld)
        {
            _boostSpeed = Mathf.MoveToward(
                _boostSpeed,
                MaxBoostSpeed,
                BoostAcceleration * deltaSeconds);
            _body.Velocity = GetRequestedDirection() * _boostSpeed;
        }
        else
        {
            _boostSpeed = Speed;
            _body.Velocity = _movementDirection * Speed;
        }

        _body.MoveAndSlide();
    }

    private Vector2 GetRequestedDirection()
    {
        if (!_movementDirection.IsZeroApprox())
        {
            return _movementDirection;
        }

        return _facingDirection;
    }

    private bool HasValidConfiguration()
    {
        return GameplayValueValidator.IsValidSpeed(Speed)
            && float.IsFinite(DashSpeed)
            && DashSpeed > Speed
            && float.IsFinite(DashDuration)
            && DashDuration > 0.0f
            && float.IsFinite(BoostAcceleration)
            && BoostAcceleration > 0.0f
            && float.IsFinite(MaxBoostSpeed)
            && MaxBoostSpeed >= DashSpeed;
    }
}
