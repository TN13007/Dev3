using Dev3.Validation;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Applies camera-relative normal movement, a committed dash and sustained boost to an explicitly supplied body.
/// </summary>
public partial class PlayerMovement : Node
{
    /// <summary>
    /// Gets or sets the player's normal movement speed in pixels per second.
    /// </summary>
    [ExportGroup("Normal Movement")]
    [Export]
    public float Speed { get; set; } = 320.0f;

    /// <summary>
    /// Gets or sets the distance covered by a committed dash in pixels.
    /// </summary>
    [ExportGroup("Dash")]
    [Export(PropertyHint.Range, "32, 400, 8")]
    public float DashDistance { get; set; } = 180.0f;

    /// <summary>
    /// Gets or sets how long the committed dash lasts in seconds.
    /// Releasing Space does not interrupt an active dash.
    /// </summary>
    [Export(PropertyHint.Range, "0.05, 0.3, 0.01")]
    public float DashDuration { get; set; } = 0.12f;

    /// <summary>
    /// Gets or sets the boost acceleration in pixels per second squared.
    /// </summary>
    [ExportGroup("Sustained Boost")]
    [Export]
    public float BoostAcceleration { get; set; } = 700.0f;

    /// <summary>
    /// Gets or sets the maximum speed while Space is held after the dash, in pixels per second.
    /// </summary>
    [Export]
    public float MaxBoostSpeed { get; set; } = 1300.0f;

    private CharacterBody2D? _body;
    private Vector2 _movementDirection;
    private Vector2 _cameraForward = Vector2.Up;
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
                + "Speed and MaxBoostSpeed must be finite and non-negative, MaxBoostSpeed must be at least Speed, "
                + "DashDistance, DashDuration and BoostAcceleration must be finite and greater than zero.");
            SetPhysicsProcess(false);
        }
    }

    /// <summary>
    /// Updates the desired world-space movement direction and the camera's world-space forward direction.
    /// A zero movement direction means no WASD or arrow-key input is held.
    /// </summary>
    /// <param name="movementDirection">The normalized movement direction in world space.</param>
    /// <param name="cameraForward">The camera's forward direction in world space.</param>
    public void SetDirections(Vector2 movementDirection, Vector2 cameraForward)
    {
        _movementDirection = movementDirection.LimitLength(1.0f);

        Vector2 normalizedForward = cameraForward.LimitLength(1.0f);
        if (!normalizedForward.IsZeroApprox())
        {
            _cameraForward = normalizedForward;
        }
    }

    /// <summary>
    /// Starts one dash in the current movement direction, or camera-forward when there is no movement input.
    /// The direction is captured at activation and the dash completes even if Space is released early.
    /// </summary>
    public void StartDash()
    {
        if (_isDashing || _body is null)
        {
            return;
        }

        _dashDirection = GetRequestedDirection();
        _isDashing = true;
        _dashTimeRemaining = DashDuration;
        _boostSpeed = Speed;
    }

    /// <summary>
    /// Sets whether Space is currently held. Releasing it never cancels an active dash.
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
            float dashSpeed = DashDistance / DashDuration;
            _body.Velocity = _dashDirection * dashSpeed;
            _body.MoveAndSlide();

            _dashTimeRemaining -= deltaSeconds;
            if (_dashTimeRemaining <= 0.0f)
            {
                _dashTimeRemaining = 0.0f;
                _isDashing = false;
                _boostSpeed = Speed;
            }

            return;
        }

        if (_isBoostHeld)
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
        return _movementDirection.IsZeroApprox()
            ? _cameraForward
            : _movementDirection;
    }

    private bool HasValidConfiguration()
    {
        return GameplayValueValidator.IsValidSpeed(Speed)
            && float.IsFinite(DashDistance)
            && DashDistance > 0.0f
            && float.IsFinite(DashDuration)
            && DashDuration > 0.0f
            && float.IsFinite(BoostAcceleration)
            && BoostAcceleration > 0.0f
            && GameplayValueValidator.IsValidSpeed(MaxBoostSpeed)
            && MaxBoostSpeed >= Speed;
    }
}
