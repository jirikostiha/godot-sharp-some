namespace GodotSharpSome.Drawing2D;

/// <summary> Points of a polyline found by the distance along it, so that a pattern of a line type runs on across its vertices. </summary>
/// <remarks> The distances asked for must not decrease; the walk only goes forward. A distance past the end extends the last side. </remarks>
internal ref struct PolylineWalk
{
    private readonly ReadOnlySpan<Vector2> _vertices;
    private readonly int _sides;
    private int _side;
    private float _sideStart;
    private float _sideLength;
    private Vector2 _direction;

    /// <param name="vertices"> Vertices of the polyline; at least two. </param>
    /// <param name="closed"> Whether the last vertex is joined to the first. </param>
    public PolylineWalk(ReadOnlySpan<Vector2> vertices, bool closed)
    {
        _vertices = vertices;
        _sides = closed ? vertices.Length : vertices.Length - 1;
        for (int i = 0; i < _sides; i++)
            Length += (End(i) - vertices[i]).Length();

        EnterSide(0, 0);
    }

    /// <summary> Length of the polyline. </summary>
    public float Length { get; }

    /// <summary> Point at the distance from the first vertex. </summary>
    public Vector2 PointAt(float distance)
    {
        // a point on a corner is the start of the next side, so that a part from there has no empty line at the corner
        while (_side < _sides - 1 && distance >= _sideStart + _sideLength)
            EnterSide(_side + 1, _sideStart + _sideLength);

        // the end of a side is its vertex exactly, not a sum that misses it by rounding
        return distance >= _sideStart + _sideLength
            ? End(_side)
            : _vertices[_side] + _direction * (distance - _sideStart);
    }

    /// <summary> Append the part of the polyline between the distances, as one line per side it crosses. </summary>
    public void AppendPart(IList<Vector2> points, float from, float to)
    {
        var start = PointAt(from);
        while (_side < _sides - 1 && to > _sideStart + _sideLength)
        {
            var corner = End(_side);
            points.Add(start);
            points.Add(corner);
            start = corner;
            EnterSide(_side + 1, _sideStart + _sideLength);
        }

        points.Add(start);
        points.Add(PointAt(to));
    }

    private readonly Vector2 End(int side) => _vertices[side + 1 < _vertices.Length ? side + 1 : 0];

    private void EnterSide(int side, float sideStart)
    {
        _side = side;
        _sideStart = sideStart;
        _sideLength = (End(side) - _vertices[side]).Length();
        _direction = _vertices[side].DirectionTo(End(side));
    }
}
