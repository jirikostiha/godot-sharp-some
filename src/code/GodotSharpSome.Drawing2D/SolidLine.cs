using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary>Immutable straight solid line appender.</summary>
[DebuggerDisplay("Solid")]
public sealed class SolidLine : IStraightLineAppender
{
    /// <summary> Offset of the end of a dot from its position; a dot is a line one pixel long. </summary>
    internal static readonly Vector2 s_dotOffset = Vector2.Down;

    public static readonly SolidLine Default = new();

    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => AppendLinePrivate(points, a, b);

    /// <summary> Append a line through the vertices, each side a line of its own, the last vertex joined to the first when closed. </summary>
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => IStraightLineAppender.AppendSides(this, points, vertices, closed);

    public static IList<Vector2> AppendStraightLine(IList<Vector2> points, Vector2 a, Vector2 b)
    {
        _ = AppendLinePrivate(points, a, b);
        return points;
    }

    public static Vector2[] AppendStraightLine(Vector2[] points, int index, Vector2 start, Vector2 end)
    {
        points[index] = start;
        points[index + 1] = end;

        return points;
    }

    public static Vector2[] Line(Vector2 a, Vector2 b)
        => new Vector2[2] { a, b };

    public static IList<Vector2> AppendDot(IList<Vector2> points, Vector2 position)
    {
        points.Add(position);
        points.Add(position + s_dotOffset);

        return points;
    }

    public static IList<Vector2> AppendDots(IList<Vector2> points, IEnumerable<Vector2> positions)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (positions)
        {
            case Vector2[] array:
                return AppendDotsCore(points, array);

            case List<Vector2> list:
                return AppendDotsCore(points, CollectionsMarshal.AsSpan(list));
        }

        foreach (var position in positions)
        {
            points.Add(position);
            points.Add(position + s_dotOffset);
        }

        return points;
    }

    /// <summary> Append a dot at each position; into a <see cref="List{T}"/> the points are written in place. </summary>
    public static IList<Vector2> AppendDots(IList<Vector2> points, Vector2[] positions) => AppendDotsCore(points, positions);

    /// <summary> Append a dot at each position; into a <see cref="List{T}"/> the points are written in place. </summary>
    public static IList<Vector2> AppendDots(IList<Vector2> points, ReadOnlySpan<Vector2> positions) => AppendDotsCore(points, positions);

    internal static IList<Vector2> AppendDotsCore(IList<Vector2> points, ReadOnlySpan<Vector2> positions)
    {
        if (points is List<Vector2> list)
        {
            var start = list.Count;
            CollectionsMarshal.SetCount(list, start + 2 * positions.Length);
            var target = CollectionsMarshal.AsSpan(list).Slice(start);
            for (int i = 0; i < positions.Length; i++)
            {
                target[2 * i] = positions[i];
                target[2 * i + 1] = positions[i] + s_dotOffset;
            }

            return points;
        }

        foreach (var position in positions)
        {
            points.Add(position);
            points.Add(position + s_dotOffset);
        }

        return points;
    }

    public static Vector2[] Dot(Vector2 position)
    {
        return new Vector2[2] { position, position + s_dotOffset };
    }

    public static Vector2[] Dots(IList<Vector2> positions)
    {
        // arrays and lists are walked as spans, with no calls through the interface
        switch (positions)
        {
            case Vector2[] array:
                return DotsCore(array);

            case List<Vector2> list:
                return DotsCore(CollectionsMarshal.AsSpan(list));
        }

        var points = new Vector2[2 * positions.Count];
        for (int i = 0; i < positions.Count; i++)
        {
            points[2 * i] = positions[i];
            points[2 * i + 1] = positions[i] + s_dotOffset;
        }
        return points;
    }

    public static Vector2[] Dots(Vector2[] positions) => DotsCore(positions);

    public static Vector2[] Dots(ReadOnlySpan<Vector2> positions) => DotsCore(positions);

    private static Vector2[] DotsCore(ReadOnlySpan<Vector2> positions)
    {
        var points = new Vector2[2 * positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            points[2 * i] = positions[i];
            points[2 * i + 1] = positions[i] + s_dotOffset;
        }
        return points;
    }

    private static int AppendLinePrivate(IList<Vector2> points, Vector2 a, Vector2 b)
    {
        points.Add(a);
        points.Add(b);

        return 1;
    }

}