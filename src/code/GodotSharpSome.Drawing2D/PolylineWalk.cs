using System;
using System.Runtime.CompilerServices;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary> Points of a polyline found by the distance along it, so that a pattern of a line type runs on across its vertices. </summary>
/// <remarks> The distances asked for must not decrease; the walk only goes forward. A distance past the end extends the last side. </remarks>
internal ref struct PolylineWalk
{
    private readonly ReadOnlySpan<Vector2> _vertices;
    private readonly int _sides;
    private int _index;
    private PolylineSide _side;

    /// <param name="vertices"> Vertices of the polyline; at least two. </param>
    /// <param name="closed"> Whether the last vertex is joined to the first. </param>
    public PolylineWalk(ReadOnlySpan<Vector2> vertices, bool closed)
    {
        _vertices = vertices;
        _sides = closed ? vertices.Length : vertices.Length - 1;
        EnterSide(0, 0);

        // the first side was measured on entering it, so that it takes no second square root
        var length = _side.End;
        for (int i = 1; i < _sides; i++)
            length += (End(i) - vertices[i]).Length();

        Length = length;
    }

    /// <summary> Length of the polyline. </summary>
    public float Length { get; }

    /// <summary> The side being walked. </summary>
    public readonly PolylineSide Side => _side;

    /// <summary> Point at the distance from the first vertex. </summary>
    public Vector2 PointAt(float distance)
    {
        // a point on a corner is the start of the next side, so that a part from there has no empty line at the corner
        while (_index < _sides - 1 && distance >= _side.End)
            EnterSide(_index + 1, _side.End);

        // the end of a side is its vertex exactly, not a sum that misses it by rounding
        return distance >= _side.End ? End(_index) : _side.At(distance);
    }

    /// <summary> Append the part of the polyline between the distances, as one line per side it crosses. </summary>
    public void AppendPart(ref PointSink sink, float from, float to)
    {
        var start = PointAt(from);
        while (_index < _sides - 1 && to > _side.End)
        {
            var corner = End(_index);
            sink.Add(start);
            sink.Add(corner);
            start = corner;
            EnterSide(_index + 1, _side.End);
        }

        sink.Add(start);
        sink.Add(PointAt(to));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private readonly Vector2 End(int side) => _vertices[side + 1 < _vertices.Length ? side + 1 : 0];

    private void EnterSide(int index, float start)
    {
        _index = index;
        var origin = _vertices[index];
        var direction = PolylineSide.UnitDirection(origin, End(index), out var length);
        _side = new PolylineSide(origin, direction, start, start + length);
    }
}
