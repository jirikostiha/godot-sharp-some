namespace GodotSharpSome.Drawing2D.Tests;

public class DottedLineTest
{
    [Theory]
    [InlineData(0, 3)]
    [InlineData(7, 3)]
    [InlineData(10, 3)]
    [InlineData(999, 1)]
    public void Line_SameAsAppendLine(float length, float space)
    {
        var points = new List<Vector2>();
        DottedLine.AppendLine(points, Vector2.Zero, Vector2.Right * length, space);

        Assert.Equal(points, DottedLine.Line(Vector2.Zero, Vector2.Right * length, space));
    }

    [Fact]
    public void AppendLine_X_ContainsSixPoints()
    {
        var points = new List<Vector2>();

        new DottedLine(4).AppendLine(points, Vector2.Zero, Vector2.Right * 11);

        Assert.Equal(6, points.Count);
        Assert.Equal(0, points.ElementAt(1).X);
        Assert.Equal(5, points.ElementAt(2).X);
        Assert.Equal(5, points.ElementAt(3).X);
        Assert.Equal(10, points.ElementAt(4).X);
    }

    [Fact]
    public void AppendLine_XAdapted_ContainsSixPoints()
    {
        var points = new List<Vector2>();

        new DottedLine(4).AppendLine(points, Vector2.Zero, Vector2.Right * 10);

        Assert.Equal(6, points.Count);
        Assert.Equal(9, points.ElementAt(4).X);
    }

    [Fact]
    public void AppendLine_Y_ContainsSixPoints()
    {
        var points = new List<Vector2>();

        new DottedLine(4).AppendLine(points, Vector2.Zero, Vector2.Down * 11);

        Assert.Equal(6, points.Count);
        Assert.Equal(0, points.ElementAt(0).Y);
        Assert.Equal(11, points.ElementAt(5).Y);
    }

    [Fact]
    public void AppendLine_ShorterThanDot_ContainsOneDotAtStart()
    {
        var points = new List<Vector2>();

        new DottedLine(0).AppendLine(points, Vector2.Zero, Vector2.Right * 0.6f);

        Assert.Equal(2, points.Count);
        Assert.Equal(Vector2.Zero, points.ElementAt(0));
    }

    [Theory]
    [InlineData(2.5f, new[] { 0, 1.5f })]
    [InlineData(1.5f, new[] { 0f })]
    public void Line_ShorterThanSpace_DotAtBothEndsWhenBothFit(float length, float[] dots)
    {
        var points = DottedLine.Line(Vector2.Zero, Vector2.Right * length, 8);

        Assert.Equal(dots, points.Where((_, i) => i % 2 == 0).Select(p => p.X));
    }
}