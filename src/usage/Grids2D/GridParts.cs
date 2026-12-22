using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Drawing2D.Examples;
using static Godot.Mathf;

namespace GodotSharpSome.Grids2D.Examples;

/// <summary> Parts of a grid drawn alone, and the control with weighted columns and rows. </summary>
public partial class GridParts : ExampleNodeBase
{
    private readonly GridLayout _layout = new();
    private readonly GridVisualizer _visualizer;
    private readonly LineVOptions _highlight = new() { Color = Colors.DarkOrange, Width = 3 };
    private readonly Multiline _multiline = Multiline.FourLineTypes();
    private readonly IrregularGrid _control = new() { VOptions = GridVOptions.CreateCheckPattern(Colors.Wheat, Colors.DarkOrange) };

    private float _time;

    public GridParts()
    {
        _visualizer = new(this, GridVOptions.CreateCheckPattern(Colors.Gray, Colors.White));
    }

    public override void _Ready()
    {
        base._Ready();

        _control.Position = LeftBottom(5);
        _control.Size = new Vector2(RawCellWidth + CellWidth, RowHeight);
        AddChild(_control);
    }

    protected override void NextState(double delta)
    {
        _time += (float)delta;
        _control.ColumnWeights = [2 + Sin(_time), 2 - Sin(_time), 2 + Cos(_time)];
        _control.RowWeights = [2 + Cos(_time), 2];
    }

    public override void _Draw()
    {
        var weight = 2 + Sin(_time);
        _visualizer.VOptions.XLine.Color = _visualizer.VOptions.YLine.Color = LineColor;

        // I
        _visualizer.DrawCells(_layout.SetWeighted(CellArea(1), [weight, 2, 1], [2, weight]));

        // II
        _visualizer.DrawLines(_layout.SetWeighted(CellArea(2), [weight, 2, 1], [2, weight]));
        _visualizer.DrawLine(LeftMiddle(2), RightMiddle(2), _highlight);

        // III, IV
        _multiline.Clear().SetPen(nameof(LineType.Dashed));
        _layout.SetWeighted(CellArea(3), [1], [weight, 2, 1]).AppendHorizontalLines(_multiline);
        _layout.SetWeighted(CellArea(4), [weight, 2, 1], [1]).AppendVerticalLines(_multiline);
        this.DrawMultiline(_multiline, LineColor);
    }
}
