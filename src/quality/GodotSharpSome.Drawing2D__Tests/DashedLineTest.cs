namespace GodotSharpSome.Drawing2D.Tests;

public class DashedLineTest
{
    [Fact]
    public void AppendLine_X_ContainsFourPoints()
    {
        var points = new List<Vector2>();

        new DashedLine(2, 4).AppendLine(points, Vector2.Zero, Vector2.Right * 10);

        Assert.Equal(4, points.Count);
        Assert.Equal(4, points.ElementAt(1).X);
        Assert.Equal(6, points.ElementAt(2).X);
    }

    [Fact]
    public void AppendLine_XAdapted_ContainsSixPoints()
    {
        var points = new List<Vector2>();

        new DashedLine(2, 3).AppendLine(points, Vector2.Zero, Vector2.Right * 12);

        Assert.Equal(6, points.Count);
        Assert.Equal(12, points.ElementAt(5).X);
    }

    [Fact]
    public void AppendLine_Y_ContainsFourPoints()
    {
        var points = new List<Vector2>();

        new DashedLine(2, 4).AppendLine(points, Vector2.Zero, Vector2.Down * 10);

        Assert.Equal(4, points.Count);
        Assert.Equal(4, points.ElementAt(1).Y);
        Assert.Equal(6, points.ElementAt(2).Y);
    }

    [Fact]
    public void AppendLine_ShorterThanDash_StaysOnLine()
    {
        var points = new List<Vector2>();

        new DashedLine(8, 12).AppendLine(points, Vector2.Zero, Vector2.Right * 5);

        Assert.Equal(2, points.Count);
        Assert.Equal(0, points[0].X, 6);
        Assert.Equal(5, points[1].X, 6);
    }

    [Theory]
    [InlineData(0, 8, 12)]
    [InlineData(5, 8, 12)]
    [InlineData(100, 8, 12)]
    [InlineData(1000, 1, 1)]
    public void Line_SameAsAppendLine(float length, float space, float dash)
    {
        var points = new List<Vector2>();
        DashedLine.AppendLine(points, Vector2.Zero, Vector2.Right * length, space, dash);

        Assert.Equal(points, DashedLine.Line(Vector2.Zero, Vector2.Right * length, space, dash));
    }

    [Fact]
    public void StaticAppendLine_SameOrderAsConstructor_SameAsInstance()
    {
        var fromInstance = new List<Vector2>();
        var fromStatic = new List<Vector2>();

        new DashedLine(2, 4).AppendLine(fromInstance, Vector2.Zero, Vector2.Right * 30);
        DashedLine.AppendLine(fromStatic, Vector2.Zero, Vector2.Right * 30, 2, 4);

        Assert.Equal(fromInstance, fromStatic);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1.5f)]
    public void AppendLine_ZeroOrTinyLength_HasFinitePoints(float length)
    {
        var points = new List<Vector2>();

        new DashedLine(8, 12).AppendLine(points, Vector2.Zero, Vector2.Right * length);
        new DashDottedLine(8, 12).AppendLine(points, Vector2.Zero, Vector2.Right * length);

        Assert.All(points, point => Assert.True(float.IsFinite(point.X) && float.IsFinite(point.Y)));
    }
}
