using System.Diagnostics;

namespace GodotSharpSome.Drawing2D;

/// <summary>Immutable straight dotted line appender.</summary>
[DebuggerDisplay("Dotted: space={SpaceLength}")]
public sealed class DottedLine : IStraightLineAppender
{
    private const float Default_SpaceLength = 3;

    public static readonly DottedLine Default = new();

    public float SpaceLength { get; }

    public DottedLine(float spaceLength = Default_SpaceLength)
    {
        SpaceLength = spaceLength;
    }

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => AppendLinePrivate(points, [a, b], false, SpaceLength);

    /// <summary> Append a dotted line through the vertices; the dots run on across them. </summary>
    /// <remarks> A closed line has no dot at its end, which is the first vertex again. </remarks>
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => vertices.Length < 2 ? 0 : AppendLinePrivate(points, vertices, closed, SpaceLength);

    public static IList<Vector2> AppendLine(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
    {
        _ = AppendLinePrivate(points, [a, b], false, spaceLength);

        return points;
    }

    private static int AppendLinePrivate(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed,
        float spaceLength = Default_SpaceLength)
    {
        var path = new PolylineWalk(vertices, closed);
        var count = closed
            ? SegmentedLineHelper.AdaptClosedSubinterval(path.Length, 1, ref spaceLength)
            : SegmentedLineHelper.AdaptSubinterval(path.Length, 1, ref spaceLength);

        // an open line has a dot at both ends; a closed one too short for a dot and space is one dot
        var dots = closed ? Math.Max(count, 1) : count + 1;
        for (int i = 0; i < dots; i++)
            SolidLine.AppendDot(points, path.PointAt(i * (1 + spaceLength)));

        return count;
    }

    public static Vector2[] Line(Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
    {
        // the count of dots as drawn, which is rounded, so that the list never grows
        var adaptedSpace = spaceLength;
        var count = SegmentedLineHelper.AdaptSubinterval((b - a).Length(), 1, ref adaptedSpace);
        var points = new List<Vector2>(2 * (count + 1));
        AppendLinePrivate(points, [a, b], false, spaceLength);

        return points.ToArray();
    }
}