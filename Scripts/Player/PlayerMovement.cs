using Dev3.Validation;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Owns movement phases and applies world-space movement intent to an explicitly supplied body.
/// </summary>
public partial class PlayerMovement : Node
{
    private enum MovementPhase
    {
        Normal,
        Dashing,
        Boosting
    }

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
    private PlayerMovementInput _input;
    private MovementPhase _phase = MovementPhase.Normal;
    private Vector2 _cameraForward = Vector2.Up;
    private Vector2 _dashDirection;
    private float _dashTimeRemaining;
    private float _boostSpeed;
    private bool _dashRequested;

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
    /// Supplies the latest movement input snapshot. Dash presses are latched until consumed by physics.
    /// </summary>
    /// <param name="input">The world-space movement intent and current action states.</param>
    public void SetInput(PlayerMovementInput input)
    {
        _input = input;

        if (!input.CameraForward.IsZeroApprox())
        {
            _cameraForward = input.CameraForward.LimitLength(1.0f);
        }

        _dashRequested |= input.DashPressed;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_body is null)
        {
            return;
        }

        if (_dashRequested)
        {
            _dashRequested = false;

            if (_phase != MovementPhase.Dashing)
            {
                BeginDash();
            }
        }

        if (_phase == MovementPhase.Dashing)
        {
            UpdateDash((float)delta);
            return;
        }

        if (_input.BoostHeld)
        {
            UpdateBoost((float)delta);
            return;
        }

        UpdateNormalMovement();
    }

    private void BeginDash()
    {
        _dashDirection = GetRequestedDirection();
        _dashTimeRemaining = DashDuration;
        _boostSpeed = Speed;
        _phase = MovementPhase.Dashing;
    }

    private void UpdateDash(float deltaSeconds)
    {
        if (_body is null)
        {
            return;
        }

        float dashSpeed = DashDistance / DashDuration;
        ApplyVelocity(_dashDirection * dashSpeed);

        _dashTimeRemaining -= deltaSeconds;
        if (_dashTimeRemaining > 0.0f)
        {
            return;
        }

        _dashTimeRemaining = 0.0f;
        _phase = _input.BoostHeld ? MovementPhase.Boosting : MovementPhase.Normal;
        _boostSpeed = Speed;
    }

    private void UpdateBoost(float deltaSeconds)
    {
        _phase = MovementPhase.Boosting;
        _boostSpeed = Mathf.MoveToward(
            _boostSpeed,
            MaxBoostSpeed,
            BoostAcceleration * deltaSeconds);

        ApplyVelocity(GetRequestedDirection() * _boostSpeed);
    }

    private void UpdateNormalMovement()
    {
        _phase = MovementPhase.Normal;
        _boostSpeed = Speed;
        ApplyVelocity(_input.MovementDirection * Speed);
    }

    private void ApplyVelocity(Vector2 velocity)
    {
        if (_body is null)
        {
            return;
        }

        _body.Velocity = velocity;
        _body.MoveAndSlide();
    }

    private Vector2 GetRequestedDirection()
    {
        return _input.MovementDirection.IsZeroApprox()
            ? _cameraForward
            : _input.MovementDirection;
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
