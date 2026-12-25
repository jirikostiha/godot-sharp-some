using System;
using System.Collections.Generic;
using System.Diagnostics;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary>Immutable straight dotted line appender.</summary>
[DebuggerDisplay("Dotted: space={SpaceLength}")]
public sealed class DottedLine : IStraightLineAppender
{
    private const float Default_SpaceLength = 3;

    public static readonly DottedLine Default = new();

    public float SpaceLength { get; }

    private readonly PatternLine _pattern;

    /// <exception cref="ArgumentException"> The length is negative or not a finite number. </exception>
    public DottedLine(float spaceLength = Default_SpaceLength)
    {
        SpaceLength = spaceLength;
        _pattern = new PatternLine(0, spaceLength);
    }

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => _pattern.AppendLine(points, a, b);

    /// <summary> Append a dotted line through the vertices; the dots run on across them. </summary>
    /// <remarks> A closed line has no dot at its end, which is the first vertex again. </remarks>
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => _pattern.AppendPolyline(points, vertices, closed);

    public static IList<Vector2> AppendLine(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
    {
        _ = AppendLinePrivate(points, [a, b], false, spaceLength);

        return points;
    }

    private static int AppendLinePrivate(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed,
        float spaceLength = Default_SpaceLength)
    {
        ReadOnlySpan<float> pattern = [0, spaceLength];
        return PatternLine.Append(points, vertices, closed, pattern, PatternShape.Of(pattern));
    }

    public static Vector2[] Line(Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
    {
        // the count of dots as drawn, which is rounded, so that the list never grows
        var count = PatternLine.Adapt((b - a).Length(), [0, spaceLength], false, out _, out _);
        var points = new List<Vector2>(2 * (count + 1));
        AppendLinePrivate(points, [a, b], false, spaceLength);

        return points.ToArray();
    }
}