using System.Diagnostics;

namespace GodotSharpSome.Drawing2D;

/// <summary>Immutable straight dashed line appender.</summary>
[DebuggerDisplay("Dashed: dash={DashLength}, space={SpaceLength}")]
public sealed class DashedLine : IStraightLineAppender
{
    private const float Default_DashLength = 12;
    private const float Default_SpaceLength = 8;

    public static readonly DashedLine Default = new();

    public float DashLength { get; }
    public float SpaceLength { get; }

    public DashedLine(float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        DashLength = dashLength;
        SpaceLength = spaceLength;
    }

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => AppendLinePrivate(points, [a, b], false, SpaceLength, DashLength);

    /// <summary> Append a dashed line through the vertices; the dashes run on across them. </summary>
    /// <remarks> A closed line has whole dashes only, the last space ends at the first vertex. </remarks>
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => vertices.Length < 2 ? 0 : AppendLinePrivate(points, vertices, closed, SpaceLength, DashLength);

    /// <remarks> The order of the lengths is that of the constructor: space, then dash. </remarks>
    public static IList<Vector2> AppendLine(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        _ = AppendLinePrivate(points, [a, b], false, spaceLength, dashLength);
        return points;
    }

    private static int AppendLinePrivate(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        var path = new PolylineWalk(vertices, closed);
        var count = closed
            ? SegmentedLineHelper.AdaptClosedSubinterval(path.Length, spaceLength, ref dashLength)
            : SegmentedLineHelper.AdaptSubinterval2(path.Length, spaceLength, ref dashLength);

        for (int i = 0; i < count; i++)
        {
            var dashStart = i * (dashLength + spaceLength);
            path.AppendPart(points, dashStart, dashStart + dashLength);
        }

        // add tail, which starts where the next dash would, at the start of the line when there is none before it;
        // a closed line has none, unless it is too short for one dash and space, then it is one dash all round
        if (!closed || count == 0)
        {
            var tailStart = count * (dashLength + spaceLength);
            path.AppendPart(points, tailStart, tailStart + dashLength);
        }

        return count;
    }

    /// <remarks> The order of the lengths is that of the constructor: space, then dash. </remarks>
    public static Vector2[] Line(Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        // the count of dashes as drawn, plus the tail, so that the list never grows
        var adaptedDash = dashLength;
        var count = SegmentedLineHelper.AdaptSubinterval2((b - a).Length(), spaceLength, ref adaptedDash);
        var points = new List<Vector2>(2 * (count + 1));
        AppendLinePrivate(points, [a, b], false, spaceLength, dashLength);

        return points.ToArray();
    }
}