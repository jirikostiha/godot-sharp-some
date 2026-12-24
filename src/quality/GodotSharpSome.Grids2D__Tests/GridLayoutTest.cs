using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D.Tests;

public class GridLayoutTest
{
    private static readonly Rect2 s_area = new(10, 20, 100, 60);

    [Fact]
    public void SetUniform_LinesEvenlySpaced()
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Equal(4, layout.Columns);
        Assert.Equal(3, layout.Rows);
        Assert.Equal([10, 35, 60, 85, 110], layout.X.ToArray());
        Assert.Equal([20, 40, 60, 80], layout.Y.ToArray());
    }

    [Fact]
    public void SetUniform_Overlap_CellsInsideArea()
    {
        var layout = new GridLayout().SetUniform(s_area, 2, 1, overlap: 10);

        Assert.Equal([20, 60, 100], layout.X.ToArray());
        Assert.Equal([30, 70], layout.Y.ToArray());
        Assert.Equal(s_area, layout.Area);
    }

    [Fact]
    public void SetUniform_AreaSmallerThanOverlap_LinesInTheMiddle()
    {
        var layout = new GridLayout().SetUniform(new Rect2(0, 0, 10, 10), 2, 2, overlap: 50);

        Assert.Equal([5, 5, 5], layout.X.ToArray());
    }

    [Fact]
    public void SetUniform_OverlapNotANumber_NoOverlap()
    {
        var layout = new GridLayout().SetUniform(s_area, 2, 1, overlap: float.NaN);

        Assert.Equal([10, 60, 110], layout.X.ToArray());
    }

    [Fact]
    public void NegativeAreaSize_LinesAscending()
    {
        var area = new Rect2(110, 80, -100, -60);

        Assert.Equal([10, 60, 110], new GridLayout().SetUniform(area, 2, 1).X.ToArray());
        Assert.Equal([10, 60, 110], new GridLayout().SetWeighted(area, [1, 1], [1]).X.ToArray());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, 1)]
    public void SetUniform_NoCells_Throws(int columns, int rows)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GridLayout().SetUniform(s_area, columns, rows));
    }

    [Fact]
    public void SetWeighted_SizesInProportion()
    {
        var layout = new GridLayout().SetWeighted(s_area, [1, 3], [2, 1, 3]);

        Assert.Equal([10, 35, 110], layout.X.ToArray());
        Assert.Equal([20, 40, 50, 80], layout.Y.ToArray());
    }

    [Fact]
    public void SetWeighted_NoWeights_SingleCell()
    {
        var layout = new GridLayout().SetWeighted(s_area, [], []);

        Assert.Equal(s_area, layout.Cell(0, 0));
    }

    [Theory]
    [InlineData(new float[] { 1, -1, 3 })]
    [InlineData(new float[] { 0, 0 })]
    [InlineData(new float[] { float.NaN })]
    [InlineData(new float[] { float.PositiveInfinity })]
    public void SetWeighted_WrongWeights_ThrowsAndKeepsLayout(float[] weights)
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Throws<ArgumentException>(() => layout.SetWeighted(s_area, [1], weights));

        Assert.Equal(4, layout.Columns);
    }

    [Fact]
    public void SetSizes_AreaIsSumOfSizes()
    {
        var layout = new GridLayout().SetSizes(new Vector2(5, 6), [10, 20], [7, 8, 9]);

        Assert.Equal(new Rect2(5, 6, 30, 24), layout.Area);
        Assert.Equal(new Rect2(15, 13, 20, 8), layout.Cell(1, 1));
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void SetSizes_WrongSize_ThrowsAndKeepsLayout(float size)
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Throws<ArgumentException>(() => layout.SetSizes(Vector2.Zero, [10, size], [10]));
        Assert.Throws<ArgumentException>(() => layout.SetSizes(Vector2.Zero, [10], [10, size]));

        AssertUnchanged(layout);
    }

    [Fact]
    public void SetLines_FewerLinesThanBefore_OldOnesGone()
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3).SetLines(s_area, [30], []);

        Assert.Equal([30], layout.X.ToArray());
        Assert.Equal(0, layout.Columns);
        Assert.Equal(0, layout.Rows);
    }

    [Theory]
    [InlineData(new float[] { 10, 30, 20 })]
    [InlineData(new float[] { 10, float.NaN })]
    [InlineData(new float[] { float.NaN })]
    public void SetLines_NotAscending_ThrowsAndKeepsLayout(float[] lines)
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Throws<ArgumentException>(() => layout.SetLines(new Rect2(0, 0, 1, 1), lines, [20, 80]));
        Assert.Throws<ArgumentException>(() => layout.SetLines(new Rect2(0, 0, 1, 1), [20, 80], lines));

        AssertUnchanged(layout);
    }

    [Fact]
    public void Cells_BlockOfCells()
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Equal(new Rect2(35, 20, 50, 40), layout.Cells(1, 0, 2, 2));
        Assert.Equal(new Vector2(47.5f, 50), layout.CellCenter(1, 1));
    }

    [Fact]
    public void CellOfNumber_RowsAndColumnsDiffer()
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Equal(new Vector2I(1, 2), layout.CellOfNumber(9));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(12)]
    public void CellOfNumber_OutsideOfCells_Throws(int number)
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => layout.CellOfNumber(number));
    }

    [Theory]
    [InlineData(new float[] { 30 }, new float[] { 20, 80 })]
    [InlineData(new float[] { 10, 30 }, new float[] { })]
    public void CellOfNumber_NoCells_Throws(float[] x, float[] y)
    {
        var layout = new GridLayout().SetLines(s_area, x, y);

        Assert.Throws<ArgumentOutOfRangeException>(() => layout.CellOfNumber(0));
    }

    [Fact]
    public void TryGetCell_OnTheLinesOfAZeroWeight_CellAfterThem()
    {
        var layout = new GridLayout().SetWeighted(s_area, [1, 0, 1], [1]);

        Assert.True(layout.TryGetCell(new Vector2(60, 30), out var cell));
        Assert.Equal(new Vector2I(2, 0), cell);
    }

    [Theory]
    [InlineData(10, 20, true, 0, 0)]
    [InlineData(34.9f, 41, true, 0, 1)]
    [InlineData(35, 79, true, 1, 2)]
    [InlineData(110, 30, false, 0, 0)]
    [InlineData(9, 30, false, 0, 0)]
    [InlineData(20, 80, false, 0, 0)]
    [InlineData(float.NaN, 30, false, 0, 0)]
    public void TryGetCell(float x, float y, bool found, int column, int row)
    {
        var layout = new GridLayout().SetUniform(s_area, 4, 3);

        Assert.Equal(found, layout.TryGetCell(new Vector2(x, y), out var cell));
        if (found)
        {
            Assert.Equal(new Vector2I(column, row), cell);
        }
    }

    [Fact]
    public void AppendLines_ReachAcrossArea()
    {
        var layout = new GridLayout().SetUniform(s_area, 1, 1, overlap: 10);

        var horizontal = layout.AppendHorizontalLines(new Multiline()).Points();
        var vertical = layout.AppendVerticalLines(new Multiline()).Points();

        Assert.Equal([new(10, 30), new(110, 30), new(10, 70), new(110, 70)], horizontal);
        Assert.Equal([new(20, 20), new(20, 80), new(100, 20), new(100, 80)], vertical);
    }

    private static void AssertUnchanged(GridLayout layout)
    {
        Assert.Equal(s_area, layout.Area);
        Assert.Equal([10, 35, 60, 85, 110], layout.X.ToArray());
        Assert.Equal([20, 40, 60, 80], layout.Y.ToArray());
    }
}
