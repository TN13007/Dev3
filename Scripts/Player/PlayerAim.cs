using Godot;

namespace Dev3.Player;

/// <summary>
/// Owns the aim pivot's equipment children and the single source of truth for vertical aim.
/// </summary>
public partial class PlayerAim : Node2D, IEquipmentMount
{
    private const float MinimumAimDistanceSquared = 4.0f;
    private const float InitialAimDistance = 300.0f;

    private Pistol? _pistol;
    private Node2D? _leftHand;
    private Node2D? _rightHand;

    /// <summary>
    /// Gets the virtual cursor's vertical coordinate in viewport pixels.
    /// </summary>
    public float AimDistance { get; private set; } = InitialAimDistance;

    /// <summary>
    /// Gets the world-space point represented by the virtual cursor.
    /// </summary>
    public Vector2 AimPoint { get; private set; }

    /// <inheritdoc/>
    public IUsable? UsableItem => _pistol;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _pistol = GetRequiredChild<Pistol>("Pistol");
        _leftHand = GetRequiredChild<Node2D>("LeftHand");
        _rightHand = GetRequiredChild<Node2D>("RightHand");
        ClampAimDistance();
        UpdateAimPoint();
    }

    /// <summary>
    /// Connects the mounted pistol and aim state to the actor that owns this pivot.
    /// </summary>
    /// <param name="shooter">The actor that owns this aim pivot.</param>
    public void Initialize(CollisionObject2D shooter)
    {
        if (_pistol is null)
        {
            GD.PushError(
                $"{nameof(PlayerAim)} at '{GetPath()}' cannot initialize because its Pistol child is missing.");
            return;
        }

        _pistol.Initialize(shooter);
        UpdateAimPoint();
    }

    /// <summary>
    /// Applies vertical relative mouse movement to the virtual cursor.
    /// </summary>
    /// <param name="relativeY">Vertical mouse movement in viewport pixels.</param>
    public void ApplyVerticalMouseMotion(float relativeY)
    {
        if (!float.IsFinite(relativeY))
        {
            return;
        }

        AimDistance = Mathf.Clamp(
            AimDistance + relativeY,
            0.0f,
            GetViewportRect().Size.Y);
        UpdateAimPoint();
    }

    /// <inheritdoc/>
    public void SetEquippedVisualsVisible(bool visible)
    {
        if (_pistol is null || _leftHand is null || _rightHand is null)
        {
            GD.PushError(
                $"{nameof(PlayerAim)} at '{GetPath()}' cannot update equipment visuals because a required child is missing.");
            return;
        }

        _pistol.Visible = visible;
        _leftHand.Visible = visible;
        _rightHand.Visible = visible;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        UpdateAimPoint();

        Vector2 aimDirection = AimPoint - GlobalPosition;

        if (aimDirection.LengthSquared() <= MinimumAimDistanceSquared)
        {
            return;
        }

        GlobalRotation = aimDirection.Angle();
    }

    private void ClampAimDistance()
    {
        AimDistance = Mathf.Clamp(
            AimDistance,
            0.0f,
            GetViewportRect().Size.Y);
    }

    private void UpdateAimPoint()
    {
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 screenPoint = new(viewportSize.X * 0.5f, AimDistance);
        AimPoint = GetViewport().GetCanvasTransform().AffineInverse() * screenPoint;
    }

    private T? GetRequiredChild<T>(string childName) where T : Node
    {
        T? child = GetNodeOrNull<T>(childName);

        if (child is null)
        {
            GD.PushError(
                $"{nameof(PlayerAim)} at '{GetPath()}' requires direct child '{childName}' "
                + $"of type {typeof(T).Name}.");
        }

        return child;
    }
}
