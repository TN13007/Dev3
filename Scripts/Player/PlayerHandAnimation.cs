using Godot;

namespace Dev3.Player;

/// <summary>
/// Animates the player's hands in alternating curved swings while moving.
/// </summary>
public partial class PlayerHandAnimation : Node
{
    private const float BackAngle = 2.35f;
    private const float FrontAngle = 0.28f;
    private const float HandPathRadius = 26.0f;
    private const float ForwardArcExpansion = 2.0f;
    private const float LeftHandSide = -1.0f;
    private const float RightHandSide = 1.0f;
    private static readonly Vector2 LeftRestPosition = new(17.0f, -14.0f);
    private static readonly Vector2 RightRestPosition = new(17.0f, 14.0f);

    /// <summary>
    /// Gets or sets the number of complete hand swings per second.
    /// </summary>
    [Export(PropertyHint.Range, "0.1, 5.0, 0.1")]
    public float CyclesPerSecond { get; set; } = 1.8f;

    /// <summary>
    /// Gets or sets how quickly the hands return to rest after movement stops.
    /// </summary>
    [Export(PropertyHint.Range, "1.0, 20.0, 0.5")]
    public float ReturnSharpness { get; set; } = 10.0f;

    private PlayerMovement _movement = null!;
    private Node2D _leftHand = null!;
    private Node2D _rightHand = null!;
    private float _cycle;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _movement = GetNode<PlayerMovement>("../../PlayerMovement");
        _leftHand = GetNode<Node2D>("../LeftHand");
        _rightHand = GetNode<Node2D>("../RightHand");
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_movement.IsMoving)
        {
            _cycle = Mathf.PosMod(_cycle + (float)delta * CyclesPerSecond, 1.0f);
            _leftHand.Position = GetSwingPosition(_cycle, LeftHandSide);
            _rightHand.Position = GetSwingPosition(
                Mathf.PosMod(_cycle + 0.5f, 1.0f),
                RightHandSide);
            return;
        }

        float returnWeight = 1.0f - Mathf.Exp(-ReturnSharpness * (float)delta);
        _leftHand.Position = _leftHand.Position.Lerp(LeftRestPosition, returnWeight);
        _rightHand.Position = _rightHand.Position.Lerp(RightRestPosition, returnWeight);
    }

    private static Vector2 GetSwingPosition(float phase, float side)
    {
        bool isForwardStroke = phase < 0.5f;
        float progress = isForwardStroke ? phase * 2.0f : (phase - 0.5f) * 2.0f;
        float startAngle = isForwardStroke ? BackAngle : FrontAngle;
        float endAngle = isForwardStroke ? FrontAngle : BackAngle;
        float angle = Mathf.Lerp(startAngle, endAngle, progress);
        float radius = HandPathRadius;

        if (isForwardStroke)
        {
            radius += ForwardArcExpansion * Mathf.Sin(Mathf.Pi * progress);
        }

        return new Vector2(
            Mathf.Cos(angle) * radius,
            Mathf.Sin(angle) * radius * side);
    }
}
