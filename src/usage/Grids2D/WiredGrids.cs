using GodotSharpSome.Drawing2D;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Grids2D.Examples;

public partial class WiredGrids : ExampleNodeBase
{
    private readonly GridLayout _layout = new();
    private readonly GridVisualizer _visualizer;

    public WiredGrids()
    {
        _visualizer = new(this);
    }

    public override void _Draw()
    {
        SetLines(LineType.Solid, xWidth: 1, yWidth: 2);
        _visualizer.Draw(_layout.SetUniform(CellArea(1), 1, 1));
        _visualizer.Draw(_layout.SetUniform(CellArea(2), 1, 1, overlap: 15));
        _visualizer.Draw(_layout.SetUniform(CellArea(3), 6, 10));

        SetLines(LineType.Dashed, xWidth: 1, yWidth: 1);
        _visualizer.Draw(_layout.SetUniform(CellArea(4), 3, 2));

        SetLines(LineType.Dotted, xWidth: 2, yWidth: 2);
        _visualizer.Draw(_layout.SetUniform(CellArea(5), 4, 4, overlap: 10));

        // columns and rows sized by weights
        SetLines(LineType.Solid, xWidth: 1, yWidth: 1);
        _visualizer.Draw(_layout.SetWeighted(CellArea(6), [10, 25, 15], [10, 20, 20]));

        SetLines(LineType.DashDotted, xWidth: 1, yWidth: 1);
        _visualizer.Draw(_layout.SetWeighted(CellArea(7), [3, 1], [1, 2], overlap: 10));
    }

    private void SetLines(LineType lineType, float xWidth, float yWidth)
    {
        (_visualizer.VOptions.XLine.LineType, _visualizer.VOptions.YLine.LineType) = (lineType, lineType);
        (_visualizer.VOptions.XLine.Width, _visualizer.VOptions.YLine.Width) = (xWidth, yWidth);
        (_visualizer.VOptions.XLine.Color, _visualizer.VOptions.YLine.Color) = (LineColor, LineColor);
    }
}
