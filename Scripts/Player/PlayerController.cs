using Dev3.Camera;
using Dev3.World;
using Dev3.Window;
using Godot;

namespace Dev3.Player;

/// <summary>
/// Reads player input and forwards movement, aiming, interaction and item-use requests.
/// </summary>
public partial class PlayerController : Node
{
    /// <summary>
    /// Gets or sets how many degrees the player turns per horizontal mouse pixel.
    /// </summary>
    [ExportGroup("Mouse Sensitivity")]
    [Export(PropertyHint.Range, "0.001, 1.0, 0.001")]
    public float RotationSpeedDegreesPerPixel { get; set; } = 0.05f;

    /// <summary>
    /// Gets or sets how many aim-screen pixels are applied per vertical mouse pixel.
    /// </summary>
    [Export(PropertyHint.Range, "0.1, 3, 0.1")]
    public float AimSensitivity { get; set; } = 1.0f;

    private PlayerMovement? _movement;
    private PlayerEquipment? _equipment;
    private Area2D? _interactionDetector;
    private PlayerAim? _aimPivot;
    private PlayerCamera? _camera;
    private Node2D? _actor;
    private MouseCaptureManager? _mouseCaptureManager;
    private bool _suppressUseUntilReleased;

    /// <summary>
    /// Supplies the dependencies selected by the player scene composition.
    /// </summary>
    /// <param name="actor">The player actor passed to interaction targets.</param>
    /// <param name="movement">The player's movement component.</param>
    /// <param name="equipment">The player's equipment component.</param>
    /// <param name="interactionDetector">The area used to find nearby interactables.</param>
    /// <param name="aimPivot">The component that owns the shared aim state.</param>
    /// <param name="camera">The camera that defines the player's view-relative coordinate frame.</param>
    public void Initialize(
        Node2D actor,
        PlayerMovement movement,
        PlayerEquipment equipment,
        Area2D interactionDetector,
        PlayerAim aimPivot,
        PlayerCamera camera)
    {
        _actor = actor;
        _movement = movement;
        _equipment = equipment;
        _interactionDetector = interactionDetector;
        _aimPivot = aimPivot;
        _camera = camera;
    }

    /// <summary>
    /// Supplies the window-level manager used to request cursor capture changes.
    /// </summary>
    /// <param name="mouseCaptureManager">The manager responsible for cursor capture and focus recovery.</param>
    public void InitializeMouseCaptureManager(MouseCaptureManager mouseCaptureManager)
    {
        _mouseCaptureManager = mouseCaptureManager;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent
            && keyEvent.Pressed
            && !keyEvent.Echo
            && keyEvent.Keycode == Key.Escape)
        {
            _mouseCaptureManager?.SetCaptureRequested(false);
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton mouseButton
            && mouseButton.Pressed
            && _mouseCaptureManager is not null
            && !_mouseCaptureManager.IsCaptureRequested)
        {
            _mouseCaptureManager.SetCaptureRequested(true);
            _suppressUseUntilReleased = mouseButton.ButtonIndex == MouseButton.Left;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (Input.MouseMode != Input.MouseModeEnum.Captured
            || @event is not InputEventMouseMotion mouseMotion
            || _actor is null
            || _aimPivot is null)
        {
            return;
        }

        _actor.Rotation += Mathf.DegToRad(mouseMotion.Relative.X * RotationSpeedDegreesPerPixel);
        _aimPivot.ApplyVerticalMouseMotion(mouseMotion.Relative.Y * AimSensitivity);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_movement is null
            || _equipment is null
            || _interactionDetector is null
            || _actor is null
            || _camera is null)
        {
            return;
        }

        Vector2 localMovementInput = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down");

        PlayerMovementInput movementInput = new(
            _camera.ToWorldDirection(localMovementInput),
            _camera.ForwardDirection,
            Input.IsActionJustPressed("boost"),
            Input.IsActionPressed("boost"));

        _movement.SetInput(movementInput);

        if (Input.IsActionJustPressed("interact"))
        {
            TryInteract();
        }

        if (_suppressUseUntilReleased)
        {
            _suppressUseUntilReleased = Input.IsActionPressed("use");
        }
        else if (Input.IsActionJustPressed("use"))
        {
            _equipment.Use();
        }
    }

    private void TryInteract()
    {
        Area2D? interactionDetector = _interactionDetector;
        Node2D? actor = _actor;

        if (interactionDetector is null || actor is null)
        {
            return;
        }

        foreach (Area2D area in interactionDetector.GetOverlappingAreas())
        {
            if (area is not InteractableObject interactable)
            {
                continue;
            }

            if (interactable.TryInteract(actor))
            {
                return;
            }
        }
    }
}
