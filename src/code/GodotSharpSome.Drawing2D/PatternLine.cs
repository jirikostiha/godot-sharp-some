using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary> Immutable line appender of a custom pattern of dashes, dots and spaces. </summary>
/// <remarks>
/// The spaces and dots keep their lengths; the dashes are stretched alike so that whole patterns fit,
/// or the spaces when there is no dash. An open line ends as it starts; a closed one has whole patterns only.
/// An offset shifts the adapted pattern along the line, cut at the ends of an open line.
/// </remarks>
[DebuggerDisplay("Pattern: {string.Join(\", \", _lengths)}")]
public sealed class PatternLine : IStraightLineAppender
{
    /// <summary> Length a dot takes in a pattern. </summary>
    internal const float DotLength = 1;

    private readonly float[] _lengths;
    private readonly PatternShape _shape;

    /// <param name="lengths"> Lengths of a dash and a space in turn, starting with a dash; a dash of zero length is a dot. </param>
    /// <exception cref="ArgumentException"> There is not a space after each dash, or a length is negative or not a finite number. </exception>
    public PatternLine(params float[] lengths)
    {
        ArgumentNullException.ThrowIfNull(lengths);
        if (lengths.Length == 0 || lengths.Length % 2 != 0)
        {
            throw new ArgumentException("Pattern needs a space after each dash.", nameof(lengths));
        }

        EnsureValid(lengths);
        _lengths = (float[])lengths.Clone();
        _shape = PatternShape.Of(_lengths);
    }

    private static void EnsureValid(ReadOnlySpan<float> lengths)
    {
        foreach (var length in lengths)
        {
            if (!(length >= 0 && float.IsFinite(length)))
                throw new ArgumentException("Pattern lengths must be finite and not negative.", nameof(lengths));
        }
    }

    private PatternLine(float[] lengths, PatternShape shape, float offset)
    {
        _lengths = lengths;
        _shape = shape;
        Offset = offset;
    }

    /// <summary> Distance by which the pattern is shifted along the line; a step each frame makes the pattern move. </summary>
    public float Offset { get; }

    /// <summary> The same pattern shifted by the offset; the lengths are shared, not copied. </summary>
    public PatternLine WithOffset(float offset) => new(_lengths, _shape, offset);

    /// <summary> Lengths of a dash and a space in turn; a dash of zero length is a dot. </summary>
    public ReadOnlySpan<float> Lengths => _lengths;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b)
        => Append(points, [a, b], false, _lengths, in _shape, Offset);

    /// <summary> Append a line of the pattern through the vertices; the pattern runs on across them. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => Append(points, vertices, closed, _lengths, in _shape, Offset);

    /// <summary> Append a straight line of a pattern given by its lengths only. </summary>
    /// <exception cref="ArgumentException"> A length is negative or not a finite number. </exception>
    internal static void AppendLine(IList<Vector2> points, Vector2 a, Vector2 b, ReadOnlySpan<float> pattern)
    {
        EnsureValid(pattern);
        Append(points, [a, b], false, pattern, PatternShape.Of(pattern));
    }

    /// <summary> Points of a straight line of a pattern given by its lengths only. </summary>
    internal static Vector2[] Line(Vector2 a, Vector2 b, ReadOnlySpan<float> pattern)
    {
        var points = new List<Vector2>();
        AppendLine(points, a, b, pattern);

        return points.ToArray();
    }

    /// <summary> Append a line of the pattern through the vertices. </summary>
    /// <returns> Count of whole patterns, the tail of an open line not counted. </returns>
    internal static int Append(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed, ReadOnlySpan<float> pattern,
        in PatternShape shape, float offset = 0)
    {
        if (vertices.Length < 2)
        {
            return 0;
        }

        // the side being walked is kept in a local, so that a dash or dot within it costs no call;
        // a straight line is one side with no end to pass, so it needs no walk at all
        PolylineWalk path = default;
        PolylineSide side;
        float length;
        if (vertices.Length == 2 && !closed)
        {
            side = PolylineSide.Straight(vertices[0], vertices[1], out length);
        }
        else
        {
            path = new PolylineWalk(vertices, closed);
            length = path.Length;
            side = path.Side;
        }

        var count = Adapt(length, pattern[0], in shape, closed, out var dashScale, out var spaceScale);

        // only the dashes or the spaces are stretched, so that one of the scales is 1
        var period = shape.Stretching * dashScale * spaceScale + shape.Fixed;

        // two points for each dash or dot of a pattern; a shifted line has a pattern more at each end, and a part may break at each vertex
        var sink = new PointSink(points, 2 * ((count + 2) * shape.Marks + 1 + vertices.Length));
        if (offset != 0 && count > 0)
        {
            var shifted = new PolylineWalk(vertices, closed);
            AppendShifted(ref sink, ref shifted, pattern, offset, count, period, dashScale, spaceScale);
        }
        else
        {
            var distance = pattern.Length == 2
                ? AppendRepeatedMark(ref sink, ref path, ref side, count, pattern[0], pattern[1] * spaceScale, dashScale)
                : AppendRepeated(ref sink, ref path, ref side, count, pattern, period, dashScale, spaceScale);

            // an open line ends as it starts, the tail dash runs to the end; a closed one too short for one pattern is that dash all round, or one dot
            if (!closed || count == 0)
            {
                if (pattern[0] == 0)
                {
                    Dot(ref sink, ref path, ref side, distance);
                }
                else if (!closed && distance < side.End && (vertices.Length == 2 || length <= side.End))
                {
                    // the tail lies on the last side, which ends at the last vertex
                    sink.Add(side.At(distance));
                    sink.Add(vertices[^1]);
                }
                else
                {
                    path.AppendPart(ref sink, distance, length);
                }
            }
        }

        sink.Complete();

        return count;
    }

    /// <summary> Append the patterns of one dash or dot and a space, the most common, by the distance of each from the start. </summary>
    /// <returns> Distance of the end of the last pattern. </returns>
    private static float AppendRepeatedMark(ref PointSink sink, ref PolylineWalk path, ref PolylineSide side, int count,
        float mark, float space, float dashScale)
    {
        if (mark > 0)
        {
            var dash = mark * dashScale;
            for (int i = 0; i < count; i++)
            {
                var start = i * (dash + space);
                Dash(ref sink, ref path, ref side, start, start + dash);
            }

            return count * (dash + space);
        }

        for (int i = 0; i < count; i++)
            Dot(ref sink, ref path, ref side, i * (DotLength + space));

        return count * (DotLength + space);
    }

    /// <summary> Append the patterns of any dashes, dots and spaces. </summary>
    /// <returns> Distance of the end of the last pattern. </returns>
    private static float AppendRepeated(ref PointSink sink, ref PolylineWalk path, ref PolylineSide side, int count,
        ReadOnlySpan<float> pattern, float period, float dashScale, float spaceScale)
    {
        for (int i = 0; i < count; i++)
        {
            // each pattern from the start, not from the one before, so that the rounding does not add up
            var distance = i * period;
            for (int j = 0; j < pattern.Length; j += 2)
            {
                if (pattern[j] > 0)
                {
                    var end = distance + pattern[j] * dashScale;
                    Dash(ref sink, ref path, ref side, distance, end);
                    distance = end;
                }
                else
                {
                    Dot(ref sink, ref path, ref side, distance);
                    distance += DotLength;
                }

                distance += pattern[j + 1] * spaceScale;
            }
        }

        return count * period;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Dash(ref PointSink sink, ref PolylineWalk path, ref PolylineSide side, float from, float to)
    {
        if (to < side.End)
        {
            sink.Add(side.At(from));
            sink.Add(side.At(to));
        }
        else
        {
            path.AppendPart(ref sink, from, to);
            side = path.Side;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Dot(ref PointSink sink, ref PolylineWalk path, ref PolylineSide side, float at)
    {
        if (at < side.End)
        {
            sink.AddDot(side.At(at));
        }
        else
        {
            sink.AddDot(path.PointAt(at));
            side = path.Side;
        }
    }

    /// <summary> Append the adapted pattern shifted along the line, a part across an end cut there. </summary>
    private static void AppendShifted(ref PointSink sink, ref PolylineWalk path, ReadOnlySpan<float> pattern, float offset,
        int count, float period, float dashScale, float spaceScale)
    {
        var length = path.Length;

        // the first pattern starts at or before the start of the line, so that the line is covered from its start
        var start = offset % period;
        start = start > 0 ? start - period : start;

        // a pattern more at each end; the parts past the end are left out
        for (int i = 0; i < count + 2; i++)
        {
            var distance = start + i * period;
            for (int j = 0; j < pattern.Length; j += 2)
            {
                if (pattern[j] > 0)
                {
                    var end = distance + pattern[j] * dashScale;
                    if (end > 0 && distance < length)
                    {
                        path.AppendPart(ref sink, Math.Max(distance, 0), Math.Min(end, length));
                    }

                    distance = end;
                }
                else
                {
                    if (distance >= 0 && distance < length)
                    {
                        sink.AddDot(path.PointAt(distance));
                    }

                    distance += DotLength;
                }

                distance += pattern[j + 1] * spaceScale;
            }
        }
    }

    /// <summary> Count of whole patterns on a line of the length, and the scales of their dashes and spaces. </summary>
    internal static int Adapt(float length, ReadOnlySpan<float> pattern, bool closed, out float dashScale, out float spaceScale)
        => Adapt(length, pattern[0], PatternShape.Of(pattern), closed, out dashScale, out spaceScale);

    /// <summary> Count of whole patterns on a line of the length, and the scales of their dashes and spaces. </summary>
    /// <remarks> The count is limited so that no stretched part is negative, which would be drawn backwards. </remarks>
    private static int Adapt(float length, float first, in PatternShape shape, bool closed, out float dashScale, out float spaceScale)
    {
        var fixedLength = shape.Fixed;

        // the tail of an open line is the first dash or dot of the pattern
        float room, count;
        float tailStretching = 0;
        if (closed)
        {
            room = length;
            count = length > fixedLength ? Math.Max(1, MathF.Round(length / shape.Period)) : 0;
        }
        else
        {
            tailStretching = first;
            room = first > 0 ? length : length - DotLength;
            count = MathF.Round((room - tailStretching) / shape.Period);
            if (first == 0)
            {
                // a line shorter than a pattern still has its dot at both ends, when both fit there
                count = Math.Max(count, 1);
            }
        }

        if (count * fixedLength > room)
        {
            count = MathF.Floor(room / fixedLength);
        }

        // a line of no finite length, or of more patterns than a list can hold, is its tail alone
        count = count <= Array.MaxLength / (4f * shape.Marks) ? Math.Max(count, 0) : 0;
        var stretched = count * shape.Stretching + tailStretching;
        var scale = count > 0 && stretched > 0 ? (room - count * fixedLength) / stretched : 1;

        dashScale = shape.StretchDashes ? scale : 1;
        spaceScale = shape.StretchDashes ? 1 : scale;

        return (int)count;
    }
}
