using Godot;

namespace Dev3.Arena;

/// <summary>
/// Draws an editor-visible reference grid over the arena floor.
/// </summary>
[Tool]
public partial class ArenaGrid : Node2D
{
    private Vector2 _gridSize = new(1800.0f, 1000.0f);
    private float _cellSpacing = 64.0f;
    private int _majorLineEvery = 4;
    private Color _minorLineColor = new(0.14f, 0.16f, 0.18f, 0.72f);
    private Color _majorLineColor = new(0.20f, 0.23f, 0.26f, 0.9f);
    private float _minorLineWidth = 1.0f;
    private float _majorLineWidth = 2.0f;

    /// <summary>
    /// Gets or sets the total grid size in pixels. The grid is centered on this node.
    /// </summary>
    [Export]
    public Vector2 GridSize
    {
        get => _gridSize;
        set
        {
            _gridSize = new Vector2(
                Mathf.Max(1.0f, value.X),
                Mathf.Max(1.0f, value.Y));
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets the distance between adjacent grid lines in pixels.
    /// </summary>
    [Export(PropertyHint.Range, "8,256,1")]
    public float CellSpacing
    {
        get => _cellSpacing;
        set
        {
            _cellSpacing = Mathf.Max(1.0f, value);
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets how many cells separate major grid lines.
    /// </summary>
    [Export(PropertyHint.Range, "1,16,1")]
    public int MajorLineEvery
    {
        get => _majorLineEvery;
        set
        {
            _majorLineEvery = Mathf.Max(1, value);
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets the color of minor grid lines.
    /// </summary>
    [Export]
    public Color MinorLineColor
    {
        get => _minorLineColor;
        set
        {
            _minorLineColor = value;
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets the color of major grid lines.
    /// </summary>
    [Export]
    public Color MajorLineColor
    {
        get => _majorLineColor;
        set
        {
            _majorLineColor = value;
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets the width of minor grid lines in pixels.
    /// </summary>
    [Export(PropertyHint.Range, "0.5,4,0.5")]
    public float MinorLineWidth
    {
        get => _minorLineWidth;
        set
        {
            _minorLineWidth = Mathf.Max(0.5f, value);
            QueueRedraw();
        }
    }

    /// <summary>
    /// Gets or sets the width of major grid lines in pixels.
    /// </summary>
    [Export(PropertyHint.Range, "0.5,8,0.5")]
    public float MajorLineWidth
    {
        get => _majorLineWidth;
        set
        {
            _majorLineWidth = Mathf.Max(0.5f, value);
            QueueRedraw();
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        float halfWidth = GridSize.X * 0.5f;
        float halfHeight = GridSize.Y * 0.5f;
        int maxXIndex = Mathf.FloorToInt(halfWidth / CellSpacing);
        int maxYIndex = Mathf.FloorToInt(halfHeight / CellSpacing);

        for (int index = -maxXIndex; index <= maxXIndex; index++)
        {
            bool isMajor = index % MajorLineEvery == 0;
            DrawLine(
                new Vector2(index * CellSpacing, -halfHeight),
                new Vector2(index * CellSpacing, halfHeight),
                isMajor ? MajorLineColor : MinorLineColor,
                isMajor ? MajorLineWidth : MinorLineWidth);
        }

        for (int index = -maxYIndex; index <= maxYIndex; index++)
        {
            bool isMajor = index % MajorLineEvery == 0;
            DrawLine(
                new Vector2(-halfWidth, index * CellSpacing),
                new Vector2(halfWidth, index * CellSpacing),
                isMajor ? MajorLineColor : MinorLineColor,
                isMajor ? MajorLineWidth : MinorLineWidth);
        }
    }
}
