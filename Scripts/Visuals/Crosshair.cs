using Dev3.Player;
using Godot;

namespace Dev3.Visuals;

/// <summary>
/// Draws the virtual cursor at the shared world-space aim point.
/// </summary>
public partial class Crosshair : Node2D
{
    private static readonly Color CrosshairColor = new(0.25f, 0.85f, 1.0f, 0.95f);
    private const float Radius = 7.0f;
    private const float Gap = 3.0f;
    private const float ArmLength = 5.0f;

    private PlayerAim? _aim;

    /// <summary>
    /// Connects the crosshair to the authoritative player aim state.
    /// </summary>
    /// <param name="aim">The player aim component that owns AimDistance and AimPoint.</param>
    public void Initialize(PlayerAim aim)
    {
        _aim = aim;
        TopLevel = true;
        ZIndex = 100;
        GlobalPosition = aim.AimPoint;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_aim is null)
        {
            return;
        }

        GlobalPosition = _aim.AimPoint;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawArc(Vector2.Zero, Radius, 0.0f, Mathf.Tau, 32, CrosshairColor, 1.5f, true);
        DrawLine(new Vector2(-Gap - ArmLength, 0.0f), new Vector2(-Gap, 0.0f), CrosshairColor, 1.5f, true);
        DrawLine(new Vector2(Gap, 0.0f), new Vector2(Gap + ArmLength, 0.0f), CrosshairColor, 1.5f, true);
        DrawLine(new Vector2(0.0f, -Gap - ArmLength), new Vector2(0.0f, -Gap), CrosshairColor, 1.5f, true);
        DrawLine(new Vector2(0.0f, Gap), new Vector2(0.0f, Gap + ArmLength), CrosshairColor, 1.5f, true);
    }
}
