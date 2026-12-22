namespace GodotSharpSome.Drawing2D.Tests;

public class ArcPointCountTest
{
    [Theory]
    [InlineData(0f)]
    [InlineData(0.5f)]
    [InlineData(-3f)]
    [InlineData(float.NaN)]
    public void SmallOrInvalidRadius_FewestPoints(float radius) =>
        Assert.Equal(8, CanvasItemExtension.ArcPointCount(radius));

    [Theory]
    [InlineData(100_000f)]
    [InlineData(float.PositiveInfinity)]
    public void LargeRadius_MostPoints(float radius) =>
        Assert.Equal(256, CanvasItemExtension.ArcPointCount(radius));

    [Theory]
    [InlineData(10f)]
    [InlineData(100f)]
    [InlineData(1000f)]
    public void Sides_DepartFromCircleByQuarterPixelAtMost(float radius)
    {
        var count = CanvasItemExtension.ArcPointCount(radius);

        // the middle of a side is r cos(π/n) from the center
        Assert.True(radius * (1 - MathF.Cos(MathF.PI / count)) <= 0.25f);
    }

    [Fact]
    public void Radius100_FarFewerPointsThanBefore() =>
        Assert.True(CanvasItemExtension.ArcPointCount(100) < 100 * 16 / 10);
}
