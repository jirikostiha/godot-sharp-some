namespace GodotSharpSome.Charts2D.Tests;

public class ChartVisualizerTest
{
    [Fact]
    public void Options_Null_Throws()
    {
        var visualizer = new ChartVisualizer(null!);

        Assert.Throws<ArgumentNullException>(() => visualizer.Options = null!);
    }

    [Fact]
    public void TryGetRange_AllSeries_NotANumberLeftOut()
    {
        Series[] series =
        [
            new LineSeries { Data = [new(-1, 5), new(3, float.NaN)] },
            new CandleSeries { BodyWidth = 1, Data = [new() { Open = 1, High = 9, Low = -2, Close = 3 }] },
        ];

        Assert.True(ChartVisualizer.TryGetRange(series, out var min, out var max));

        Assert.Equal((new Vector2(-1, -2), new Vector2(0.5f, 9)), (min, max));
    }

    [Fact]
    public void TryGetRange_NoData_False() =>
        Assert.False(ChartVisualizer.TryGetRange([new LineSeries()], out _, out _));

    [Theory]
    [InlineData(0.3f, 9.2f, 0, 10)]
    [InlineData(0, 10, 0, 10)]
    [InlineData(-13, 88, -20, 100)]
    [InlineData(5, 5, 4.5f, 5.5f)]
    public void SetRange_WidenedToWholeTicks(float min, float max, float expectedMin, float expectedMax)
    {
        var axis = new AxisOptions();

        ChartVisualizer.SetRange(axis, min, max);

        Assert.Equal((expectedMin, expectedMax), (axis.Min, axis.Max));
    }

    [Fact]
    public void Candle_With_NextValue()
    {
        var candle = new Candle { Open = 2, High = 3, Low = 1, Close = 2 }.With(5).With(0);

        Assert.Equal(new Candle { Open = 2, High = 5, Low = 0, Close = 0 }, candle);
        Assert.False(candle.IsRising);
    }
}
