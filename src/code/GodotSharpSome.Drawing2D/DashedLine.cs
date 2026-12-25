using System;
using System.Collections.Generic;
using System.Diagnostics;
using Godot;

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

    private readonly PatternLine _pattern;

    /// <exception cref="ArgumentException"> A length is negative or not a finite number. </exception>
    public DashedLine(float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        DashLength = dashLength;
        SpaceLength = spaceLength;
        _pattern = new PatternLine(dashLength, spaceLength);
    }

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => _pattern.AppendLine(points, a, b);

    /// <summary> Append a dashed line through the vertices; the dashes run on across them. </summary>
    /// <remarks> A closed line has whole dashes only, the last space ends at the first vertex. </remarks>
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => _pattern.AppendPolyline(points, vertices, closed);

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
        ReadOnlySpan<float> pattern = [dashLength, spaceLength];
        return PatternLine.Append(points, vertices, closed, pattern, PatternShape.Of(pattern));
    }

    /// <remarks> The order of the lengths is that of the constructor: space, then dash. </remarks>
    public static Vector2[] Line(Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength, float dashLength = Default_DashLength)
    {
        // the count of dashes as drawn, plus the tail, so that the list never grows
        var count = PatternLine.Adapt((b - a).Length(), [dashLength, spaceLength], false, out _, out _);
        var points = new List<Vector2>(2 * (count + 1));
        AppendLinePrivate(points, [a, b], false, spaceLength, dashLength);

        return points.ToArray();
    }
}