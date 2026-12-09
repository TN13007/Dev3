using Godot;

namespace Dev3.Window;

/// <summary>
/// Owns operating-system mouse capture and restores the requested state across application focus changes.
/// </summary>
public partial class MouseCaptureManager : Node
{
    private bool _captureRequested = true;

    /// <summary>
    /// Gets whether the game currently requests a captured, hidden cursor.
    /// </summary>
    public bool IsCaptureRequested => _captureRequested;

    /// <inheritdoc/>
    public override void _Ready()
    {
        ApplyRequestedState();
    }

    /// <summary>
    /// Requests whether the operating-system cursor should be captured and hidden.
    /// </summary>
    /// <param name="captureRequested">True to capture the cursor; false to release it.</param>
    public void SetCaptureRequested(bool captureRequested)
    {
        _captureRequested = captureRequested;
        ApplyRequestedState();
    }

    /// <inheritdoc/>
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut)
        {
            if (_captureRequested)
            {
                Input.MouseMode = Input.MouseModeEnum.Visible;
            }

            return;
        }

        if (what == NotificationApplicationFocusIn && _captureRequested)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void ApplyRequestedState()
    {
        Input.MouseMode = _captureRequested
            ? Input.MouseModeEnum.Captured
            : Input.MouseModeEnum.Visible;
    }
}
