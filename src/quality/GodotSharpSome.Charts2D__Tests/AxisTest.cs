namespace GodotSharpSome.Charts2D.Tests;

public class AxisTest
{
    [Theory]
    [InlineData(-10, 200)]
    [InlineData(0, 150)]
    [InlineData(10, 100)]
    [InlineData(20, 50)]
    public void Scale_MapAndUnmap_AxisUp(float value, float coordinate)
    {
        var scale = new AxisScale(-10, 10, start: 200, end: 100);

        Assert.Equal(coordinate, scale.Map(value), 0.001f);
        Assert.Equal(value, scale.Unmap(coordinate), 0.001f);
        Assert.Equal(5, scale.UnitLength, 0.001f);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(float.NaN, 1)]
    [InlineData(0, float.PositiveInfinity)]
    [InlineData(0, 1e-39f)]
    public void Scale_NoRange_MapsToStart(float min, float max)
    {
        var scale = new AxisScale(min, max, 10, 20);

        Assert.Equal(0, scale.UnitLength);
        Assert.Equal(min, scale.Unmap(15));
    }

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(10, 9, 2)]
    [InlineData(10, 5, 2)]
    [InlineData(10, 4, 5)]
    [InlineData(10, 1, 10)]
    [InlineData(1, 10, 0.1)]
    [InlineData(0.3, 3, 0.1)]
    [InlineData(1234, 10, 200)]
    [InlineData(6001, 10, 1000)]
    public void Step(double range, int maxParts, double expected) =>
        Assert.Equal(expected, AxisTicks.Step(range, maxParts), 1e-9);

    [Fact]
    public void Step_FloatRange_NotWidenedByRounding() =>
        Assert.Equal(0.1, AxisTicks.Step((double)0.3f - 0.1f, 2), 1e-9);

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(double.NaN, 5)]
    [InlineData(double.PositiveInfinity, 5)]
    [InlineData(1, 0)]
    public void Step_InvalidArgument_Throws(double range, int maxParts) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => AxisTicks.Step(range, maxParts));

    [Fact]
    public void Fill_MultiplesInRange_BothEndsIncluded()
    {
        var ticks = new List<double>();

        AxisTicks.Fill(ticks, -0.2, 0.3, 0.1);

        Assert.Equal([-0.2, -0.1, 0, 0.1, 0.2, 0.3], ticks, (a, b) => Math.Abs(a - b) < 1e-9);
    }

    [Theory]
    [InlineData(1, 10, 0)]
    [InlineData(1, 10, -1)]
    [InlineData(1, 10, double.NaN)]
    [InlineData(1, 10, double.PositiveInfinity)]
    [InlineData(1, double.PositiveInfinity, 1)]
    public void Fill_InvalidArgument_Throws(double min, double max, double step) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => AxisTicks.Fill([], min, max, step));

    [Theory]
    [InlineData(5, 1, "5")]
    [InlineData(0.30000000000000004, 0.1, "0.3")]
    [InlineData(1, 0.05, "1.00")]
    [InlineData(-200, 100, "-200")]
    [InlineData(20000000, 10000000, "2E+7")]
    [InlineData(12340100, 100, "1.23401E+7")]
    [InlineData(0, 1e-8, "0E+0")]
    public void Format(double value, double step, string expected) =>
        Assert.Equal(expected, AxisTicks.Format(value, step));
}
