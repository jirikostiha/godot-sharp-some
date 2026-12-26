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

    /// <exception cref="ArgumentException"> The length is negative or not a finite number. </exception>
    public static IList<Vector2> AppendLine(IList<Vector2> points, Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
    {
        PatternLine.AppendLine(points, a, b, [0, spaceLength]);
        return points;
    }

    /// <exception cref="ArgumentException"> The length is negative or not a finite number. </exception>
    public static Vector2[] Line(Vector2 a, Vector2 b,
        float spaceLength = Default_SpaceLength)
        => PatternLine.Line(a, b, [0, spaceLength]);
}