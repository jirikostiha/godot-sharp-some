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
        => AppendLinePrivate(points, a, b, SpaceLength, DashLength);

    /// <remarks> The order of the lengths is that of the constructor: space, then dash. </remarks>
    public static IList<Vector2> AppendLine(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        _ = AppendLinePrivate(points, a, b, spaceLength, dashLength);
        return points;
    }

    private static int AppendLinePrivate(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        var count = SegmentedLineHelper.AdaptSubinterval2((b - a).Length(), spaceLength, ref dashLength);
        var dir = a.DirectionTo(b);

        for (int i = 0; i < count; i++)
        {
            var segmentStart = a + dir * i * (dashLength + spaceLength);
            points.Add(segmentStart);
            points.Add(segmentStart + dir * dashLength);
        }

        // add tail, which starts where the next dash would, at the start of the line when there is none before it
        var tailStart = a + dir * count * (dashLength + spaceLength);
        points.Add(tailStart);
        points.Add(tailStart + dir * dashLength);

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
        AppendLinePrivate(points, a, b, spaceLength, dashLength);

        return points.ToArray();
    }
}