using System.Collections.ObjectModel;

namespace GodotSharpSome.Drawing2D.Tests;

/// <summary> Transformed copies match the per-point vector extensions, for a list and for any other collection. </summary>
public class MultilineTransformTest
{
    private static readonly Vector2[] s_source =
    {
        new(0, 0), new(3, 1),
        new(-2, 5), new(4, -7),
    };

    public static TheoryData<bool> Collections => new() { true, false };

    private static IList<Vector2> NewPoints(bool list) =>
        list ? new List<Vector2>(s_source) : new Collection<Vector2>(s_source.ToList());

    private static void AssertCopies(Vector2[] points, Func<Vector2, Vector2> expected)
    {
        Assert.Equal(s_source.Length * 2, points.Length);
        for (int i = 0; i < s_source.Length; i++)
        {
            Assert.Equal(s_source[i], points[i]);
            Assert.Equal(expected(s_source[i]).X, points[s_source.Length + i].X, 4);
            Assert.Equal(expected(s_source[i]).Y, points[s_source.Length + i].Y, 4);
        }
    }

    [Theory]
    [MemberData(nameof(Collections))]
    public void Rotate_MatchesRotatedPoints(bool list)
    {
        var center = new Vector2(1, 2);
        var points = new Multiline(NewPoints(list)).Rotate(center, 0.7f).Points();

        AssertCopies(points, x => x.Rotated(center, 0.7f));
    }

    [Theory]
    [MemberData(nameof(Collections))]
    public void RotateRepeated_AddsOneCopyPerRepetition(bool list)
    {
        var center = new Vector2(1, 2);
        var points = new Multiline(NewPoints(list)).Rotate(center, 0.5f, 3).Points();

        Assert.Equal(s_source.Length * 4, points.Length);
        for (int r = 1; r <= 3; r++)
        {
            for (int i = 0; i < s_source.Length; i++)
            {
                var expected = s_source[i].Rotated(center, 0.5f * r);
                Assert.Equal(expected.X, points[r * s_source.Length + i].X, 4);
                Assert.Equal(expected.Y, points[r * s_source.Length + i].Y, 4);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Collections))]
    public void MirrorX_MatchesMirroredPoints(bool list) =>
        AssertCopies(new Multiline(NewPoints(list)).MirrorX(1.5f).Points(), x => x.MirrorX(1.5f));

    [Theory]
    [MemberData(nameof(Collections))]
    public void MirrorY_MatchesMirroredPoints(bool list) =>
        AssertCopies(new Multiline(NewPoints(list)).MirrorY(-2f).Points(), x => x.MirrorY(-2f));

    [Theory]
    [MemberData(nameof(Collections))]
    public void MirrorByDirection_MatchesMirroredPoints(bool list)
    {
        var point = new Vector2(1, -1);
        var dir = new Vector2(2, 3);

        AssertCopies(new Multiline(NewPoints(list)).MirrorByDirection(point, dir).Points(), x => x.MirrorByDirection(point, dir));
    }

    [Theory]
    [MemberData(nameof(Collections))]
    public void MirrorByPoints_MatchesMirroredPoints(bool list)
    {
        var a = new Vector2(1, -1);
        var b = new Vector2(-3, 4);

        AssertCopies(new Multiline(NewPoints(list)).MirrorByPoints(a, b).Points(), x => x.MirrorByPoints(a, b));
    }

    [Fact]
    public void MirrorByPoints_SamePoints_MirrorsThroughThePoint()
    {
        var a = new Vector2(1, -1);

        AssertCopies(new Multiline(NewPoints(true)).MirrorByPoints(a, a).Points(), x => a * 2 - x);
    }

    [Fact]
    public void Transform_ThenContinueLine_StartsAtLastCopy()
    {
        var points = new Multiline().AppendLine(Vector2.Zero, Vector2.Right)
            .MirrorX(1).AppendLine(Vector2.One * 5).Points();

        // the mirrored copy of (1, 0) is (1, 2)
        Assert.Equal(1d, points[4].X, 5);
        Assert.Equal(2d, points[4].Y, 5);
    }

    [Theory]
    [MemberData(nameof(Collections))]
    public void AsSpan_EqualsPoints(bool list)
    {
        var ml = new Multiline(NewPoints(list)).AppendLine(Vector2.One, Vector2.Zero);

        Assert.Equal(ml.Points(), ml.AsSpan().ToArray());
    }

    [Fact]
    public void AppendRectangle_ByVertices_SpecificPoints()
    {
        var points = new Multiline().AppendRectangle(Vector2.Zero, Vector2.Right, 1).Points();

        Assert.Equal(
            new Vector2[] { new(0, 0), new(1, 0), new(1, 0), new(1, -1), new(1, -1), new(0, -1), new(0, -1), new(0, 0) },
            points);
    }

    [Fact]
    public void AppendRectangle_ByCenter_SpecificPoints()
    {
        var points = new Multiline().AppendRectangle(new Vector2(10, 10), 2, 1, 0).Points();

        Assert.Equal(
            new Vector2[] { new(8, 9), new(8, 11), new(8, 11), new(12, 11), new(12, 11), new(12, 9), new(12, 9), new(8, 9) },
            points);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.0005f)]
    [InlineData(-1)]
    public void RectangleVertices_ByCenter_AnyWidth_StaysOnCenter(float halfWidth)
    {
        const float halfLength = 500, angle = 0.3f;
        var center = new Vector2(1500, 900);
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(center, halfLength, halfWidth, angle, vertices);

        var length = new Vector2(halfLength, 0).Rotated(angle);
        var width = new Vector2(0, halfWidth).Rotated(angle);
        Assert.True(vertices[0].DistanceTo(center - length - width) < 0.001f);
        Assert.True(vertices[1].DistanceTo(center - length + width) < 0.001f);
        Assert.True(vertices[2].DistanceTo(center + length + width) < 0.001f);
        Assert.True(vertices[3].DistanceTo(center + length - width) < 0.001f);
    }

    [Fact]
    public void RectangleVertices_ByCenter_MatchAppendRectangle()
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(new Vector2(10, 10), 2, 1, 0.4f, vertices);
        var points = new Multiline().AppendRectangle(new Vector2(10, 10), 2, 1, 0.4f).Points();

        for (int i = 0; i < 4; i++)
            Assert.Equal(points[2 * i], vertices[i]);
    }

    [Fact]
    public void RegularConvexPolygonVertices_Span_MatchesEnumerable()
    {
        Span<Vector2> vertices = stackalloc Vector2[9];
        Multiline.RegularConvexPolygonVertices(Vector2.One, 7, 0.2f, vertices);

        Assert.Equal(Multiline.RegularConvexPolygonVertices(Vector2.One, 7, 9, 0.2f).ToArray(), vertices.ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void AppendRegularConvexPolygon_NoVertices_NoPoints(int verticesCount) =>
        Assert.Empty(new Multiline().AppendRegularConvexPolygon(Vector2.Zero, 5, verticesCount, 0).Points());

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(64)]
    public void AppendRegularConvexPolygon_ConnectsTheVertices(int verticesCount)
    {
        var center = new Vector2(5, -5);
        var vertices = Multiline.RegularConvexPolygonVertices(center, 20, verticesCount, 0.3f).ToArray();
        var points = new Multiline().AppendRegularConvexPolygon(center, 20, verticesCount, 0.3f).Points();

        Assert.Equal(verticesCount * 2, points.Length);
        for (int i = 0; i < verticesCount; i++)
        {
            var start = vertices[i];
            var end = vertices[(i + 1) % verticesCount];
            Assert.Equal(start.X, points[2 * i].X, 4);
            Assert.Equal(start.Y, points[2 * i].Y, 4);
            Assert.Equal(end.X, points[2 * i + 1].X, 4);
            Assert.Equal(end.Y, points[2 * i + 1].Y, 4);
        }
    }

    [Fact]
    public void RegularConvexPolygonVertices_LieOnTheCircle()
    {
        var center = new Vector2(5, -5);

        foreach (var vertex in Multiline.RegularConvexPolygonVertices(center, 20, 7, 0.3f))
            Assert.Equal(20d, (vertex - center).Length(), 4);
    }

    [Fact]
    public void SetPen_UnknownKey_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Multiline.FourLineTypes().SetPen("none"));
}
