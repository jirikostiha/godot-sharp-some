using System;
using System.Collections.Generic;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary>Append line segment.</summary>
public interface IStraightLineAppender
{
    /// <summary> Append a straight line from a to b. </summary>
    /// <returns> Count of the appended segments or patterns, as the line type counts them. </returns>
    int AppendLine(IList<Vector2> points, Vector2 a, Vector2 b);

    /// <summary> Append a line through the vertices, the last one joined to the first when closed. </summary>
    /// <remarks> This default appends each side as a line of its own; a line type with a pattern runs it on across the vertices. </remarks>
    int AppendPolyline(IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
        => AppendSides(this, points, vertices, closed);

    /// <summary> Append each side through the vertices as a line of its own, so that a pattern starts again on each side. </summary>
    internal static int AppendSides(IStraightLineAppender pen, IList<Vector2> points, ReadOnlySpan<Vector2> vertices, bool closed)
    {
        var sides = vertices.Length < 2 ? 0 : closed ? vertices.Length : vertices.Length - 1;
        var count = 0;
        for (int i = 0; i < sides; i++)
            count += pen.AppendLine(points, vertices[i], vertices[i + 1 < vertices.Length ? i + 1 : 0]);

        return count;
    }
}