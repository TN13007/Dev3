using Dev3.Validation;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Applies normal movement, a directional dash and sustained boost to an explicitly supplied body.
/// </summary>
public partial class PlayerMovement : Node
{
    /// <summary>
    /// Gets or sets the player's normal movement speed in pixels per second.
    /// </summary>
    [Export]
    public float Speed { get; set; } = 320.0f;

    /// <summary>
    /// Gets or sets the initial dash speed in pixels per second.
    /// </summary>
    [Export]
    public float DashSpeed { get; set; } = 760.0f;

    /// <summary>
    /// Gets or sets the duration of the initial dash in seconds.
    /// </summary>
    [Export]
    public float DashDuration { get; set; } = 0.16f;

    /// <summary>
    /// Gets or sets the boost acceleration in pixels per second squared.
    /// </summary>
    [Export]
    public float BoostAcceleration { get; set; } = 500.0f;

    /// <summary>
    /// Gets or sets the maximum speed while boost is held, in pixels per second.
    /// </summary>
    [Export]
    public float MaxBoostSpeed { get; set; } = 1100.0f;

    private CharacterBody2D? _body;
    private Vector2 _direction;
    private Vector2 _dashDirection;
    private float _dashTimeRemaining;
    private float _boostSpeed;
    private bool _isBoosting;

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
                + "Speed must be finite and non-negative; DashSpeed must be finite and at least Speed; "
                + "DashDuration and BoostAcceleration must be finite and greater than zero; "
                + "MaxBoostSpeed must be finite and at least DashSpeed.");
            SetPhysicsProcess(false);
        }
    }

    /// <summary>
    /// Sets the desired movement direction. Values longer than one are normalized.
    /// </summary>
    /// <param name="direction">The input direction in world-relative axes.</param>
    public void SetDirection(Vector2 direction)
    {
        _direction = direction.LimitLength(1.0f);
    }

    /// <summary>
    /// Starts one dash in the supplied direction and enables boost until EndBoost is called.
    /// A zero direction is ignored.
    /// </summary>
    /// <param name="direction">The direction captured for the initial dash.</param>
    public void StartBoost(Vector2 direction)
    {
        Vector2 normalizedDirection = direction.LimitLength(1.0f);

        if (normalizedDirection.IsZeroApprox())
        {
            return;
        }

        _isBoosting = true;
        _dashDirection = normalizedDirection;
        _dashTimeRemaining = DashDuration;
        _boostSpeed = DashSpeed;
    }

    /// <summary>
    /// Ends boost and restores normal movement speed.
    /// </summary>
    public void EndBoost()
    {
        _isBoosting = false;
        _dashTimeRemaining = 0.0f;
        _boostSpeed = Speed;
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_body is null)
        {
            return;
        }

        float deltaSeconds = (float)delta;

        if (_isBoosting && _dashTimeRemaining > 0.0f)
        {
            _body.Velocity = _dashDirection * DashSpeed;
            _dashTimeRemaining = Mathf.Max(0.0f, _dashTimeRemaining - deltaSeconds);
        }
        else if (_isBoosting)
        {
            _boostSpeed = Mathf.MoveToward(
                _boostSpeed,
                MaxBoostSpeed,
                BoostAcceleration * deltaSeconds);
            _body.Velocity = _direction * _boostSpeed;
        }
        else
        {
            _body.Velocity = _direction * Speed;
        }

        _body.MoveAndSlide();
    }

    private bool HasValidConfiguration()
    {
        return GameplayValueValidator.IsValidSpeed(Speed)
            && float.IsFinite(DashSpeed)
            && DashSpeed >= Speed
            && float.IsFinite(DashDuration)
            && DashDuration > 0.0f
            && float.IsFinite(BoostAcceleration)
            && BoostAcceleration > 0.0f
            && float.IsFinite(MaxBoostSpeed)
            && MaxBoostSpeed >= DashSpeed;
    }
}
