namespace GodotSharpSome.Charts2D;

/// <summary> Control with a coordinate system. </summary>
public partial class CoordinateSystem : ColorRect
{
    private readonly CoordinateSystemVisualizer _visualizer;
    private Vector2 _arrangedSize;
    private bool _isArranged;

    public CoordinateSystem()
        : this(null)
    { }

    public CoordinateSystem(CoordinateSystemOptions? options)
    {
        _visualizer = CreateVisualizer(options);
    }

    /// <summary> Options; call <see cref="Refresh"/> after a change of their values. </summary>
    public CoordinateSystemOptions Options
    {
        get => _visualizer.Options;
        set
        {
            _visualizer.Options = value;
            Refresh();
        }
    }

    /// <summary> Geometry in the coordinates of the control, with the mapping of values to the canvas. </summary>
    public CoordinateSystemLayout Layout
    {
        get
        {
            var size = Size;
            if (!_isArranged || _arrangedSize != size)
            {
                _visualizer.Arrange(new Rect2(Vector2.Zero, size));
                (_arrangedSize, _isArranged) = (size, true);
            }

            return _visualizer.Layout;
        }
    }

    [Export] public string XName { get => Options.XAxis.Name; set { Options.XAxis.Name = value; Refresh(); } }
    [Export] public string XUnits { get => Options.XAxis.Units; set { Options.XAxis.Units = value; Refresh(); } }
    [Export] public float XMin { get => Options.XAxis.Min; set { Options.XAxis.Min = value; Refresh(); } }
    [Export] public float XMax { get => Options.XAxis.Max; set { Options.XAxis.Max = value; Refresh(); } }
    [Export] public int XMaxTickParts { get => Options.XAxis.MaxTickParts; set { Options.XAxis.MaxTickParts = value; Refresh(); } }
    [Export] public Color XColor { get => Options.XAxis.Line.Color; set { Options.XAxis.Line.Color = value; Refresh(); } }

    [Export] public string YName { get => Options.YAxis.Name; set { Options.YAxis.Name = value; Refresh(); } }
    [Export] public string YUnits { get => Options.YAxis.Units; set { Options.YAxis.Units = value; Refresh(); } }
    [Export] public float YMin { get => Options.YAxis.Min; set { Options.YAxis.Min = value; Refresh(); } }
    [Export] public float YMax { get => Options.YAxis.Max; set { Options.YAxis.Max = value; Refresh(); } }
    [Export] public int YMaxTickParts { get => Options.YAxis.MaxTickParts; set { Options.YAxis.MaxTickParts = value; Refresh(); } }
    [Export] public Color YColor { get => Options.YAxis.Line.Color; set { Options.YAxis.Line.Color = value; Refresh(); } }

    /// <summary> Arrange and draw again. </summary>
    public void Refresh()
    {
        _isArranged = false;
        QueueRedraw();
    }

    public override void _Draw()
    {
        _ = Layout;
        _visualizer.Draw();
    }

    private protected CoordinateSystemVisualizer Visualizer => _visualizer;

    private protected virtual CoordinateSystemVisualizer CreateVisualizer(CoordinateSystemOptions? options) => new(this, options);
}
