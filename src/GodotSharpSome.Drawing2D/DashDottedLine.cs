using System.Diagnostics;

namespace GodotSharpSome.Drawing2D;

/// <summary>Immutable straight dashed-dotted line appender.</summary>
[DebuggerDisplay("Dash-Dotted: dash={DashLength}, space={SpaceLength}")]
public sealed class DashDottedLine : IStraightLineAppender
{
    private const float Default_DashLength = 16;
    private const float Default_SpaceLength = 6;

    public static readonly DashDottedLine Default = new();

    public float DashLength { get; }
    public float SpaceLength { get; }

    public DashDottedLine(float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        DashLength = dashLength;
        SpaceLength = spaceLength;
    }

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b) =>
        AppendLinePrivate(points, [a, b], false, SpaceLength, DashLength);

    /// <summary> Append a dash-dotted line through the vertices; the dashes and dots run on across them. </summary>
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
        var fixedInterval = spaceLength + 1 + spaceLength;
        var count = closed
            ? SegmentedLineHelper.AdaptClosedSubinterval(path.Length, fixedInterval, ref dashLength)
            : SegmentedLineHelper.AdaptSubinterval2(path.Length, fixedInterval, ref dashLength);

        for (int i = 0; i < count; i++)
        {
            var dashStart = i * (dashLength + fixedInterval);
            path.AppendPart(points, dashStart, dashStart + dashLength);
            SolidLine.AppendDot(points, path.PointAt(dashStart + dashLength + spaceLength));
        }

        // the tail dash runs to the end; a closed line has none, unless it is too short for one pattern, then it is one dash all round
        if (!closed || count == 0)
            path.AppendPart(points, count * (dashLength + fixedInterval), path.Length);

        return count;
    }
}