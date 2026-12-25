namespace GodotSharpSome.Drawing2D;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Godot;
using static Godot.Mathf;

/// <summary>Multiline builder.</summary>
[DebuggerDisplay("palette:{PaletteCount}, segments:{Segments}, penkey:{PenKey}")]
public class Multiline
{
    /// <summary> Default angle value for arrow head. </summary>
    private const float Arrow_HeadAngle = Pi / 14;

    /// <summary> Default length of an arrow head. </summary>
    private const float Arrow_HeadRadius = 20;

    /// <summary>Create multiline instance with palette of four basic line types.</summary>
    public static Multiline FourLineTypes() =>
        new(
            (nameof(LineType.Solid), SolidLine.Default),
            (nameof(LineType.Dotted), DottedLine.Default),
            (nameof(LineType.Dashed), DashedLine.Default),
            (nameof(LineType.DashDotted), DashDottedLine.Default));

    /// <summary>Create multiline instance with palette of four basic line types with custom parameters.</summary>
    public static Multiline FourLineTypes(float spaceLength, float dashLength) =>
        new(
            (nameof(LineType.Solid), SolidLine.Default),
            (nameof(LineType.Dotted), new DottedLine(spaceLength)),
            (nameof(LineType.Dashed), new DashedLine(spaceLength, dashLength)),
            (nameof(LineType.DashDotted), new DashDottedLine(spaceLength, dashLength)));

    /// <summary>Create multiline instance with palette of four basic line types with custom appenders.</summary>
    public static Multiline FourLineTypes(SolidLine solid, DottedLine dotted, DashedLine dashed, DashDottedLine dashDotted) =>
        new(
            (nameof(LineType.Solid), solid),
            (nameof(LineType.Dotted), dotted),
            (nameof(LineType.Dashed), dashed),
            (nameof(LineType.DashDotted), dashDotted));


    private readonly IList<Vector2> _points;

    private IList<(string Key, IStraightLineAppender Pen)>? _penPalette;

    /// <summary> Current pen. </summary>
    private IStraightLineAppender _pen;

    private string? _penKey;

    /// <summary> The last line given to the pen, whose end the next line continues from; the points of a dotted pen end in no such point. </summary>
    private (Vector2 Start, Vector2 End)? _lastLine;

    /// <summary> Number of points when <see cref="_lastLine"/> was appended; a list edited by the caller since then has outgrown it. </summary>
    private int _lastLineCount;

    public Multiline()
        : this(new List<Vector2>())
    { }

    public Multiline(int capacity)
        : this(new List<Vector2>(capacity))
    { }

    public Multiline(IList<Vector2> points)
        : this(points, SolidLine.Default, nameof(LineType.Solid))
    { }

    public Multiline(IStraightLineAppender pen, string? penKey = default)
        : this(new List<Vector2>(), pen, penKey)
    { }

    public Multiline(int capacity, IStraightLineAppender pen, string? penKey = default)
        : this(new List<Vector2>(capacity), pen, penKey)
    { }

    public Multiline(IList<(string Key, IStraightLineAppender Pen)> palette)
        : this(new List<Vector2>(), palette)
    { }

    public Multiline(int capacity, IList<(string Key, IStraightLineAppender Pen)> palette)
        : this(new List<Vector2>(capacity), palette)
    { }

    public Multiline(params (string, IStraightLineAppender)[] palette)
        : this(new List<Vector2>(), (IList<(string, IStraightLineAppender)>)palette)
    { }

    public Multiline(int capacity, params (string, IStraightLineAppender)[] palette)
        : this(new List<Vector2>(capacity), (IList<(string, IStraightLineAppender)>)palette)
    { }

    public Multiline(IList<Vector2> points, params (string, IStraightLineAppender)[] palette)
        : this(points, (IList<(string, IStraightLineAppender)>)palette)
    { }

    public Multiline(IList<Vector2> points, IStraightLineAppender pen, string? penKey = default)
    {
        _points = points;
        _pen = pen;
        _penKey = penKey;
    }

    public Multiline(IList<Vector2> points, IList<(string Key, IStraightLineAppender Pen)> palette)
    {
        _points = points ?? new List<Vector2>();
        _penPalette = palette;
        Debug.Assert(palette.Count > 0, "Palette must have at least one item.");
        _pen = palette[0].Pen;
        _penKey = palette[0].Key;
    }

    private void AddLine(Vector2 start, Vector2 end)
    {
        Pen.AppendLine(_points, start, end);
        RememberLastLine(start, end);
    }

    private void RememberLastLine(Vector2 start, Vector2 end)
    {
        _lastLine = (start, end);
        _lastLineCount = _points.Count;
    }

    /// <summary> The last line given to the pen; none when the points have changed since then. </summary>
    private (Vector2 Start, Vector2 End)? KnownLastLine => _lastLineCount == _points.Count ? _lastLine : null;

    /// <summary> The last line appended, or the last two points when the lines were not appended here. </summary>
    private (Vector2 Start, Vector2 End) LastLine() =>
        KnownLastLine ?? (_points.Count >= 2
            ? (_points[_points.Count - 2], _points[_points.Count - 1])
            : throw new InvalidOperationException("There is no line to continue from."));

    /// <summary> Count of pens in the palette; a multiline made with a single pen has none. </summary>
    private int PaletteCount => _penPalette?.Count ?? 0;

    protected IList<(string Key, IStraightLineAppender Pen)> PenPalette =>
        _penPalette ??= new List<(string Key, IStraightLineAppender Pen)>(4);

    /// <summary>Current pen (line appender).</summary>
    public IStraightLineAppender Pen => _pen;

    /// <summary>Current pen (line appender) key.</summary>
    public string? PenKey => _penKey;

    /// <summary>
    /// Number of line segments.
    /// Note: For example, a dashed line is a single line consisting of n segments.
    /// </summary>
    public int Segments => _points.Count / 2;

    public Vector2[] Points() => _points.ToArray();

    /// <summary> Points without a copy when they are held in a <see cref="List{T}"/>, to draw them with no allocation. </summary>
    /// <remarks> The span is valid only until the multiline changes. Points in another collection are copied. </remarks>
    public ReadOnlySpan<Vector2> AsSpan() =>
        _points is List<Vector2> list ? CollectionsMarshal.AsSpan(list) : _points.ToArray();

    /// <summary>Set custom line type.</summary>
    public Multiline SetPen(IStraightLineAppender pen, string? penKey = null)
    {
        _pen = pen;
        _penKey = penKey;

        return this;
    }

    /// <summary>Set line type by key in palette.</summary>
    public Multiline SetPen(string key)
    {
        // a loop, not First with a lambda: no closure allocated on every pen change
        var palette = PenPalette;
        for (int i = 0; i < palette.Count; i++)
        {
            if (palette[i].Key == key)
            {
                _pen = palette[i].Pen;
                _penKey = key;

                return this;
            }
        }

        throw new InvalidOperationException($"There is no pen '{key}' in the palette.");
    }

    /// <summary>Set line type by index in palette.</summary>
    public Multiline SetPen(int index)
    {
        _pen = PenPalette[index].Pen;
        _penKey = PenPalette[index].Key;

        return this;
    }

    /// <summary>Append other multiline.</summary>
    public Multiline Append(Multiline other)
    {
        Debug.Assert(other._points.Count % 2 == 0, "Multiline has odd number of points. It must have even.");

        var lastLine = other._points.Count > 0 ? other.KnownLastLine : KnownLastLine;

        if (_points is List<Vector2> list && other._points is List<Vector2> otherList)
        {
            // one copy of the whole block; appending to itself is safe, the source is a span of the old array
            list.AddRange(CollectionsMarshal.AsSpan(otherList));
        }
        else
        {
            // appending to itself must not walk the points it adds
            var count = other._points.Count;
            for (int i = 0; i < count; i++)
                _points.Add(other._points[i]);
        }

        _lastLine = lastLine;
        _lastLineCount = _points.Count;

        return this;
    }

    /// <summary>Append single dot to position vector.</summary>
    public Multiline AppendDot(Vector2 position)
    {
        AddLine(position, position + SolidLine.s_dotOffset);

        return this;
    }

    /// <summary>Append multiple dots to given positions.</summary>
    public Multiline AppendDots(IEnumerable<Vector2> positions)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (positions)
        {
            case Vector2[] array:
                return AppendDotsCore(array);

            case List<Vector2> list:
                return AppendDotsCore(CollectionsMarshal.AsSpan(list));
        }

        foreach (var position in positions)
            AppendDot(position);

        return this;
    }

    public Multiline AppendDots(Vector2[] positions) => AppendDotsCore(positions);

    /// <summary>Append multiple dots to given positions.</summary>
    public Multiline AppendDots(ReadOnlySpan<Vector2> positions) => AppendDotsCore(positions);

    private Multiline AppendDotsCore(ReadOnlySpan<Vector2> positions)
    {
        foreach (var position in positions)
            AppendDot(position);

        return this;
    }

    /// <summary>Append straight line between two points.</summary>
    public Multiline AppendLine(Vector2 start, Vector2 end)
    {
        AddLine(start, end);

        return this;
    }

    /// <summary> Append a straight line from the last point. </summary>
    public Multiline AppendLine(Vector2 end)
    {
        AddLine(LastLine().End, end);

        return this;
    }

    /// <summary>Append straight line between two points with offset on both ends.</summary>
    public Multiline AppendLine(Vector2 start, float startOffset, Vector2 end, float endOffset)
    {
        var dir = start.DirectionTo(end);
        AddLine(start + dir * startOffset, end - dir * endOffset);

        return this;
    }

    /// <summary>Append a continuation line relative to the last line by angle and length.</summary>
    /// <param name="angle"> Relative angle to last line. </param>
    /// <param name="length"> Line length. </param>
    public Multiline AppendLineFromRef(float angle, float length)
    {
        var (refStart, start) = LastLine();
        var refLineAngle = refStart.DirectionTo(start).Angle();
        AddLine(start, start + (Vector2.Right * length).Rotated(refLineAngle + angle));

        return this;
    }

    /// <summary>Append a continuation line by angle and length and offset relative to the reference points.</summary>
    public Multiline AppendLineFromRef(Vector2 refPoint, Vector2 start, float angle, float length, float offset = 0)
    {
        var angle2 = (start - refPoint).Angle() + angle;
        var start2 = start + (Vector2.Right * offset).Rotated(angle2);
        AddLine(start2, start2 + (Vector2.Right * length).Rotated(angle2));

        return this;
    }

    /// <summary> Append a continuation line parallel to reference line given by two points. </summary>
    public Multiline AppendParallelLine(Vector2 refStart, Vector2 refEnd, float distance, float startOffset = 0, float endOffset = 0)
    {
        var dir = refStart.DirectionTo(refEnd);
        var normal = -dir.Orthogonal();

        AddLine(
            refStart + dir * startOffset + normal * distance,
            refEnd + dir * endOffset + normal * distance);

        return this;
    }

    /// <summary> Append parallel lines of the reference line given by two points, the first on it, each next one by the distance further. </summary>
    public Multiline AppendParallelLines(Vector2 refStart, Vector2 refEnd, float distance, int count)
    {
        var dir = refStart.DirectionTo(refEnd);
        var normal = -dir.Orthogonal();

        for (int i = 0; i < count; i++)
        {
            AddLine(
                refStart + normal * distance * i,
                refEnd + normal * distance * i);
        }

        return this;
    }

    /// <summary>Append parallel lines in given distances from reference line determined by two points.</summary>
    public Multiline AppendParallelLines(Vector2 refStart, Vector2 refEnd, IList<float> distances)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (distances)
        {
            case float[] array:
                return AppendParallelLinesCore(refStart, refEnd, array);

            case List<float> list:
                return AppendParallelLinesCore(refStart, refEnd, CollectionsMarshal.AsSpan(list));
        }

        var dir = refStart.DirectionTo(refEnd);
        var normal = -dir.Orthogonal();

        var distSum = 0f;
        foreach (var distance in distances)
        {
            distSum += distance;
            AddLine(
                refStart + normal * distSum,
                refEnd + normal * distSum);
        }

        return this;
    }

    public Multiline AppendParallelLines(Vector2 refStart, Vector2 refEnd, float[] distances) =>
        AppendParallelLinesCore(refStart, refEnd, distances);

    /// <summary>Append parallel lines in given distances from reference line determined by two points.</summary>
    public Multiline AppendParallelLines(Vector2 refStart, Vector2 refEnd, ReadOnlySpan<float> distances) =>
        AppendParallelLinesCore(refStart, refEnd, distances);

    private Multiline AppendParallelLinesCore(Vector2 refStart, Vector2 refEnd, ReadOnlySpan<float> distances)
    {
        var dir = refStart.DirectionTo(refEnd);
        var normal = -dir.Orthogonal();

        var distSum = 0f;
        foreach (var distance in distances)
        {
            distSum += distance;
            AddLine(
                refStart + normal * distSum,
                refEnd + normal * distSum);
        }

        return this;
    }

    /// <summary>Append parallel lines alongside normal line determined by two points.</summary>
    public Multiline AppendParallelLinesAlong(Vector2 refStart, Vector2 refEnd, Vector2 direction, IList<float> distances)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (distances)
        {
            case float[] array:
                return AppendParallelLinesAlongCore(refStart, refEnd, direction, array);

            case List<float> list:
                return AppendParallelLinesAlongCore(refStart, refEnd, direction, CollectionsMarshal.AsSpan(list));
        }

        var dir = direction.Normalized();
        var distSum = 0f;
        foreach (var distance in distances)
        {
            distSum += distance;
            AddLine(
                refStart + dir * distSum,
                refEnd + dir * distSum);
        }

        return this;
    }

    public Multiline AppendParallelLinesAlong(Vector2 refStart, Vector2 refEnd, Vector2 direction, float[] distances) =>
        AppendParallelLinesAlongCore(refStart, refEnd, direction, distances);

    /// <summary>Append parallel lines alongside normal line determined by two points.</summary>
    public Multiline AppendParallelLinesAlong(Vector2 refStart, Vector2 refEnd, Vector2 direction, ReadOnlySpan<float> distances) =>
        AppendParallelLinesAlongCore(refStart, refEnd, direction, distances);

    private Multiline AppendParallelLinesAlongCore(Vector2 refStart, Vector2 refEnd, Vector2 direction, ReadOnlySpan<float> distances)
    {
        var dir = direction.Normalized();
        var distSum = 0f;
        foreach (var distance in distances)
        {
            distSum += distance;
            AddLine(
                refStart + dir * distSum,
                refEnd + dir * distSum);
        }

        return this;
    }


    /// <summary>Append cross made by two orthogonal lines.</summary>
    public Multiline AppendCross(Vector2 center, float radius)
    {
        AddLine(
            new(center.X - radius, center.Y),
            new(center.X + radius, center.Y));
        AddLine(
            new(center.X, center.Y - radius),
            new(center.X, center.Y + radius));

        return this;
    }

    /// <summary>Append cross made by two orthogonal lines with empty center.</summary>
    public Multiline AppendCross2(Vector2 center, float outerRadius, float innerRadius)
    {
        AddLine(
            new(center.X - innerRadius, center.Y),
            new(center.X - outerRadius, center.Y));
        AddLine(
            new(center.X + innerRadius, center.Y),
            new(center.X + outerRadius, center.Y));
        AddLine(
            new(center.X, center.Y - innerRadius),
            new(center.X, center.Y - outerRadius));
        AddLine(
            new(center.X, center.Y + innerRadius),
            new(center.X, center.Y + outerRadius));

        return this;
    }

    /// <summary>Append an arrow from start point to end point with head in endpoint.</summary>
    public Multiline AppendArrow(Vector2 start, Vector2 top,
        float headRadius = Arrow_HeadRadius, float arrowAngle = Arrow_HeadAngle)
    {
        AddLine(start, top);
        AppendArrowHead(start.DirectionTo(top), top, headRadius, arrowAngle);

        return this;
    }

    /// <summary>Append arrow heads on both sides of line between two points.</summary>
    public Multiline AppendDoubleArrow(Vector2 start, Vector2 top,
        float headRadius = Arrow_HeadRadius, float arrowAngle = Arrow_HeadAngle)
    {
        AddLine(start, top);
        AppendArrowHead(start.DirectionTo(top), top, headRadius, arrowAngle);
        AppendArrowHead(top.DirectionTo(start), start, headRadius, arrowAngle);

        return this;
    }

    /// <summary>Append an arrow head from determined point and arrow direction.</summary>
    public Multiline AppendArrowHead(Vector2 direction, Vector2 top,
        float headRadius = Arrow_HeadRadius, float arrowAngle = Arrow_HeadAngle)
    {
        //side line 1
        AddLine(top, top + direction.Rotated(Pi + arrowAngle) * headRadius);
        //side line 2
        AddLine(top, top + direction.Rotated(Pi - arrowAngle) * headRadius);

        return this;
    }

    /// <summary>Append multiple arrows as vectors summation from determined point.</summary>
    /// <param name="zero"> Start of the first vector; each next one starts at the end of the one before. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsRelatively(Vector2 zero, IEnumerable<Vector2> vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (vectors)
        {
            case Vector2[] array:
                return AppendVectorsRelativelyCore(zero, array, arrowAngle, headRadius);

            case List<Vector2> list:
                return AppendVectorsRelativelyCore(zero, CollectionsMarshal.AsSpan(list), arrowAngle, headRadius);
        }

        var offset = zero;
        foreach (var vector in vectors)
            offset = AppendVector(offset, vector, arrowAngle, headRadius);

        return this;
    }

    /// <summary>Append multiple arrows as vectors summation from determined point.</summary>
    /// <param name="zero"> Start of the first vector; each next one starts at the end of the one before. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsRelatively(Vector2 zero, Vector2[] vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null) =>
        AppendVectorsRelativelyCore(zero, vectors, arrowAngle, headRadius);

    /// <summary>Append multiple arrows as vectors summation from determined point.</summary>
    /// <param name="zero"> Start of the first vector; each next one starts at the end of the one before. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsRelatively(Vector2 zero, ReadOnlySpan<Vector2> vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null) =>
        AppendVectorsRelativelyCore(zero, vectors, arrowAngle, headRadius);

    private Multiline AppendVectorsRelativelyCore(Vector2 zero, ReadOnlySpan<Vector2> vectors, float arrowAngle, float? headRadius)
    {
        var offset = zero;
        foreach (var vector in vectors)
            offset = AppendVector(offset, vector, arrowAngle, headRadius);

        return this;
    }

    /// <summary>Append arrows as vectors from determined point.</summary>
    /// <param name="zero"> Start of every vector. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsAbsolutely(Vector2 zero, IEnumerable<Vector2> vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null)
    {
        // arrays and lists are walked as spans, with no enumerator allocated
        switch (vectors)
        {
            case Vector2[] array:
                return AppendVectorsAbsolutelyCore(zero, array, arrowAngle, headRadius);

            case List<Vector2> list:
                return AppendVectorsAbsolutelyCore(zero, CollectionsMarshal.AsSpan(list), arrowAngle, headRadius);
        }

        foreach (var vector in vectors)
            _ = AppendVector(zero, vector, arrowAngle, headRadius);

        return this;
    }

    /// <summary>Append arrows as vectors from determined point.</summary>
    /// <param name="zero"> Start of every vector. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsAbsolutely(Vector2 zero, Vector2[] vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null) =>
        AppendVectorsAbsolutelyCore(zero, vectors, arrowAngle, headRadius);

    /// <summary>Append arrows as vectors from determined point.</summary>
    /// <param name="zero"> Start of every vector. </param>
    /// <param name="vectors"> Vectors drawn as arrows. </param>
    /// <param name="arrowAngle"> Angle between a vector and each side of its head, in radians. </param>
    /// <param name="headRadius"> Length of each arrow head; when not given, a quarter of the vector, from 14 to 20. </param>
    public Multiline AppendVectorsAbsolutely(Vector2 zero, ReadOnlySpan<Vector2> vectors,
        float arrowAngle = Arrow_HeadAngle, float? headRadius = null) =>
        AppendVectorsAbsolutelyCore(zero, vectors, arrowAngle, headRadius);

    private Multiline AppendVectorsAbsolutelyCore(Vector2 zero, ReadOnlySpan<Vector2> vectors, float arrowAngle, float? headRadius)
    {
        foreach (var vector in vectors)
            _ = AppendVector(zero, vector, arrowAngle, headRadius);

        return this;
    }

    /// <summary> Append the vector as an arrow from the start, its head as given or a quarter of the vector, from 14 to 20 long. </summary>
    /// <returns> End of the vector. </returns>
    private Vector2 AppendVector(Vector2 start, Vector2 vector, float arrowAngle, float? headRadius)
    {
        var end = start + vector;
        AppendArrow(start, end, headRadius ?? Clamp(vector.Length() / 4f, 14, 20), arrowAngle);

        return end;
    }

    /// <summary>Append rectangle by center, half sizes and orientation.</summary>
    /// <param name="center"> Rectangle center. </param>
    /// <param name="halfLength"> Half size of rectangle length. </param>
    /// <param name="halfWidth"> Half size of rectangle width. </param>
    /// <param name="rotationAngle"> Orientation in radians. </param>
    public Multiline AppendRectangle(Vector2 center, float halfLength, float halfWidth, float rotationAngle)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        RectangleVertices(center, halfLength, halfWidth, rotationAngle, vertices);

        return AppendRectangle(vertices);
    }

    /// <summary>Append rectangle by two vertices and height.</summary>
    /// <param name="vertex1"> Primary vertex. </param>
    /// <param name="vertex2"> Secondary vertex setting up base side of the rectangle. </param>
    /// <param name="height"> Distance of other side from base side. Positive is on left side of direction vertex/vector. </param>
    public Multiline AppendRectangle(Vector2 vertex1, Vector2 vertex2, float height)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        RectangleVertices(vertex1, vertex2, height, vertices);

        return AppendRectangle(vertices);
    }

    private Multiline AppendRectangle(ReadOnlySpan<Vector2> vertices)
    {
        AddLine(vertices[0], vertices[1]);
        AddLine(vertices[1], vertices[2]);
        AddLine(vertices[2], vertices[3]);
        AddLine(vertices[3], vertices[0]);

        return this;
    }

    /// <summary> Write the four vertices of a rectangle given by two vertices and height. </summary>
    internal static void RectangleVertices(Vector2 vertex1, Vector2 vertex2, float height, Span<Vector2> vertices)
    {
        var offset = vertex1.DirectionTo(vertex2).Orthogonal() * height;
        vertices[0] = vertex1;
        vertices[1] = vertex2;
        vertices[2] = vertex2 + offset;
        vertices[3] = vertex1 + offset;
    }

    /// <summary> Write the four vertices of a rectangle given by center, half sizes and orientation. </summary>
    internal static void RectangleVertices(Vector2 center, float halfLength, float halfWidth, float rotationAngle, Span<Vector2> vertices)
    {
        // not from the side of two vertices, as a side of zero width has no direction
        var corner1 = new Vector2(-halfLength, -halfWidth).Rotated(rotationAngle);
        var corner2 = new Vector2(-halfLength, halfWidth).Rotated(rotationAngle);
        vertices[0] = center + corner1;
        vertices[1] = center + corner2;
        vertices[2] = center - corner1;
        vertices[3] = center - corner2;
    }

    /// <summary> Append a rectangle divided into tiles, each line between them once. </summary>
    /// <param name="vertex1"> The first vertex of the rectangle. </param>
    /// <param name="vertex2"> The second vertex of the rectangle. </param>
    /// <param name="height"> Distance of the other side from the side of these vertices; positive is on the left of its direction. </param>
    /// <param name="xCount"> Number of the tiles between the vertices. </param>
    /// <param name="yCount"> Number of the tiles along the height. </param>
    public Multiline AppendTiledRectangle(Vector2 vertex1, Vector2 vertex2, float height, int xCount, int yCount)
    {
        if (xCount < 1 || yCount < 1)
        {
            return this;
        }

        AppendRectangle(vertex1, vertex2, height);

        var (length, side) = (vertex2 - vertex1, vertex1.DirectionTo(vertex2).Orthogonal() * height);
        for (int x = 1; x < xCount; x++)
        {
            var start = vertex1 + length * x / xCount;
            AddLine(start, start + side);
        }

        for (int y = 1; y < yCount; y++)
        {
            var start = vertex1 + side * y / yCount;
            AddLine(start, start + length);
        }

        return this;
    }

    /// <summary> Write the four vertices of a tile of a rectangle. </summary>
    internal static void TileVertices(Vector2 vertex1, Vector2 vertex2, float height, int xCount, int yCount, int x, int y, Span<Vector2> vertices)
    {
        var step = (vertex2 - vertex1) / xCount;
        var tileHeight = height / yCount;
        var start = vertex1 + step * x + vertex1.DirectionTo(vertex2).Orthogonal() * tileHeight * y;
        RectangleVertices(start, start + step, tileHeight, vertices);
    }

    /// <summary>Append triangle determined by three points.</summary>
    public Multiline AppendTriangle(Vector2 a, Vector2 b, Vector2 c)
    {
        AddLine(a, b);
        AddLine(b, c);
        AddLine(c, a);

        return this;
    }

    /// <summary>Append regular convex polygon determined by center point, radius, number of vertices and initial rotation towards center.</summary>
    public Multiline AppendRegularConvexPolygon(Vector2 center, float radius, int verticesCount, float rotationAngle)
    {
        if (verticesCount <= 0)
        {
            return this;
        }

        // each vertex is computed once and on the fly, no array of them
        var segmentAngle = 2 * Pi / verticesCount;
        var first = PolygonVertex(center, radius, rotationAngle);
        var previous = first;
        for (int i = 1; i < verticesCount; i++)
        {
            var vertex = PolygonVertex(center, radius, rotationAngle + segmentAngle * i);
            AddLine(previous, vertex);
            previous = vertex;
        }

        // closing line
        AddLine(previous, first);

        return this;
    }

    /// <summary> Append a line through the vertices, the last one joined to the first when closed. </summary>
    /// <remarks> The pattern of the pen runs on across the vertices; a polygon starts it again on each side. </remarks>
    public Multiline AppendPolyline(ReadOnlySpan<Vector2> vertices, bool closed = false)
    {
        if (vertices.Length < 2)
        {
            return this;
        }

        Pen.AppendPolyline(_points, vertices, closed);
        if (closed)
            RememberLastLine(vertices[^1], vertices[0]);
        else
            RememberLastLine(vertices[^2], vertices[^1]);

        return this;
    }

    /// <summary> Append a circumference of a circle. </summary>
    public Multiline AppendCircle(Vector2 center, float radius) =>
        AppendEllipse(center, radius, radius, 0);

    /// <summary> Append a circumference of an ellipse rotated by the angle. </summary>
    public Multiline AppendEllipse(Vector2 center, float radiusA, float radiusB, float angle)
    {
        Span<Vector2> vertices = stackalloc Vector2[CanvasItemExtension.ArcPointCount(Max(Abs(radiusA), Abs(radiusB)))];
        CanvasItemExtension.EllipseVertices(center, radiusA, radiusB, angle, vertices);

        return AppendPolyline(vertices, closed: true);
    }

    /// <summary> Append an arc of a circle from the start to the end angle. </summary>
    public Multiline AppendArc(Vector2 center, float radius, float start, float end) =>
        AppendEllipticArc(center, radius, radius, 0, start, end);

    /// <summary> Append an arc of an ellipse rotated by the angle, from the start to the end parameter. </summary>
    /// <remarks> The parameter is the eccentric anomaly, measured from the axis A. An arc of more than a full turn ends after it. </remarks>
    public Multiline AppendEllipticArc(Vector2 center, float radiusA, float radiusB, float angle, float start, float end)
    {
        end = start + Math.Clamp(end - start, -Tau, Tau);
        Span<Vector2> vertices = stackalloc Vector2[CanvasItemExtension.ArcPointCount(Max(Abs(radiusA), Abs(radiusB)), end - start)];
        CanvasItemExtension.EllipticArcVertices(center, radiusA, radiusB, angle, start, end, vertices);

        return AppendPolyline(vertices);
    }

    /// <summary>Mirror all points to line parallel to x-axis.</summary>
    /// <param name="y"> Y coordinate of a mirror line. </param>
    public Multiline MirrorX(float y) =>
        AppendTransformed(_points.Count, KnownLastLine, new Transform2D(1, 0, 0, -1, 0, 2 * y));

    /// <summary>Mirror all points to line parallel to y-axis.</summary>
    /// <param name="x"> X coordinate of a mirror line. </param>
    public Multiline MirrorY(float x) =>
        AppendTransformed(_points.Count, KnownLastLine, new Transform2D(-1, 0, 0, 1, 2 * x, 0));

    /// <summary>Mirror all points to line determined by one point and direction vector.</summary>
    /// <param name="mirrorPoint"> Point of mirror line. </param>
    /// <param name="mirrorLineDir"> Direction vector of mirror line. A zero vector mirrors through the point. </param>
    public Multiline MirrorByDirection(Vector2 mirrorPoint, Vector2 mirrorLineDir) =>
        AppendTransformed(_points.Count, KnownLastLine, Reflection(mirrorPoint, mirrorLineDir.Normalized()));

    /// <summary>Mirror all points to line determined by two points.</summary>
    /// <param name="mirrorPointA"> First point of mirror line. </param>
    /// <param name="mirrorPointB"> Second point of mirror line. Equal points mirror through the point. </param>
    public Multiline MirrorByPoints(Vector2 mirrorPointA, Vector2 mirrorPointB) =>
        MirrorByDirection(mirrorPointA, mirrorPointB - mirrorPointA);

    /// <summary>Rotate all points around given center.</summary>
    /// <param name="center"> Rotation center. </param>
    /// <param name="angle"> Rotation angle. </param>
    public Multiline Rotate(Vector2 center, float angle) =>
        AppendTransformed(_points.Count, KnownLastLine, Rotation(center, angle));

    /// <summary>Rotate all points around given center and angles.</summary>
    /// <param name="center"> Rotation center. </param>
    /// <param name="angle"> Rotation angle. </param>
    /// <param name="repeatCount"> Number of a rotation repetition. </param>
    public Multiline Rotate(Vector2 center, float angle, int repeatCount)
    {
        var (count, lastLine) = (_points.Count, KnownLastLine);
        EnsureCapacity(count * (1 + Math.Max(0, repeatCount)));

        var currentAngle = 0f;
        for (int j = 0; j < repeatCount; j++)
        {
            currentAngle += angle;
            AppendTransformed(count, lastLine, Rotation(center, currentAngle));
        }

        return this;
    }

    /// <summary>Rotate all points around given center and angles.</summary>
    /// <param name="center"> Rotation center. </param>
    /// <param name="angles"> Rotation angles. </param>
    public Multiline Rotate(Vector2 center, params float[] angles) =>
        RotateCore(center, angles);

    /// <summary>Rotate all points around given center and angles.</summary>
    /// <param name="center"> Rotation center. </param>
    /// <param name="angles"> Rotation angles. </param>
    /// <remarks> Called with angles listed, a compiler of C# 13 or newer makes the span on the stack, with no array allocated. </remarks>
    public Multiline Rotate(Vector2 center, params ReadOnlySpan<float> angles) =>
        RotateCore(center, angles);

    private Multiline RotateCore(Vector2 center, ReadOnlySpan<float> angles)
    {
        var (count, lastLine) = (_points.Count, KnownLastLine);
        EnsureCapacity(count * (1 + angles.Length));

        foreach (var angle in angles)
            AppendTransformed(count, lastLine, Rotation(center, angle));

        return this;
    }

    /// <summary> Rotation by the angle around the center, computing its sine and cosine once for all points. </summary>
    private static Transform2D Rotation(Vector2 center, float angle)
    {
        var (sin, cos) = MathF.SinCos(angle);

        // R(v - c) + c = Rv + (c - Rc)
        return new Transform2D(cos, sin, -sin, cos,
            center.X - (cos * center.X - sin * center.Y),
            center.Y - (sin * center.X + cos * center.Y));
    }

    /// <summary> Reflection over the line through the point with the unit direction; a zero direction reflects through the point. </summary>
    private static Transform2D Reflection(Vector2 point, Vector2 unitDir)
    {
        // R = 2nnᵀ - I, the same as Vector2.Reflect
        var xx = 2 * unitDir.X * unitDir.X - 1;
        var xy = 2 * unitDir.X * unitDir.Y;
        var yy = 2 * unitDir.Y * unitDir.Y - 1;

        return new Transform2D(xx, xy, xy, yy,
            point.X - (xx * point.X + xy * point.Y),
            point.Y - (xy * point.X + yy * point.Y));
    }

    private void EnsureCapacity(int capacity)
    {
        if (_points is List<Vector2> list)
            list.EnsureCapacity(capacity);
    }

    /// <summary> Append transformed copies of the first points. </summary>
    /// <param name="count"> Number of the first points to copy. </param>
    /// <param name="lastLine"> The last line of these points, when known. </param>
    /// <param name="transform"> Transformation of the copies. </param>
    private Multiline AppendTransformed(int count, (Vector2 Start, Vector2 End)? lastLine, Transform2D transform)
    {
        if (_points is List<Vector2> list)
        {
            // write the copies in place, not one Add through the interface per point
            var start = list.Count;
            list.EnsureCapacity(start + count);
            CollectionsMarshal.SetCount(list, start + count);
            var span = CollectionsMarshal.AsSpan(list);
            for (int i = 0; i < count; i++)
                span[start + i] = transform * span[i];
        }
        else
        {
            for (int i = 0; i < count; i++)
                _points.Add(transform * _points[i]);
        }

        // the copies come last now
        _lastLine = lastLine is { } line ? (transform * line.Start, transform * line.End) : null;
        _lastLineCount = _points.Count;

        return this;
    }

    /// <summary>Remove last line (two points) from collection of points.</summary>
    public Multiline RemoveLast()
    {
        _lastLine = null;
        if (_points.Count > 1)
        {
            _points.RemoveAt(_points.Count - 1);
            _points.RemoveAt(_points.Count - 1);
        }
        return this;
    }

    /// <summary>Remove all points from collection.</summary>
    public Multiline Clear()
    {
        _points.Clear();
        _lastLine = null;
        return this;
    }

    /// <summary>Get position of vertices of regular convex polygon.</summary>
    public static IEnumerable<Vector2> RegularConvexPolygonVertices(Vector2 center, float radius, int verticesCount, float rotationAngle)
    {
        var segmentAngle = 2 * Pi / verticesCount;
        for (int i = 0; i < verticesCount; i++)
            yield return PolygonVertex(center, radius, rotationAngle + segmentAngle * i);
    }

    /// <summary> Write the vertices of a regular convex polygon to the given span, as many as it holds. </summary>
    public static void RegularConvexPolygonVertices(Vector2 center, float radius, float rotationAngle, Span<Vector2> vertices)
    {
        var segmentAngle = 2 * Pi / vertices.Length;
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = PolygonVertex(center, radius, rotationAngle + segmentAngle * i);
    }

    private static Vector2 PolygonVertex(Vector2 center, float radius, float angle)
    {
        var (sin, cos) = MathF.SinCos(angle);
        return new(radius * cos + center.X, radius * sin + center.Y);
    }

    /// <summary> New multiline with the points of both operands, the pen of the left one; neither operand changes. </summary>
    /// <remarks> Up to 0.23 the sum was the left operand with the right one appended. To add to an existing multiline use <see cref="Append(Multiline)"/>. </remarks>
    public static Multiline operator +(Multiline a, Multiline b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        // a sum is a new multiline; neither operand changes
        var sum = new Multiline(new List<Vector2>(a._points), a._pen, a._penKey)
        {
            _penPalette = a._penPalette,
            _lastLine = a._lastLine,
            _lastLineCount = a._lastLineCount,
        };

        return sum.Append(b);
    }
}