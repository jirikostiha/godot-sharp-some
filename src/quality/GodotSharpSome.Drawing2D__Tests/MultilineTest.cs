namespace GodotSharpSome.Drawing2D.Tests;

public class MultilineTest
{
    [Fact]
    public void PenSetup()
    {
        var points = new List<Vector2>();
        var dotted1 = new DottedLine(3);
        var dashed = new DashedLine(10, 5);
        var dotted2 = new DottedLine(5);

        var ml = new Multiline(points, ("dotted1", dotted1), ("dashed1", dashed), ("dotted2", dotted2));

        Assert.Equal(dotted1, ml.Pen);
        Assert.Equal("dotted1", ml.PenKey);

        ml.SetPen(1);

        Assert.Equal(dashed, ml.Pen);
        Assert.Equal("dashed1", ml.PenKey);

        ml.SetPen("dotted2");

        Assert.Equal(dotted2, ml.Pen);
        Assert.Equal("dotted2", ml.PenKey);
    }

    [Fact]
    public void AppendLine_TwoPoints() =>
        Assert.Equal(2, new Multiline().AppendLine(Vector2.Zero, Vector2.One).Points().Length);

    [Fact]
    public void AppendLineByOnePoint()
    {
        var points = new Multiline().AppendLine(Vector2.Zero, Vector2.Right)
            .AppendLine(Vector2.One).Points();

        Assert.Equal(1d, points.ElementAt(2).X, 6);
        Assert.Equal(0d, points.ElementAt(2).Y, 6);
        Assert.Equal(1d, points.Last().X, 6);
        Assert.Equal(1d, points.Last().Y, 6);
    }

    [Fact]
    public void AppendLineFromRef_TwoSpecificPoints()
    {
        var points = new Multiline().AppendLineFromRef(Vector2.Zero, Vector2.Right, Mathf.Pi / 2f, 1).Points();

        Assert.Equal(2, points.Length);
        Assert.Equal(1d, points.Last().X, 6);
        Assert.Equal(1d, points.Last().Y, 6);
    }

    [Fact]
    public void AppendDot_TwoPoints() =>
        Assert.Equal(2, new Multiline().AppendDot(Vector2.Zero).Points().Length);

    [Fact]
    public void AppendDotByDottedLine_TwoPoints()
    {
        var points = new Multiline(("", new DottedLine())).AppendDot(Vector2.Zero).Points();
        Assert.Equal(2, points.Length);

        Assert.Equal(0d, points.First().X, 6);
        Assert.Equal(0d, points.First().Y, 6);
        Assert.Equal(0d, points.Last().X, 6);
        Assert.Equal(1d, points.Last().Y, 6);
    }

    [Fact]
    public void AppendDots_FourPoints() =>
        Assert.Equal(4, new Multiline().AppendDots(new[] { Vector2.Zero, Vector2.One }).Points().Length);

    [Fact]
    public void AppendTriangle_SixPoints() =>
        Assert.Equal(6, new Multiline().AppendTriangle(Vector2.Zero, Vector2.Up, Vector2.Right).Points().Length);

    [Fact]
    public void AppendRectangle_EightPoints() =>
        Assert.Equal(8, new Multiline().AppendRectangle(Vector2.Zero, Vector2.One, 1).Points().Length);

    [Fact]
    public void AppendCross_FourPoints() =>
        Assert.Equal(4, new Multiline().AppendCross(Vector2.Zero, 1).Points().Length);

    [Fact]
    public void AppendCross2_EightPoints() =>
        Assert.Equal(8, new Multiline().AppendCross2(Vector2.Zero, 2, 1).Points().Length);

    [Fact]
    public void AppendArrow_SixPoints() =>
        Assert.Equal(6, new Multiline().AppendArrow(Vector2.Zero, Vector2.Up, 4).Points().Length);

    [Fact]
    public void AppendDoubleArrow_TenPoints() =>
        Assert.Equal(10, new Multiline().AppendDoubleArrow(Vector2.Zero, Vector2.Up, 4).Points().Length);

    [Fact]
    public void AppendVectorsAbsolutely_TwelvePoints() =>
        Assert.Equal(12, new Multiline().AppendVectorsAbsolutely(Vector2.Zero, new Vector2[] { new(1, 0), new(0, 1) }).Points().Length);

    [Fact]
    public void AppendVectorsRelatively_TwelvePoints() =>
        Assert.Equal(12, new Multiline().AppendVectorsRelatively(Vector2.Zero, new Vector2[] { new(1, 0), new(0, 1) }).Points().Length);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AppendVectors_HeadRadius_SetsHeadLength(bool relatively)
    {
        Vector2[] vectors = [new(100, 0)];
        var ml = new Multiline();
        var points = (relatively
            ? ml.AppendVectorsRelatively(Vector2.Zero, vectors, headRadius: 5)
            : ml.AppendVectorsAbsolutely(Vector2.Zero, vectors, headRadius: 5)).Points();

        // the body, then the two sides of the head, each from the top
        Assert.Equal(5, points[2].DistanceTo(points[3]), 4);
        Assert.Equal(5, points[4].DistanceTo(points[5]), 4);
    }

    [Theory]
    [InlineData(40, 14)]
    [InlineData(64, 16)]
    [InlineData(200, 20)]
    public void AppendVectors_NoHeadRadius_QuarterOfVectorFrom14To20(float length, float head)
    {
        var points = new Multiline().AppendVectorsAbsolutely(Vector2.Zero, [new Vector2(length, 0)]).Points();

        Assert.Equal(head, points[2].DistanceTo(points[3]), 4);
    }

    [Fact]
    public void RotateByAngles_UsesTheAngles()
    {
        var points = new Multiline().AppendLine(Vector2.Zero, Vector2.Right)
            .Rotate(Vector2.Zero, Mathf.Pi / 2f, Mathf.Pi).Points();

        Assert.Equal(6, points.Length);
        Assert.Equal(0d, points[3].X, 5);
        Assert.Equal(1d, points[3].Y, 5);
        Assert.Equal(-1d, points[5].X, 5);
        Assert.Equal(0d, points[5].Y, 5);
    }

    [Fact]
    public void Plus_ChangesNeitherOperand()
    {
        var a = new Multiline().AppendLine(Vector2.Zero, Vector2.Right);
        var b = new Multiline().AppendLine(Vector2.Up, Vector2.One);

        var sum = a + b;

        Assert.Equal(4, sum.Points().Length);
        Assert.Equal(2, a.Points().Length);
        Assert.Equal(2, b.Points().Length);
    }

    [Fact]
    public void Plus_KeepsPenOfLeftOperand()
    {
        var a = new Multiline(("dotted", new DottedLine(1)));
        var b = new Multiline().AppendLine(Vector2.Zero, Vector2.Right);

        var sum = (a + b).AppendLine(Vector2.Zero, Vector2.Right * 10);

        // the dotted pen draws the line as more than one segment
        Assert.True(sum.Points().Length > 4);
    }

    [Fact]
    public void AppendLineWithOffsets_Chains()
    {
        var points = new Multiline()
            .AppendLine(Vector2.Zero, 1, Vector2.Right * 10, 2)
            .AppendLine(Vector2.Up, Vector2.One)
            .Points();

        Assert.Equal(4, points.Length);
        Assert.Equal(1d, points[0].X, 5);
        Assert.Equal(8d, points[1].X, 5);
    }

    [Fact]
    public void Append_Itself_DoublesPoints()
    {
        var a = new Multiline().AppendLine(Vector2.Zero, Vector2.Right);

        Assert.Equal(4, a.Append(a).Points().Length);
    }

    [Fact]
    public void AppendLineByOnePoint_DottedPen_StartsAtEndOfLastLine()
    {
        var end = Vector2.Right * 10;
        int first = new Multiline(("", new DottedLine(1))).AppendLine(Vector2.Zero, end).Points().Length;

        var points = new Multiline(("", new DottedLine(1)))
            .AppendLine(Vector2.Zero, end).AppendLine(end + Vector2.Up * 10).Points();

        // the next line starts at the end of the first one, not a pixel below its last dot
        Assert.Equal(10d, points[first].X, 5);
        Assert.Equal(0d, points[first].Y, 5);
    }

    public static TheoryData<Func<Multiline, Multiline>, Vector2> Continuations => new()
    {
        { x => x.Append(new Multiline()), new(10, 0) },
        { x => x + new Multiline(), new(10, 0) },
        { x => new Multiline(new DottedLine(3)).Append(x), new(10, 0) },
        { x => new Multiline(new DottedLine(3)) + x, new(10, 0) },
        { x => x.Append(x), new(10, 0) },
        { x => x.MirrorX(5), new(10, 10) },
        { x => x.Rotate(Vector2.Zero, Mathf.Pi / 2), new(0, 10) },
        { x => x.Rotate(Vector2.Zero, Mathf.Pi / 4, 2), new(0, 10) },
        { x => x.Rotate(Vector2.Zero, [1, Mathf.Pi / 2]), new(0, 10) },
    };

    [Theory]
    [MemberData(nameof(Continuations), DisableDiscoveryEnumeration = true)]
    public void AppendLineByOnePoint_AfterCopying_StartsAtEndOfLastLine(Func<Multiline, Multiline> copy, Vector2 end)
    {
        var ml = copy(new Multiline(new DottedLine(3)).AppendLine(Vector2.Zero, Vector2.Right * 10));
        int count = ml.Points().Length;

        TestAssert.Near(end, ml.AppendLine(new Vector2(50, 50)).Points()[count]);
    }

    [Fact]
    public void AppendLineByOnePoint_NoLine_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new Multiline().AppendLine(Vector2.One));

    [Fact]
    public void AppendLineByOnePoint_ListEditedByCaller_StartsAtItsLastPoint()
    {
        var list = new List<Vector2>();
        var ml = new Multiline(list).AppendLine(Vector2.Zero, Vector2.Right);

        list.Add(new Vector2(5, 5));
        list.Add(new Vector2(7, 7));
        var points = ml.AppendLine(Vector2.One).Points();

        Assert.Equal(7d, points[4].X, 5);
        Assert.Equal(7d, points[4].Y, 5);
    }

    [Fact]
    public void AppendRegularConvexPolygon_ZeroVertices_AppendsNothing() =>
        Assert.Empty(new Multiline().AppendRegularConvexPolygon(Vector2.Zero, 10, 0, 0).Points());

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void AppendArc_MoreThanATurn_IsAWholeCircle(int direction)
    {
        const float radius = 100;
        var points = new Multiline(new SolidLine()).AppendArc(Vector2.Zero, radius, 0, direction * 10 * Mathf.Tau).Points();

        for (int i = 0; i < points.Length; i += 2)
            Assert.InRange(((points[i] + points[i + 1]) / 2).Length(), radius - 0.26f, radius);

        Assert.Equal(0, points[^1].DistanceTo(points[0]), 0.001f);
    }
}
