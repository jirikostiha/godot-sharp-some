namespace GodotSharpSome.Charts2D.Tests;

public class CoordinateSystemLayoutTest
{
    private static readonly TextMeasure s_text = new(text => 6 * text.Length, Height: 10);

    [Fact]
    public void Arrange_AxesWithTextsInArea()
    {
        var area = new Rect2(10, 20, 300, 200);

        var layout = Arrange(area, Options(100, 1));

        Assert.True(area.Encloses(layout.Plot));
        Assert.Equal(new Vector2(layout.Plot.Position.X, layout.Plot.End.Y), layout.Map(Vector2.Zero));
        Assert.Equal(new Vector2(layout.Plot.End.X, layout.Plot.Position.Y), layout.Map(new Vector2(100, 1)));
        Assert.True(layout.Plot.Position.X - layout.YTicks.Max(t => t.TextWidth) >= area.Position.X);
        Assert.True(layout.Plot.End.Y + s_text.Height <= area.End.Y);
    }

    [Fact]
    public void Arrange_GridLinesAtTicks()
    {
        var layout = Arrange(new Rect2(0, 0, 300, 200), Options(100, 1));

        Assert.Equal(layout.XTicks.Select(t => t.Position), layout.Grid.X.ToArray());
        Assert.Equal(layout.YTicks.Select(t => t.Position).Reverse(), layout.Grid.Y.ToArray());
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(200)]
    [InlineData(100)]
    public void Arrange_AnyWidth_TextsOfTicksDoNotOverlap(float width)
    {
        var layout = Arrange(new Rect2(0, 0, width, 200), Options(1000, 1));

        Assert.NotEmpty(layout.XTicks);
        Assert.All(layout.XTicks.Zip(layout.XTicks.Skip(1)), pair =>
            Assert.True(pair.First.Position + pair.First.TextWidth / 2 < pair.Second.Position - pair.Second.TextWidth / 2));
    }

    [Fact]
    public void Arrange_LongLastText_InArea()
    {
        var area = new Rect2(0, 0, 300, 200);

        var layout = Arrange(area, Options(1000000, 1));

        var last = layout.XTicks[^1];
        Assert.True(last.TextWidth / 2 > CoordinateSystemLayout.ArrowLength);
        Assert.True(last.Position + last.TextWidth / 2 <= area.End.X + 0.01f);
    }

    [Fact]
    public void Arrange_LongFirstText_InArea()
    {
        var area = new Rect2(10, 0, 300, 200);
        var options = Options(1000010, 1);
        (options.XAxis.Min, options.YAxis.MaxTickParts) = (1000000, 0);

        var first = Arrange(area, options).XTicks[0];

        Assert.True(first.Position - first.TextWidth / 2 >= area.Position.X - 0.01f);
    }

    [Fact]
    public void Arrange_HugeMaxTickParts_OnlyTicksWithRoom()
    {
        var options = Options(100, 1);
        (options.XAxis.MaxTickParts, options.YAxis.MaxTickParts) = (int.MaxValue, int.MaxValue);

        var layout = Arrange(new Rect2(0, 0, 300, 200), options);

        Assert.InRange(layout.XTicks.Count, 2, 100);
        Assert.InRange(layout.YTicks.Count, 2, 20);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Arrange_TooSmallArea_NoTicks(float size)
    {
        var layout = Arrange(new Rect2(0, 0, size, size), Options(100, 1));

        Assert.Empty(layout.XTicks);
        Assert.Empty(layout.YTicks);
        Assert.True(layout.Plot.Size.X >= 0 && layout.Plot.Size.Y >= 0);
    }

    [Theory]
    [InlineData(0, float.NaN)]
    [InlineData(1e-37f, 1e-37f)] // too narrow for a float scale
    public void Arrange_NoRange_NoTicks(float xMax, float yMax)
    {
        var layout = Arrange(new Rect2(0, 0, 300, 200), Options(xMax, yMax));

        Assert.Empty(layout.XTicks);
        Assert.Empty(layout.YTicks);
    }

    [Fact]
    public void Unmap_Mapped_SamePoint()
    {
        var layout = Arrange(new Rect2(0, 0, 300, 200), Options(100, 1));

        var point = layout.Unmap(layout.Map(new Vector2(30, 0.7f)));

        Assert.Equal(30, point.X, 0.001f);
        Assert.Equal(0.7f, point.Y, 0.001f);
    }

    internal static CoordinateSystemLayout Arrange(Rect2 area, CoordinateSystemOptions options)
    {
        var layout = new CoordinateSystemLayout();
        layout.Arrange(area, options, s_text, s_text);

        return layout;
    }

    private static CoordinateSystemOptions Options(float xMax, float yMax) =>
        new() { XAxis = new() { Max = xMax }, YAxis = new() { Max = yMax } };
}
