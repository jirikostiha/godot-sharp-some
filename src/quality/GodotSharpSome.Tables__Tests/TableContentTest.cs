namespace GodotSharpSome.Tables.Tests;

public class TableContentTest
{
    private static readonly string[][] s_rows = [["a", "bbbb"], ["ccc"], ["d", "ee", "f"]];

    [Fact]
    public void Set_ShorterRows_EmptyCells()
    {
        var content = new TableContent();

        content.Set(s_rows, header: null);

        Assert.Equal((3, 3, false), (content.Columns, content.Rows, content.HasHeader));
        Assert.Equal("bbbb", content[1, 0]);
        Assert.Equal("", content[2, 1]);
        Assert.Equal("f", content[2, 2]);
    }

    [Fact]
    public void Set_Header_IsFirstRow()
    {
        var content = new TableContent();

        content.Set(s_rows, ["A", null]);

        Assert.Equal((3, 4, true), (content.Columns, content.Rows, content.HasHeader));
        Assert.Equal("A", content[0, 0]);
        Assert.Equal("", content[1, 0]);
        Assert.Equal("a", content[0, 1]);
    }

    [Fact]
    public void Set_Items_TextsOfColumns()
    {
        var content = new TableContent();

        content.Set<int>([1, 2], [new("n", n => n.ToString()), new(null, n => n == 2 ? "two" : null)]);

        Assert.Equal((2, 3, true), (content.Columns, content.Rows, content.HasHeader));
        Assert.Equal("2", content[0, 2]);
        Assert.Equal("", content[1, 1]);
        Assert.Equal("two", content[1, 2]);
    }

    [Fact]
    public void Set_ItemsWithNoColumnName_NoHeader()
    {
        var content = new TableContent();

        content.Set<int>([1, 2], [new(null, n => n.ToString())]);

        Assert.Equal((2, false), (content.Rows, content.HasHeader));
    }

    [Fact]
    public void Set_SmallerTable_OldTextsGone()
    {
        var content = new TableContent();
        content.Set(s_rows, header: null);

        content.Set([["x"]], header: null);

        Assert.Equal((1, 1), (content.Columns, content.Rows));
        Assert.Equal("x", content[0, 0]);
    }

    [Fact]
    public void Set_NoColumns_Empty()
    {
        var content = new TableContent();

        content.Set([[], []], header: null);

        Assert.Equal((0, 0), (content.Columns, content.Rows));
    }

    [Fact]
    public void MeasureColumns_LongestTextOrMinWidth()
    {
        var content = new TableContent();
        content.Set(s_rows, ["AA"]);
        var widths = new List<float>();

        content.MeasureColumns(widths, text => 20 * text.Length, text => 10 * text.Length, textMargin: 3, [new(), new(), new() { MinWidth = 50 }]);

        Assert.Equal([46, 46, 50], widths);
    }

    [Theory]
    [InlineData(HorizontalAlignment.Left, 0)]
    [InlineData(HorizontalAlignment.Center, 15)]
    [InlineData(HorizontalAlignment.Right, 30)]
    [InlineData(HorizontalAlignment.Fill, 0)]
    public void AlignmentShift(HorizontalAlignment alignment, float expected)
    {
        var content = new TableContent();
        content.Set(s_rows, header: null);
        content.MeasureColumns([], text => 0, text => 10 * text.Length, textMargin: 0, []);

        Assert.Equal(expected, content.AlignmentShift(1, 0, columnWidth: 70, alignment));
    }
}
