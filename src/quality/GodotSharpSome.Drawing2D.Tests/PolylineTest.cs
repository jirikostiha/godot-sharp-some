namespace GodotSharpSome.Drawing2D.Tests;

public class PolylineTest
{
    private static readonly Vector2[] Square = [new(0, 0), new(10, 0), new(10, 10), new(0, 10)];

    [Fact]
    public void Dashed_Open_DashRunsOnAcrossCorner()
    {
        var points = new List<Vector2>();

        new DashedLine(spaceLength: 4, dashLength: 12).AppendPolyline(points, [new(0, 0), new(10, 0), new(10, 10)], closed: false);

        Assert.Equal([new(0, 0), new(10, 0), new(10, 0), new(10, 10)], points);
    }

    [Fact]
    public void Dashed_Closed_WholeDashesOnly()
    {
        var points = new List<Vector2>();

        var count = new DashedLine(spaceLength: 5, dashLength: 15).AppendPolyline(points, Square, closed: true);

        Assert.Equal(2, count);
        Assert.Equal(
            [new(0, 0), new(10, 0), new(10, 0), new(10, 5), new(10, 10), new(0, 10), new(0, 10), new(0, 5)],
            points);
    }

    [Fact]
    public void Dashed_ClosedShorterThanSpace_OneDashAllRound()
    {
        var points = new List<Vector2>();

        var count = DashedLine.Default.AppendPolyline(points, [new(0, 0), new(1, 0), new(1, 1), new(0, 1)], closed: true);

        Assert.Equal(0, count);
        Assert.Equal(8, points.Count);
        Assert.Equal(points[0], points[^1]);
    }

    [Fact]
    public void Dotted_Closed_NoDotRepeatsFirst()
    {
        var points = new List<Vector2>();

        var count = new DottedLine(spaceLength: 3).AppendPolyline(points, Square, closed: true);

        Assert.Equal(10, count);
        Assert.Equal(20, points.Count);
        Assert.Equal(new Vector2(0, 0), points[0]);
        AssertNear(new Vector2(10, 2), points[6]);
        AssertNear(new Vector2(0, 4), points[18]);
    }

    [Fact]
    public void DashDotted_Closed_WholePatternsOnly()
    {
        var points = new List<Vector2>();

        var count = new DashDottedLine(spaceLength: 2, dashLength: 6).AppendPolyline(points, Square, closed: true);

        Assert.Equal(4, count);
        Assert.Equal(16, points.Count);
        Assert.Equal([new(0, 0), new(5, 0)], points.GetRange(0, 2));
        AssertNear(new Vector2(7, 0), points[2]);
        Assert.Equal(new Vector2(10, 0), points[4]);
    }

    [Fact]
    public void DashDotted_ShortLine_NoPointPastEnd()
    {
        // the pattern adapted to so short a line puts its tail past the end, which is where the tail is cut
        var points = DashDottedLine.AppendLine(new List<Vector2>(), Vector2.Zero, new Vector2(15, 0), spaceLength: 10, dashLength: 1);

        Assert.All(points, p => Assert.True(p.X <= 15, $"{p} is past the end"));
    }

    [Fact]
    public void Solid_Closed_EachSideOwnLine()
    {
        var points = new List<Vector2>();

        var count = ((IStraightLineAppender)SolidLine.Default).AppendPolyline(points, Square[..3], closed: true);

        Assert.Equal(3, count);
        Assert.Equal([new(0, 0), new(10, 0), new(10, 0), new(10, 10), new(10, 10), new(0, 0)], points);
    }

    [Fact]
    public void SingleVertex_NothingAppended()
    {
        var points = new List<Vector2>();

        DashedLine.Default.AppendPolyline(points, [Vector2.One], closed: true);

        Assert.Empty(points);
    }

    [Fact]
    public void Multiline_AppendPolyline_NextLineContinuesFromLastVertex()
    {
        var multiline = new Multiline()
            .AppendPolyline([new(0, 0), new(10, 0), new(10, 10)])
            .AppendLine(new Vector2(0, 10));

        Assert.Equal([new(10, 10), new(0, 10)], multiline.Points()[^2..]);
    }

    [Fact]
    public void Multiline_AppendArc_FromStartToEnd()
    {
        var points = new Multiline().AppendArc(Vector2.Zero, 10, 0, Mathf.Pi / 2).Points();

        Assert.Equal(2 * (CanvasItemExtension.ArcPointCount(10, Mathf.Pi / 2) - 1), points.Length);
        AssertNear(new Vector2(10, 0), points[0]);
        AssertNear(new Vector2(0, 10), points[^1]);
    }

    [Fact]
    public void Multiline_AppendCircle_Dashed_PointsOnOrInsideCircle()
    {
        var center = new Vector2(50, 50);

        var points = new Multiline(DashedLine.Default).AppendCircle(center, 40).Points();

        Assert.NotEmpty(points);
        AssertNear(center + new Vector2(40, 0), points[0]);
        Assert.All(points, p => Assert.InRange(p.DistanceTo(center), 39f, 40.001f));
    }

    [Theory]
    [InlineData(10, Mathf.Pi / 2, 5)]
    [InlineData(10, -Mathf.Pi / 2, 5)]
    [InlineData(10, 3 * Mathf.Tau, 16)]
    [InlineData(10, 0, 2)]
    [InlineData(10, float.NaN, 2)]
    public void ArcPointCount_BySweep(float radius, float sweep, int expected)
    {
        Assert.Equal(expected, CanvasItemExtension.ArcPointCount(radius, sweep));
    }

    private static void AssertNear(Vector2 expected, Vector2 actual)
    {
        Assert.Equal(expected.X, actual.X, 4);
        Assert.Equal(expected.Y, actual.Y, 4);
    }
}
