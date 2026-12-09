using Dev3.Camera;
using Dev3.Player;
using Dev3.Visuals;
using Dev3.Window;
using Godot;

namespace Dev3.Composition;

/// <summary>
/// Composes the player's direct child components without reaching into their subtrees.
/// </summary>
public partial class PlayerComposition : CharacterBody2D, IPistolPickupReceiver
{
    private PlayerEquipment? _equipment;
    private PlayerController? _controller;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _controller = GetRequiredChild<PlayerController>("PlayerController");
        PlayerController? controller = _controller;
        PlayerMovement? movement = GetRequiredChild<PlayerMovement>("PlayerMovement");
        _equipment = GetRequiredChild<PlayerEquipment>("PlayerEquipment");
        Area2D? interactionDetector = GetRequiredChild<Area2D>("InteractionDetector");
        PlayerAim? aimPivot = GetRequiredChild<PlayerAim>("AimPivot");
        Crosshair? crosshair = GetRequiredChild<Crosshair>("Crosshair");
        PlayerCamera? camera = GetRequiredChild<PlayerCamera>("PlayerCamera");

        if (controller is null
            || movement is null
            || _equipment is null
            || interactionDetector is null
            || aimPivot is null
            || crosshair is null
            || camera is null)
        {
            return;
        }

        movement.Initialize(this);
        aimPivot.Initialize(this);
        crosshair.Initialize(aimPivot);
        _equipment.Initialize(aimPivot);
        controller.Initialize(this, movement, _equipment, interactionDetector, aimPivot, camera);
    }

    /// <summary>
    /// Supplies the scene-level window input manager to the player controller.
    /// </summary>
    /// <param name="mouseCaptureManager">The manager that owns operating-system cursor capture.</param>
    public void InitializeWindowInput(MouseCaptureManager mouseCaptureManager)
    {
        if (_controller is null)
        {
            GD.PushError(
                $"{nameof(PlayerComposition)} at '{GetPath()}' cannot initialize window input "
                + "because its PlayerController was not composed.");
            return;
        }

        _controller.InitializeMouseCaptureManager(mouseCaptureManager);
    }

    /// <inheritdoc/>
    public bool TryEquipPistol()
    {
        return _equipment is not null && _equipment.EquipPistol();
    }

    private T? GetRequiredChild<T>(string childName) where T : Node
    {
        T? child = GetNodeOrNull<T>(childName);

        if (child is null)
        {
            GD.PushError(
                $"{nameof(PlayerComposition)} at '{GetPath()}' requires direct child '{childName}' "
                + $"of type {typeof(T).Name}.");
        }

        return child;
    }
}
