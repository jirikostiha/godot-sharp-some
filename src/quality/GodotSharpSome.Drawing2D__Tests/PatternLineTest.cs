namespace GodotSharpSome.Drawing2D.Tests;

public class PatternLineTest
{
    [Fact]
    public void Custom_DashTwoDots_DashesStretchedSpacesKept()
    {
        var points = new List<Vector2>();

        var count = new PatternLine(10, 4, 0, 4, 0, 4).AppendLine(points, Vector2.Zero, new Vector2(100, 0));

        Assert.Equal(4, count);
        Assert.Equal(4 * 6 + 2, points.Count);
        TestAssert.Near(new Vector2(8.8f, 0), points[1]);
        TestAssert.Near(new Vector2(12.8f, 0), points[2]);
        TestAssert.Near(new Vector2(17.8f, 0), points[4]);
        Assert.Equal(new Vector2(100, 0), points[^1]);
    }

    [Fact]
    public void Custom_SameAsDashDotted()
    {
        var custom = new List<Vector2>();
        var dashDotted = new List<Vector2>();

        new PatternLine(16, 6, 0, 6).AppendLine(custom, Vector2.Zero, new Vector2(123, 45));
        DashDottedLine.Default.AppendLine(dashDotted, Vector2.Zero, new Vector2(123, 45));

        Assert.Equal(dashDotted, custom);
    }

    [Theory]
    [InlineData(new float[0])]
    [InlineData(new float[] { 10 })]
    [InlineData(new float[] { 10, -1 })]
    [InlineData(new float[] { float.NaN, 1 })]
    [InlineData(new float[] { 1, float.PositiveInfinity })]
    public void Invalid_Throws(float[] lengths)
    {
        Assert.Throws<ArgumentException>(() => new PatternLine(lengths));
    }

    [Fact]
    public void Lengths_CopiedFromArgument()
    {
        var lengths = new float[] { 10, 4 };
        var pattern = new PatternLine(lengths);

        lengths[0] = 1;

        Assert.Equal(10, pattern.Lengths[0]);
    }

    private static readonly Vector2[] s_square = [new(0, 0), new(10, 0), new(10, 10), new(0, 10)];

    [Fact]
    public void Offset_Closed_PatternShifted()
    {
        var points = new List<Vector2>();

        new PatternLine(5, 5).WithOffset(2).AppendPolyline(points, s_square, closed: true);

        Assert.Equal(8, points.Count);
        Assert.Equal([new(2, 0), new(7, 0)], points.GetRange(0, 2));
    }

    [Fact]
    public void Offset_Closed_DashAcrossFirstVertexSplit()
    {
        var points = new List<Vector2>();

        new PatternLine(5, 5).WithOffset(7).AppendPolyline(points, s_square, closed: true);

        Assert.Equal([new(0, 0), new(2, 0)], points.GetRange(0, 2));
        Assert.Equal([new(0, 3), new(0, 0)], points.GetRange(points.Count - 2, 2));
    }

    [Fact]
    public void Offset_WholePeriod_SameAsNone()
    {
        var shifted = new List<Vector2>();
        var plain = new List<Vector2>();

        new PatternLine(5, 5).WithOffset(-20).AppendPolyline(shifted, s_square, closed: true);
        new PatternLine(5, 5).AppendPolyline(plain, s_square, closed: true);

        Assert.Equal(plain, shifted);
    }

    [Fact]
    public void WithOffset_KeepsLengths()
    {
        var pattern = new PatternLine(10, 4, 0, 4).WithOffset(3);

        Assert.Equal(3, pattern.Offset);
        Assert.Equal([10f, 4, 0, 4], pattern.Lengths.ToArray());
    }

    [Fact]
    public void Adapt_MoreRepetitionsThanFixedPartsFit_CountLimited()
    {
        var count = PatternLine.Adapt(58, [1, 9.5f, 0, 9.5f], false, out var dashScale, out _);

        Assert.Equal(2, count);
        Assert.Equal(6, dashScale, 4);
    }

    [Fact]
    public void Adapt_ShorterThanFixedPart_TailOnly()
    {
        Assert.Equal(0, PatternLine.Adapt(15, [1, 21], false, out _, out _));
    }

    [Fact]
    public void Adapt_Dotted_NoRoomForSpace_TailOnly()
    {
        Assert.Equal(0, PatternLine.Adapt(1.2f, [0, 0.5f], false, out _, out _));
    }

    [Fact]
    public void Adapt_Closed_MoreRepetitionsThanFixedPartsFit_CountLimited()
    {
        var count = PatternLine.Adapt(29.5f, [0.1f, 10], true, out var dashScale, out _);

        Assert.Equal(2, count);
        Assert.Equal(4.75f, 0.1f * dashScale, 4);
    }

    [Fact]
    public void DashDotted_ShortLine_NoPointBeforeStart()
    {
        var points = DashDottedLine.AppendLine(new List<Vector2>(), Vector2.Zero, new Vector2(58, 0), spaceLength: 9.5f, dashLength: 1);

        Assert.All(points, p => Assert.InRange(p.X, 0, 58));
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(1e20f)]
    public void LineOfNoFiniteLength_TailOnly(float x)
    {
        foreach (var pattern in new PatternLine[] { new(12, 8), new(0, 3), new(16, 6, 0, 6) })
        {
            var points = new List<Vector2>();

            Assert.Equal(0, pattern.AppendLine(points, Vector2.Zero, new Vector2(x, 0)));
            Assert.Equal(2, points.Count);
            Assert.Equal(0, pattern.WithOffset(2).AppendLine(points, Vector2.Zero, new Vector2(x, 0)));
            Assert.Equal(4, points.Count);
            Assert.Equal(0, pattern.AppendPolyline(points, [Vector2.Zero, new(x, 0), Vector2.One], closed: true));
        }
    }

    [Fact]
    public void LongLine_TailAsLongAsOtherDashes()
    {
        var points = new List<Vector2>();

        new PatternLine(6, 3, 0, 3).AppendLine(points, Vector2.Zero, new Vector2(100_000, 0));

        Assert.Equal(points[1].X - points[0].X, points[^1].X - points[^2].X, 0.05f);
    }

    [Fact]
    public void Offset_LongLine_EveryDashShiftedAlike()
    {
        var plain = new List<Vector2>();
        var shifted = new List<Vector2>();

        new PatternLine(5, 5).AppendLine(plain, Vector2.Zero, new Vector2(100_004, 0));
        new PatternLine(5, 5).WithOffset(2).AppendLine(shifted, Vector2.Zero, new Vector2(100_004, 0));

        // the last dash is cut by the end of the line
        Assert.Equal(plain.Count, shifted.Count);
        for (int i = 0; i < plain.Count - 1; i++)
            Assert.Equal(plain[i].X + 2, shifted[i].X, 0.05f);
    }

    [Theory]
    [InlineData(-12, 12)]
    [InlineData(8, -1)]
    [InlineData(float.NaN, 12)]
    public void PredefinedLines_InvalidLength_Throws(float spaceLength, float dashLength)
    {
        Assert.Throws<ArgumentException>(() => new DashedLine(spaceLength, dashLength));
        Assert.Throws<ArgumentException>(() => new DashDottedLine(spaceLength, dashLength));
        Assert.Throws<ArgumentException>(() => new DottedLine(Math.Min(spaceLength, dashLength)));
    }

    [Theory]
    [InlineData(-12, 12)]
    [InlineData(8, -1)]
    [InlineData(float.NaN, 12)]
    [InlineData(8, float.PositiveInfinity)]
    public void StaticLines_InvalidLength_ThrowAndAppendNothing(float spaceLength, float dashLength)
    {
        var (points, end) = (new List<Vector2>(), new Vector2(100, 0));

        Assert.Throws<ArgumentException>(() => DashedLine.AppendLine(points, Vector2.Zero, end, spaceLength, dashLength));
        Assert.Throws<ArgumentException>(() => DashDottedLine.AppendLine(points, Vector2.Zero, end, spaceLength, dashLength));
        Assert.Throws<ArgumentException>(() => DashedLine.Line(Vector2.Zero, end, spaceLength, dashLength));

        Assert.Empty(points);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(float.NaN)]
    public void StaticDottedLine_InvalidLength_Throws(float spaceLength)
    {
        Assert.Throws<ArgumentException>(() => DottedLine.AppendLine(new List<Vector2>(), Vector2.Zero, Vector2.One, spaceLength));
        Assert.Throws<ArgumentException>(() => DottedLine.Line(Vector2.Zero, Vector2.One, spaceLength));
    }
}
