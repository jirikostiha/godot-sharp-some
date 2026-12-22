using Godot;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Grids2D.Examples;

public partial class FilledGrids : ExampleNodeBase
{
    private readonly GridLayout _layout = new();
    private readonly GridVisualizer _visualizer;

    private readonly GridVOptions _columns = GridVOptions.CreateColumnPattern(Colors.Wheat, Colors.DarkOrange);
    private readonly GridVOptions _rows = GridVOptions.CreateRowPattern(Colors.LightSeaGreen);
    private readonly GridVOptions _check = GridVOptions.CreateCheckPattern(Colors.Gray, Colors.White);

    public FilledGrids()
    {
        _visualizer = new(this);
    }

    public override void _Draw()
    {
        DrawGrid(_columns, _layout.SetUniform(CellArea(1), 5, 4));
        DrawGrid(_rows, _layout.SetUniform(CellArea(2), 5, 4));
        DrawGrid(_check, _layout.SetUniform(CellArea(3), 5, 4, overlap: 10));

        // columns and rows sized by weights
        DrawGrid(_columns, _layout.SetWeighted(CellArea(4), [8, 12, 18, 22], [10, 15, 20]));
        DrawGrid(_rows, _layout.SetWeighted(CellArea(5), [8, 12, 18, 22], [10, 15, 20]));
        DrawGrid(_check, _layout.SetWeighted(CellArea(6), [8, 12, 18, 22], [10, 15, 20], overlap: 10));
    }

    private void DrawGrid(GridVOptions voptions, GridLayout layout)
    {
        voptions.XLine.Color = LineColor;
        voptions.YLine.Color = LineColor;
        _visualizer.VOptions = voptions;
        _visualizer.Draw(layout);
    }
}
