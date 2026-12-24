namespace GodotSharpSome.Grids2D.Tests;

public class GridVisualizerTest
{
    private static readonly Color s_a = new(1, 0, 0);
    private static readonly Color s_b = new(0, 1, 0);
    private static readonly GridLayout s_layout = new GridLayout().SetUniform(new Rect2(0, 0, 40, 30), 4, 3);

    [Fact]
    public void VOptions_Null_Throws()
    {
        var visualizer = new GridVisualizer(null!);

        Assert.Throws<ArgumentNullException>(() => visualizer.VOptions = null!);
    }

    [Fact]
    public void Fills_CheckPattern_FirstCellOdd()
    {
        var fills = Fills(GridVOptions.CreateCheckPattern(s_a, s_b));

        Assert.Equal(12, fills.Count);
        Assert.Equal((new Rect2(0, 0, 10, 10), s_a), fills[0]);
        Assert.Equal((new Rect2(10, 0, 10, 10), s_b), fills[1]);
        Assert.Equal((new Rect2(0, 10, 10, 10), s_b), fills[4]);
    }

    [Fact]
    public void Fills_RowPattern_OnePerRow()
    {
        var fills = Fills(GridVOptions.CreateRowPattern(s_a, s_b));

        Assert.Equal([(new Rect2(0, 0, 40, 10), s_a), (new Rect2(0, 10, 40, 10), s_b), (new Rect2(0, 20, 40, 10), s_a)], fills);
    }

    [Fact]
    public void Fills_ColumnPattern_OnePerColumn()
    {
        var fills = Fills(GridVOptions.CreateColumnPattern(s_a, s_b));

        Assert.Equal(4, fills.Count);
        Assert.Equal((new Rect2(10, 0, 10, 30), s_b), fills[1]);
    }

    [Fact]
    public void Fills_OneColor_SingleFill()
    {
        Assert.Equal([(new Rect2(0, 0, 40, 30), s_a)], Fills(GridVOptions.CreateRowPattern(s_a, s_a)));
    }

    [Fact]
    public void Fills_TransparentOrMissing_NotFilled()
    {
        Assert.Equal(2, Fills(GridVOptions.CreateRowPattern(s_a)).Count);
        Assert.Single(Fills(new() { EvenRows = new() { OddCellColor = s_a, EvenCellColor = s_a } }));
        Assert.Empty(Fills(new()));
    }

    private static List<(Rect2 Area, Color Color)> Fills(GridVOptions voptions)
    {
        var fills = new List<(Rect2, Color)>();
        GridVisualizer.AppendFills(fills, s_layout, voptions);

        return fills;
    }
}
