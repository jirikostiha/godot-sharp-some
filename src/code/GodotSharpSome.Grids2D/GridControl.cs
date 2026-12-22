namespace GodotSharpSome.Grids2D;

/// <summary> Control filled by a grid; a derived class places its lines. </summary>
public abstract partial class GridControl : ColorRect
{
    private readonly GridVisualizer _visualizer;
    private readonly GridLayout _layout = new();
    private bool _isLayoutValid;
    private float _layoutOverlap;

    protected GridControl()
    {
        _visualizer = new GridVisualizer(this);
    }

    /// <summary> Visualization options; call <see cref="CanvasItem.QueueRedraw"/> after a change of their values. </summary>
    public GridVOptions VOptions
    {
        get => _visualizer.VOptions;
        set
        {
            _visualizer.VOptions = value;
            QueueRedraw();
        }
    }

    /// <summary> Geometry of the grid in the coordinates of the control. </summary>
    public GridLayout Layout
    {
        get
        {
            var size = Size;
            if (!_isLayoutValid || _layout.Area.Size != size || _layoutOverlap != VOptions.Overlap)
            {
                _layoutOverlap = VOptions.Overlap;
                Arrange(_layout, new Rect2(Vector2.Zero, size), _layoutOverlap);
                _isLayoutValid = true;
            }

            return _layout;
        }
    }

    [Export] public float Overlap { get => VOptions.Overlap; set { VOptions.Overlap = value; QueueRedraw(); } }

    [Export] public Color XLineColor { get => VOptions.XLine.Color; set { VOptions.XLine.Color = value; QueueRedraw(); } }
    [Export] public float XLineWidth { get => VOptions.XLine.Width; set { VOptions.XLine.Width = value; QueueRedraw(); } }
    [Export] public LineType XLineType { get => VOptions.XLine.LineType; set { VOptions.XLine.LineType = value; QueueRedraw(); } }

    [Export] public Color YLineColor { get => VOptions.YLine.Color; set { VOptions.YLine.Color = value; QueueRedraw(); } }
    [Export] public float YLineWidth { get => VOptions.YLine.Width; set { VOptions.YLine.Width = value; QueueRedraw(); } }
    [Export] public LineType YLineType { get => VOptions.YLine.LineType; set { VOptions.YLine.LineType = value; QueueRedraw(); } }

    [Export]
    public Color OddRowOddCellColor
    {
        get => VOptions.OddRows?.OddCellColor ?? default;
        set { (VOptions.OddRows ??= new()).OddCellColor = value; QueueRedraw(); }
    }

    [Export]
    public Color OddRowEvenCellColor
    {
        get => VOptions.OddRows?.EvenCellColor ?? default;
        set { (VOptions.OddRows ??= new()).EvenCellColor = value; QueueRedraw(); }
    }

    [Export]
    public Color EvenRowOddCellColor
    {
        get => VOptions.EvenRows?.OddCellColor ?? default;
        set { (VOptions.EvenRows ??= new()).OddCellColor = value; QueueRedraw(); }
    }

    [Export]
    public Color EvenRowEvenCellColor
    {
        get => VOptions.EvenRows?.EvenCellColor ?? default;
        set { (VOptions.EvenRows ??= new()).EvenCellColor = value; QueueRedraw(); }
    }

    public override void _Draw() => _visualizer.Draw(Layout);

    /// <summary> Place the lines of the grid. </summary>
    protected abstract void Arrange(GridLayout layout, Rect2 area, float overlap);

    /// <summary> Place the lines again before the next draw. </summary>
    protected void InvalidateLayout()
    {
        _isLayoutValid = false;
        QueueRedraw();
    }
}
