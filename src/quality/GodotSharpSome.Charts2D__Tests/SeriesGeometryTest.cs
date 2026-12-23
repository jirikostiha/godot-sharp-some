using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D.Tests;

public class SeriesGeometryTest
{
    // one canvas unit per value, so that the shapes can be compared with the data
    private static readonly CoordinateSystemLayout s_layout = CreateUnitLayout();

    [Fact]
    public void AppendLine_PointsInside_AllSides()
    {
        var multiline = AppendLine(new(0, 0), new(10, 10), new(20, 0));

        Assert.Equal([Map(0, 0), Map(10, 10), Map(10, 10), Map(20, 0)], multiline.Points());
    }

    [Fact]
    public void AppendLine_OutAndBack_CutAtBorder()
    {
        var multiline = AppendLine(new(0, 90), new(20, 110), new(40, 90));

        AssertPoints([Map(0, 90), Map(10, 100), Map(30, 100), Map(40, 90)], multiline);
    }

    [Fact]
    public void AppendLine_FlatRoundedOverBorder_Kept() =>
        Assert.Equal(1, AppendLine(new(0, 100.005f), new(50, 100.005f)).Segments);

    [Fact]
    public void AppendCandles_FlatRoundedOverBorder_Kept()
    {
        var (_, bodies) = AppendCandles(new Candle { Open = 100.005f, High = 100.005f, Low = 100.005f, Close = 100.005f });

        Assert.Single(bodies);
    }

    [Fact]
    public void AppendLine_BothEndsOutside_PartInside()
    {
        var multiline = AppendLine(new(-10, 50), new(110, 50));

        AssertPoints([Map(0, 50), Map(100, 50)], multiline);
    }

    [Fact]
    public void AppendLine_NotANumber_Gap()
    {
        var multiline = AppendLine(new(0, 0), new(10, 10), new(20, float.NaN), new(30, 0), new(40, 0));

        Assert.Equal([Map(0, 0), Map(10, 10), Map(30, 0), Map(40, 0)], multiline.Points());
    }

    [Fact]
    public void AppendLine_DensePoints_LeftOutButLastKept()
    {
        var points = Enumerable.Range(0, 10_001).Select(i => new Vector2(i / 1000f, 0)).ToArray();

        var multiline = AppendLine(points);

        Assert.InRange(multiline.Segments, 10, 21);
        Assert.Equal(Map(10, 0), multiline.Points()[^1]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void AppendLine_TooFewPoints_Nothing(int count) =>
        Assert.Equal(0, AppendLine(new Vector2[count]).Segments);

    [Fact]
    public void AppendLine_Again_NoAllocation()
    {
        var series = new LineSeries<int>(i => i % 100) { Data = Enumerable.Range(0, 100).ToArray() };
        var (geometry, multiline) = (new SeriesGeometry(), Multiline.FourLineTypes());
        for (int i = 0; i < 3; i++)
            geometry.AppendLine(multiline.Clear(), series, s_layout);

        var before = GC.GetAllocatedBytesForCurrentThread();
        geometry.AppendLine(multiline.Clear(), series, s_layout);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public void AppendPoints_OnlyInside()
    {
        var points = new List<Vector2>();

        SeriesGeometry.AppendPoints(points, new LineSeries { Data = [new(0, 0), new(-1, 0), new(5, float.NaN), new(100, 100)] }, s_layout);

        Assert.Equal([Map(0, 0), Map(100, 100)], points);
    }

    [Fact]
    public void AppendPoints_RoundedOverBorder_Kept()
    {
        var points = new List<Vector2>();

        SeriesGeometry.AppendPoints(points, new LineSeries { Data = [new(50, 100.005f), new(50, 100.02f)] }, s_layout);

        Assert.Single(points);
    }

    [Fact]
    public void AppendCandles_NoBodyWidth_WicksDrawn()
    {
        var multiline = Multiline.FourLineTypes();
        var series = new CandleSeries<Candle>(_ => 50, c => c) { BodyWidth = 0, Data = [new Candle { Open = 20, High = 40, Low = 10, Close = 30 }] };

        SeriesGeometry.AppendCandles(multiline, [], series, s_layout);

        Assert.Contains(Map(50, 40), multiline.Points());
        Assert.Contains(Map(50, 10), multiline.Points());
    }

    [Fact]
    public void AppendCandles_Rising_WicksAndBody()
    {
        var (multiline, bodies) = AppendCandles(new Candle { Open = 20, High = 40, Low = 10, Close = 30 });

        // four sides and two wicks
        Assert.Equal(6, multiline.Segments);
        var (body, isRising) = Assert.Single(bodies);
        Assert.True(isRising);
        Assert.Equal(10, body.Size.Y, 0.001f);
        Assert.Equal(Map(0, 30).Y, body.Position.Y, 0.001f);
    }

    [Fact]
    public void AppendCandles_NoWicks_BodyOnly()
    {
        var (multiline, bodies) = AppendCandles(new Candle { Open = 30, High = 30, Low = 20, Close = 20 });

        Assert.Equal(4, multiline.Segments);
        Assert.False(Assert.Single(bodies).IsRising);
    }

    [Fact]
    public void AppendCandles_BodyAbovePlot_OnlyLowerWick()
    {
        var (multiline, bodies) = AppendCandles(new Candle { Open = 110, High = 130, Low = 90, Close = 120 });

        Assert.Equal(1, multiline.Segments);
        Assert.Empty(bodies);
    }

    [Fact]
    public void AppendCandles_NotANumberOrOutside_Nothing()
    {
        var (multiline, bodies) = AppendCandles(
            new Candle { Open = float.NaN, High = 40, Low = 10, Close = 30 },
            new Candle { Open = 120, High = 140, Low = 110, Close = 130 });

        Assert.Equal(0, multiline.Segments);
        Assert.Empty(bodies);
    }

    [Theory]
    [InlineData(20, 30)]
    [InlineData(30, 20)]
    public void AppendCandles_Crossed_LineInDirectionOfValues(float open, float close)
    {
        var multiline = Multiline.FourLineTypes();
        var bodies = new List<(Rect2, bool)>();
        var series = new CandleSeries<Candle>(_ => 50, c => c) { IsCrossed = true, Data = [new Candle { Open = open, High = 30, Low = 20, Close = close }] };

        SeriesGeometry.AppendCandles(multiline, bodies, series, s_layout);

        Assert.Empty(bodies);
        var cross = multiline.Points()[^2..];
        Assert.True(cross[0].X < cross[1].X);
        Assert.Equal(Map(0, open).Y, cross[0].Y, 0.001f);
        Assert.Equal(Map(0, close).Y, cross[1].Y, 0.001f);
    }

    private static Vector2 Map(float x, float y) => s_layout.Map(new Vector2(x, y));

    private static Multiline AppendLine(params Vector2[] points)
    {
        var multiline = Multiline.FourLineTypes();
        new SeriesGeometry().AppendLine(multiline, new LineSeries { Data = points }, s_layout);

        return multiline;
    }

    private static (Multiline, List<(Rect2 Body, bool IsRising)>) AppendCandles(params Candle[] candles)
    {
        var multiline = Multiline.FourLineTypes();
        var bodies = new List<(Rect2, bool)>();
        SeriesGeometry.AppendCandles(multiline, bodies, new CandleSeries<Candle>(_ => 50, c => c) { Data = candles }, s_layout);

        return (multiline, bodies);
    }

    private static void AssertPoints(Vector2[] expected, Multiline actual)
    {
        Assert.Equal(expected.Length, actual.Points().Length);
        Assert.All(expected.Zip(actual.Points()), pair => Assert.True(pair.First.DistanceTo(pair.Second) < 0.02f, $"{pair}"));
    }

    private static CoordinateSystemLayout CreateUnitLayout()
    {
        var axis = new AxisOptions { Max = 100, MaxTickParts = 0 };
        var area = new Rect2(0, 0, 100, 100);
        var options = new CoordinateSystemOptions { XAxis = axis, YAxis = axis };
        var plot = CoordinateSystemLayoutTest.Arrange(area, options).Plot;

        return CoordinateSystemLayoutTest.Arrange(new Rect2(0, 0, 2 * area.Size - plot.Size), options);
    }
}
