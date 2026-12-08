using Godot;

namespace Dev3.Player;

/// <summary>
/// Owns the aim pivot's direct equipment children and faces horizontally toward the mouse.
/// </summary>
public partial class PlayerAim : Node2D, IEquipmentMount
{
    private Pistol? _pistol;
    private Node2D? _leftHand;
    private Node2D? _rightHand;

    /// <summary>
    /// Gets the horizontal direction the mech is currently facing.
    /// </summary>
    public Vector2 FacingDirection => Vector2.Right.Rotated(GlobalRotation).Normalized();

    /// <inheritdoc/>
    public IUsable? UsableItem => _pistol;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _pistol = GetRequiredChild<Pistol>("Pistol");
        _leftHand = GetRequiredChild<Node2D>("LeftHand");
        _rightHand = GetRequiredChild<Node2D>("RightHand");
    }

    /// <summary>
    /// Connects the mounted pistol to the actor that owns this pivot.
    /// </summary>
    /// <param name="shooter">The collision object that must be excluded from pistol hits.</param>
    public void Initialize(CollisionObject2D shooter)
    {
        if (_pistol is null)
        {
            GD.PushError(
                $"{nameof(PlayerAim)} at '{GetPath()}' cannot initialize because its Pistol child is missing.");
            return;
        }

        _pistol.Initialize(shooter);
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
        Vector2 mousePosition = GetViewport().GetMousePosition();
        float viewportCenterX = GetViewportRect().Size.X * 0.5f;

        if (Mathf.IsEqualApprox(mousePosition.X, viewportCenterX))
        {
            return;
        }

        Rotation = mousePosition.X < viewportCenterX ? Mathf.Pi : 0.0f;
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
