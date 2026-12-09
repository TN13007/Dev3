using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Captures the mouse at the viewport center while the game is active.
/// Press Escape to release it and right-click to capture it again.
/// </summary>
public partial class ScreenMouseCapture : CanvasLayer
{
    /// <inheritdoc/>
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent
            && keyEvent.Pressed
            && !keyEvent.Echo
            && keyEvent.Keycode == Key.Escape)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton mouseButton
            && mouseButton.Pressed
            && mouseButton.ButtonIndex == MouseButton.Right
            && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
}
