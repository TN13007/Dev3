using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Keeps the hidden mouse cursor centered horizontally while allowing vertical movement.
/// Press Escape to release it and right-click to constrain it again.
/// </summary>
public partial class ScreenMouseCapture : CanvasLayer
{
    /// <inheritdoc/>
    public override void _Ready()
    {
        ConstrainMouseHorizontally();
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
            && Input.MouseMode != Input.MouseModeEnum.ConfinedHidden)
        {
            ConstrainMouseHorizontally();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (Input.MouseMode == Input.MouseModeEnum.ConfinedHidden
            && @event is InputEventMouseMotion mouseMotion)
        {
            CenterMouseHorizontally(mouseMotion.Position);
        }
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    /// <summary>
    /// Hides the cursor, confines it to the game window and centers it horizontally.
    /// </summary>
    private void ConstrainMouseHorizontally()
    {
        Input.MouseMode = Input.MouseModeEnum.ConfinedHidden;
        CenterMouseHorizontally(GetViewport().GetMousePosition());
    }

    /// <summary>
    /// Warps the cursor to the viewport's horizontal center only when its X position changes.
    /// Its vertical position is left untouched.
    /// </summary>
    /// <param name="mousePosition">The current viewport-local mouse position.</param>
    private void CenterMouseHorizontally(Vector2 mousePosition)
    {
        float centerX = GetViewport().GetVisibleRect().Size.X * 0.5f;

        if (Mathf.IsEqualApprox(mousePosition.X, centerX))
        {
            return;
        }

        Input.WarpMouse(new Vector2(centerX, mousePosition.Y));
    }
}
