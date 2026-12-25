namespace GodotSharpSome.Drawing2D;

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using static Godot.Mathf;

public static class CanvasItemExtension
{
    /// <summary> Fewest points of an arc, so that a small circle is still drawn. </summary>
    private const int MinArcPoints = 8;

    /// <summary> Most points of an arc; more would not be seen even on a large circle. </summary>
    private const int MaxArcPoints = 256;

    /// <summary> Largest vertex count of a polygon kept on the stack. </summary>
    private const int MaxStackVertices = 256;

    /// <summary> Reused list of points of the outlines, so that drawing them allocates no list and no array. </summary>
    [ThreadStatic]
    private static List<Vector2>? s_scratchPoints;

    /// <summary> Empty list for points of one outline; the points are drawn before the list is used again. </summary>
    private static List<Vector2> ScratchPoints(int capacity)
    {
        var points = s_scratchPoints ??= new List<Vector2>(capacity);
        points.Clear();
        points.EnsureCapacity(capacity);

        return points;
    }

    /// <summary> Number of points of a full circle, so that its sides depart from the true circle by a quarter of a pixel at most. </summary>
    /// <remarks> The departure of a side is r(1 - cos(π/n)) ≈ π²r/(2n²); a quarter of a pixel gives n = π√(2r). </remarks>
    internal static int ArcPointCount(float radius)
    {
        // clamped while a float, so that a huge or infinite radius cannot overflow the count; NaN takes the fewest
        var count = Pi * MathF.Sqrt(2 * MathF.Abs(radius));

        return float.IsNaN(count) ? MinArcPoints : (int)MathF.Ceiling(Math.Clamp(count, MinArcPoints, MaxArcPoints));
    }

    /// <summary> Number of points of an arc, both ends included, as dense as those of the full circle. </summary>
    /// <remarks> An arc of more than a full turn has no more points than the full circle. </remarks>
    internal static int ArcPointCount(float radius, float sweep)
    {
        var turn = Math.Min(MathF.Abs(sweep) / Tau, 1);

        return float.IsNaN(turn) ? 2 : Math.Max(2, (int)MathF.Ceiling(ArcPointCount(radius) * turn) + 1);
    }

    /// <summary>Draw a single dot.</summary>
    public static CanvasItem DrawDot(this CanvasItem canvas, Vector2 position, Color color)
    {
        // width -1 draws primitive lines, the cheapest; a dot one pixel long needs no thickness
        Span<Vector2> points = stackalloc Vector2[2];
        points[0] = position;
        points[1] = position + SolidLine.s_dotOffset;
        canvas.DrawMultiline(points, color, -1);

        return canvas;
    }

    /// <summary>Draw series of dots.</summary>
    public static CanvasItem DrawDots(this CanvasItem canvas, IList<Vector2> positions, Color color)
    {
        var points = ScratchPoints(2 * positions.Count);
        SolidLine.AppendDots(points, positions);

        return canvas.DrawSegments(CollectionsMarshal.AsSpan(points), color, -1, false);
    }

    /// <summary>Draw series of dots.</summary>
    /// <remarks> An array has its own overload, as it converts to a list and to a span alike. </remarks>
    public static CanvasItem DrawDots(this CanvasItem canvas, Vector2[] positions, Color color) =>
        canvas.DrawDots(new ReadOnlySpan<Vector2>(positions), color);

    /// <summary>Draw series of dots.</summary>
    public static CanvasItem DrawDots(this CanvasItem canvas, ReadOnlySpan<Vector2> positions, Color color)
    {
        var points = ScratchPoints(2 * positions.Length);
        SolidLine.AppendDotsCore(points, positions);

        return canvas.DrawSegments(CollectionsMarshal.AsSpan(points), color, -1, false);
    }

    /// <summary> Draw separate segments; none draws nothing, as the engine reports an error for it. </summary>
    private static CanvasItem DrawSegments(this CanvasItem canvas, ReadOnlySpan<Vector2> points, Color color, float width, bool antialiased)
    {
        if (points.Length > 0)
        {
            canvas.DrawMultiline(points, color, width, antialiased);
        }

        return canvas;
    }

    /// <summary> Draw the lines of a multiline without a copy of its points. </summary>
    /// <remarks> Call it as <c>this.DrawMultiline(multiline, color)</c>, as an extension method. Prefer it to <c>DrawMultiline(multiline.Points(), …)</c>,
    /// which copies all the points on every call. </remarks>
    public static CanvasItem DrawMultiline(this CanvasItem canvas, Multiline multiline, Color color,
        float width = -1, bool antialiased = false) =>
        canvas.DrawSegments(multiline.AsSpan(), color, width, antialiased);

    /// <summary>Draw a circumference of a circle.</summary>
    public static CanvasItem DrawCircleOutline(this CanvasItem canvas, Vector2 center, float radius, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        if (lineType is not (null or SolidLine))
        {
            return canvas.DrawEllipseOutline(center, radius, radius, 0, lineColor, lineWidth, lineType, antialiased);
        }

        canvas.DrawArc(center, radius, 0, Tau, ArcPointCount(radius, Tau), lineColor, lineWidth, antialiased);

        return canvas;
    }

    /// <summary>Draw a plane region of a circle or disc.</summary>
    public static CanvasItem DrawCircleRegion(this CanvasItem canvas, Vector2 center, float radius, Color regionColor,
        bool antialiased = false)
    {
        canvas.DrawCircle(center, radius, regionColor, filled: true, width: -1, antialiased: antialiased);

        return canvas;
    }

    /// <summary>Draw a circumference and plane region of a circle.</summary>
    public static CanvasItem DrawCircle(this CanvasItem canvas, Vector2 center, float radius, Color lineColor, Color regionColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawCircleRegion(center, radius, regionColor, antialiased);
        canvas.DrawCircleOutline(center, radius, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary>Draw a circumference of an ellipse.</summary>
    /// <remarks> The line has the same width all around, and the draw transform of the canvas item stays as it was. </remarks>
    public static CanvasItem DrawEllipseOutline(this CanvasItem canvas, Vector2 center, float radiusA, float radiusB, float angle, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[ArcPointCount(Max(Abs(radiusA), Abs(radiusB)))];
        EllipseVertices(center, radiusA, radiusB, angle, vertices);

        return canvas.DrawPolyline(vertices, lineColor, lineWidth, lineType, closed: true, antialiased);
    }

    /// <summary>Draw a plane region of an ellipse.</summary>
    /// <remarks> The draw transform of the canvas item stays as it was. An ellipse with a zero radius has no region. </remarks>
    public static CanvasItem DrawEllipseRegion(this CanvasItem canvas, Vector2 center, float radiusA, float radiusB, float angle, Color regionColor,
        bool antialiased = false)
    {
        if (radiusA == 0 || radiusB == 0)
        {
            return canvas;
        }

        var count = ArcPointCount(Max(Abs(radiusA), Abs(radiusB)));
        Span<Vector2> vertices = stackalloc Vector2[count];
        EllipseVertices(center, radiusA, radiusB, angle, vertices);

        canvas.DrawColoredPolygon(vertices, regionColor, ReadOnlySpan<Vector2>.Empty, null);
        if (antialiased)
        {
            canvas.DrawRegionRim(vertices, regionColor);
        }

        return canvas;
    }

    /// <summary> Write points of an ellipse rotated by the angle, evenly spread by the parameter, as many as the span holds. </summary>
    /// <remarks> The first point lies on the axis A; the last one does not repeat it. </remarks>
    public static void EllipseVertices(Vector2 center, float radiusA, float radiusB, float angle, Span<Vector2> vertices)
        => EllipseVertices(center, radiusA, radiusB, angle, 0, 2 * Pi / vertices.Length, vertices);

    /// <summary> Write points of an elliptic arc rotated by the angle, from the start to the end parameter, as many as the span holds. </summary>
    /// <remarks> Both ends are included; a single point lies at the start. The parameter is the eccentric anomaly, measured from the axis A. </remarks>
    public static void EllipticArcVertices(Vector2 center, float radiusA, float radiusB, float angle, float start, float end, Span<Vector2> vertices)
        => EllipseVertices(center, radiusA, radiusB, angle, start, vertices.Length > 1 ? (end - start) / (vertices.Length - 1) : 0, vertices);

    private static void EllipseVertices(Vector2 center, float radiusA, float radiusB, float angle, float start, float step, Span<Vector2> vertices)
    {
        var (sinAngle, cosAngle) = MathF.SinCos(angle);

        for (int i = 0; i < vertices.Length; i++)
        {
            var (sin, cos) = MathF.SinCos(start + step * i);
            var x = radiusA * cos;
            var y = radiusB * sin;
            vertices[i] = new Vector2(
                center.X + x * cosAngle - y * sinAngle,
                center.Y + x * sinAngle + y * cosAngle);
        }
    }

    /// <summary>Draw a circumference and plane region of an ellipse.</summary>
    public static CanvasItem DrawEllipse(this CanvasItem canvas, Vector2 center, float radiusA, float radiusB, float angle, Color lineColor, Color regionColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawEllipseRegion(center, radiusA, radiusB, angle, regionColor, antialiased);
        canvas.DrawEllipseOutline(center, radiusA, radiusB, angle, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary>Draw a perimeter of a triangle.</summary>
    public static CanvasItem DrawTriangleOutline(this CanvasItem canvas, Vector2 a, Vector2 b, Vector2 c, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[3];
        vertices[0] = a;
        vertices[1] = b;
        vertices[2] = c;

        return canvas.DrawClosedOutline(vertices, lineColor, lineWidth, lineType, antialiased);
    }

    /// <summary>Draw a plane region of a triangle.</summary>
    public static CanvasItem DrawTriangleRegion(this CanvasItem canvas, Vector2 a, Vector2 b, Vector2 c, Color regionColor,
        bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[3];
        vertices[0] = a;
        vertices[1] = b;
        vertices[2] = c;
        canvas.DrawColoredPolygon(vertices, regionColor, ReadOnlySpan<Vector2>.Empty, null);
        if (antialiased)
        {
            canvas.DrawRegionRim(vertices, regionColor);
        }

        return canvas;
    }

    /// <summary>Draw a perimeter and plane region of a triangle.</summary>
    public static CanvasItem DrawTriangle(this CanvasItem canvas, Vector2 a, Vector2 b, Vector2 c, Color lineColor, Color regionColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawTriangleRegion(a, b, c, regionColor, antialiased);
        canvas.DrawTriangleOutline(a, b, c, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary>Draw a perimeter of a rectangle.</summary>
    public static CanvasItem DrawRectangleOutline(this CanvasItem canvas, Vector2 center, float length, float width, float rotationAngle, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(center, length / 2, width / 2, rotationAngle, vertices);

        return canvas.DrawClosedOutline(vertices, lineColor, lineWidth, lineType, antialiased);
    }

    /// <summary>Draw a perimeter of a rectangle.</summary>
    public static CanvasItem DrawRectangleOutline(this CanvasItem canvas, Vector2 vertex1, Vector2 vertex2, float height, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(vertex1, vertex2, height, vertices);

        return canvas.DrawClosedOutline(vertices, lineColor, lineWidth, lineType, antialiased);
    }

    /// <summary>Draw a plane region of a rectangle.</summary>
    public static CanvasItem DrawRectangleRegion(this CanvasItem canvas, Vector2 center, float length, float width, float rotationAngle, Color regionColor,
        bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(center, length / 2, width / 2, rotationAngle, vertices);
        canvas.DrawColoredPolygon(vertices, regionColor, ReadOnlySpan<Vector2>.Empty, null);
        if (antialiased)
        {
            canvas.DrawRegionRim(vertices, regionColor);
        }

        return canvas;
    }

    /// <summary>Draw a plane region of a rectangle.</summary>
    public static CanvasItem DrawRectangleRegion(this CanvasItem canvas, Vector2 vertex1, Vector2 vertex2, float height, Color regionColor,
        bool antialiased = false)
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        Multiline.RectangleVertices(vertex1, vertex2, height, vertices);
        canvas.DrawColoredPolygon(vertices, regionColor, ReadOnlySpan<Vector2>.Empty, null);
        if (antialiased)
        {
            canvas.DrawRegionRim(vertices, regionColor);
        }

        return canvas;
    }

    /// <summary>Draw a perimeter and plane region of a rectangle.</summary>
    public static CanvasItem DrawRectangle(this CanvasItem canvas, Vector2 center, float length, float width, float rotationAngle, Color lineColor, Color regionColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawRectangleRegion(center, length, width, rotationAngle, regionColor, antialiased);
        canvas.DrawRectangleOutline(center, length, width, rotationAngle, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary>Draw a perimeter and plane region of a rectangle.</summary>
    public static CanvasItem DrawRectangle(this CanvasItem canvas, Vector2 vertex1, Vector2 vertex2, float height, Color lineColor, Color regionColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawRectangleRegion(vertex1, vertex2, height, regionColor, antialiased);
        canvas.DrawRectangleOutline(vertex1, vertex2, height, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary> Draw a rectangle divided into tiles. </summary>
    /// <param name="canvas"> Target of the drawing. </param>
    /// <param name="vertex1"> The first vertex of the rectangle. </param>
    /// <param name="vertex2"> The second vertex of the rectangle. </param>
    /// <param name="height"> Distance of the other side from the side of these vertices; positive is on the left of its direction. </param>
    /// <param name="lineColor"> Color of the lines. </param>
    /// <param name="tiling"> Numbers and colors of the tiles. </param>
    /// <param name="lineWidth"> Width of the lines. </param>
    /// <param name="antialiased"> Whether the lines are smooth. </param>
    /// <returns> The canvas item, to chain drawing calls. </returns>
    public static CanvasItem DrawTiledRectangle(this CanvasItem canvas, Vector2 vertex1, Vector2 vertex2, float height, Color lineColor,
        StackedBondOptions tiling, float lineWidth = 1, bool antialiased = false)
    {
        if (tiling.XCount < 1 || tiling.YCount < 1)
        {
            return canvas;
        }

        Span<Vector2> vertices = stackalloc Vector2[4];
        for (int y = 0; y < tiling.YCount; y++)
        {
            for (int x = 0; x < tiling.XCount; x++)
            {
                if (((x + y) % 2 == 0 ? tiling.OddColor : tiling.EvenColor) is { } color)
                {
                    Multiline.TileVertices(vertex1, vertex2, height, tiling.XCount, tiling.YCount, x, y, vertices);
                    canvas.DrawColoredPolygon(vertices, color, ReadOnlySpan<Vector2>.Empty, null);
                }
            }
        }

        // two points of each side and of each line between the tiles
        var lines = new Multiline(ScratchPoints(2 * (tiling.XCount + tiling.YCount + 2)))
            .AppendTiledRectangle(vertex1, vertex2, height, tiling.XCount, tiling.YCount);

        return canvas.DrawMultiline(lines, lineColor, lineWidth, antialiased);
    }

    /// <summary>Draw a perimeter of a regular convex polygon.</summary>
    public static CanvasItem DrawRegularConvexPolygonOutline(this CanvasItem canvas, Vector2 center, float radius, int verticesCount, float rotationAngle, Color lineColor,
        float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        if (verticesCount <= 0)
        {
            return canvas;
        }

        Span<Vector2> vertices = verticesCount <= MaxStackVertices
            ? stackalloc Vector2[verticesCount]
            : new Vector2[verticesCount];
        Multiline.RegularConvexPolygonVertices(center, radius, rotationAngle, vertices);

        return canvas.DrawClosedOutline(vertices, lineColor, lineWidth, lineType, antialiased);
    }

    /// <summary>Draw a plane region of a regular convex polygon.</summary>
    public static CanvasItem DrawRegularConvexPolygonRegion(this CanvasItem canvas, Vector2 center, float radius, int verticesCount, float rotationAngle, Color regionColor,
        bool antialiased = false)
    {
        // fewer vertices make no region, Godot would only report an invalid polygon
        if (verticesCount < 3)
        {
            return canvas;
        }

        Span<Vector2> vertices = verticesCount <= MaxStackVertices
            ? stackalloc Vector2[verticesCount]
            : new Vector2[verticesCount];
        Multiline.RegularConvexPolygonVertices(center, radius, rotationAngle, vertices);
        canvas.DrawColoredPolygon(vertices, regionColor, ReadOnlySpan<Vector2>.Empty, null);
        if (antialiased)
        {
            canvas.DrawRegionRim(vertices, regionColor);
        }

        return canvas;
    }

    /// <summary> Smooth the edge of a drawn region by a thin antialiased rim of its own color, as a polygon has no antialiasing. </summary>
    private static void DrawRegionRim(this CanvasItem canvas, ReadOnlySpan<Vector2> vertices, Color color)
    {
        if (vertices.Length < 3)
        {
            return;
        }

        var rim = ScratchPoints(vertices.Length + 1);
        for (int i = 0; i < vertices.Length; i++)
            rim.Add(vertices[i]);

        rim.Add(vertices[0]);
        canvas.DrawPolyline(CollectionsMarshal.AsSpan(rim), color, 1, true);
    }

    /// <summary> Draw a line through the vertices, the last one joined to the first when closed, by the line type in one call. </summary>
    /// <remarks> The pattern of the line type runs on across the vertices; a polygon outline starts it again on each side. </remarks>
    public static CanvasItem DrawPolyline(this CanvasItem canvas, ReadOnlySpan<Vector2> vertices, Color lineColor, float lineWidth,
        IStraightLineAppender? lineType, bool closed = false, bool antialiased = false)
    {
        if (lineType is not (null or SolidLine))
        {
            return canvas.DrawPatternedPolyline(vertices, closed, lineColor, lineWidth, lineType, antialiased);
        }

        if (closed)
        {
            return canvas.DrawClosedPolyline(vertices, lineColor, lineWidth, antialiased);
        }

        // the engine reports an error for a line of fewer points
        if (vertices.Length > 1)
        {
            canvas.DrawPolyline(vertices, lineColor, lineWidth, antialiased);
        }

        return canvas;
    }

    /// <summary> Draw a line through the vertices by the line type, its pattern running on across them, in one call. </summary>
    private static CanvasItem DrawPatternedPolyline(this CanvasItem canvas, ReadOnlySpan<Vector2> vertices, bool closed, Color lineColor,
        float lineWidth, IStraightLineAppender lineType, bool antialiased)
    {
        var points = ScratchPoints(2 * vertices.Length);
        lineType.AppendPolyline(points, vertices, closed);

        return canvas.DrawSegments(CollectionsMarshal.AsSpan(points), lineColor, lineWidth, antialiased);
    }

    /// <summary> Draw one solid polyline, the last vertex joined to the first, so that its corners are joined, not gapped. </summary>
    private static CanvasItem DrawClosedPolyline(this CanvasItem canvas, ReadOnlySpan<Vector2> vertices, Color lineColor,
        float lineWidth, bool antialiased)
    {
        if (vertices.Length < 2)
        {
            return canvas;
        }

        var closed = ScratchPoints(vertices.Length + 1);
        for (int i = 0; i < vertices.Length; i++)
            closed.Add(vertices[i]);

        closed.Add(vertices[0]);
        canvas.DrawPolyline(CollectionsMarshal.AsSpan(closed), lineColor, lineWidth, antialiased);

        return canvas;
    }

    /// <summary> Draw the sides of a polygon, the last vertex joined to the first, by the line type in one call. </summary>
    private static CanvasItem DrawClosedOutline(this CanvasItem canvas, ReadOnlySpan<Vector2> vertices, Color lineColor,
        float lineWidth, IStraightLineAppender? lineType, bool antialiased)
    {
        if (lineType is null or SolidLine)
        {
            // a solid outline is one closed polyline: half the points of separate sides
            return canvas.DrawClosedPolyline(vertices, lineColor, lineWidth, antialiased);
        }

        var points = ScratchPoints(2 * vertices.Length);
        IStraightLineAppender.AppendSides(lineType, points, vertices, closed: true);

        return canvas.DrawSegments(CollectionsMarshal.AsSpan(points), lineColor, lineWidth, antialiased);
    }

    /// <summary>Draw a perimeter and plane region of a regular convex polygon.</summary>
    public static CanvasItem DrawRegularConvexPolygon(this CanvasItem canvas, Vector2 center, float radius, int verticesCount, float rotationAngle, Color lineColor, Color regionColor,
            float lineWidth = 1, IStraightLineAppender? lineType = null, bool antialiased = false)
    {
        canvas.DrawRegularConvexPolygonRegion(center, radius, verticesCount, rotationAngle, regionColor, antialiased);
        canvas.DrawRegularConvexPolygonOutline(center, radius, verticesCount, rotationAngle, lineColor, lineWidth, lineType, antialiased);

        return canvas;
    }

    /// <summary>Draw text rotated by the angle, with vertical and horizontal alignment of its box.</summary>
    /// <param name="canvas"> Target of the drawing. </param>
    /// <param name="font"> Text font. </param>
    /// <param name="position"> Position of the text box. </param>
    /// <param name="text"> Text to draw. </param>
    /// <param name="angle"> Text rotation. </param>
    /// <param name="textBoxHorizontalAlignment"> Horizontal alignment of the text. It is different from original implementation.
    /// This alignment is alignment of text box and text box is always fit to width of text, means width in native method is set to -1. </param>
    /// <param name="verticalAlignment"> Vertical alignment of the text. Note: VerticalAlignment.Fill has no effect. </param>
    /// <param name="fontSize"> Text font size. </param>
    /// <param name="modulate"> Color of the text; white when not given. </param>
    /// <param name="justificationFlags"> Justification of the text. </param>
    /// <param name="direction"> Direction of the text. </param>
    /// <param name="orientation"> Orientation of the text. </param>
    /// <returns> The canvas item, to chain drawing calls. </returns>
    /// <remarks> A rotated text resets the draw transform of the canvas item to identity. </remarks>
    public static CanvasItem DrawString(this CanvasItem canvas, Font font, Vector2 position, string text, float angle,
        HorizontalAlignment textBoxHorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment verticalAlignment = VerticalAlignment.Bottom,
        int fontSize = 16, Color? modulate = null,
        TextServer.JustificationFlag justificationFlags = TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound,
        TextServer.Direction direction = TextServer.Direction.Auto, TextServer.Orientation orientation = TextServer.Orientation.Horizontal)
    {
        var origin = TextBoxOrigin(font, text, fontSize, textBoxHorizontalAlignment, verticalAlignment, orientation);

        // a level text needs no transform, so the transform of the caller stays
        if (angle == 0)
        {
            canvas.DrawString(font, position + origin, text,
                HorizontalAlignment.Left, -1, fontSize, modulate, justificationFlags, direction, orientation);

            return canvas;
        }

        canvas.DrawSetTransform(position, angle, Vector2.One);
        canvas.DrawString(font, origin, text,
            HorizontalAlignment.Left, -1, fontSize, modulate, justificationFlags, direction, orientation);
        canvas.DrawSetTransform(Vector2.Zero, 0, Vector2.One);

        return canvas;
    }

    /// <summary>Draw text rotated by the angle, with vertical and horizontal alignment of its box.</summary>
    /// <param name="canvas"> Target of the drawing. </param>
    /// <param name="font"> Text font. </param>
    /// <param name="position"> Position of the text box. </param>
    /// <param name="text"> Text to draw. </param>
    /// <param name="angle"> Text rotation. </param>
    /// <param name="textBoxHorizontalAlignment"> Horizontal alignment of the text. It is different from original implementation.
    /// This alignment is alignment of text box and text box is always fit to width of text, means width in native method is set to -1. </param>
    /// <param name="verticalAlignment"> Vertical alignment of the text. Note: VerticalAlignment.Fill has no effect. </param>
    /// <param name="fontSize"> Text font size. </param>
    /// <param name="size"> Width of the outline. </param>
    /// <param name="modulate"> Color of the text; white when not given. </param>
    /// <param name="justificationFlags"> Justification of the text. </param>
    /// <param name="direction"> Direction of the text. </param>
    /// <param name="orientation"> Orientation of the text. </param>
    /// <returns> The canvas item, to chain drawing calls. </returns>
    /// <remarks> A rotated text resets the draw transform of the canvas item to identity. </remarks>
    public static CanvasItem DrawStringOutline(this CanvasItem canvas, Font font, Vector2 position, string text, float angle,
        HorizontalAlignment textBoxHorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment verticalAlignment = VerticalAlignment.Bottom,
        int fontSize = 16, int size = 1, Color? modulate = null,
        TextServer.JustificationFlag justificationFlags = TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound,
        TextServer.Direction direction = TextServer.Direction.Auto, TextServer.Orientation orientation = TextServer.Orientation.Horizontal)
    {
        var origin = TextBoxOrigin(font, text, fontSize, textBoxHorizontalAlignment, verticalAlignment, orientation);

        // a level text needs no transform, so the transform of the caller stays
        if (angle == 0)
        {
            canvas.DrawStringOutline(font, position + origin, text,
                HorizontalAlignment.Left, -1, fontSize, size, modulate, justificationFlags, direction, orientation);

            return canvas;
        }

        canvas.DrawSetTransform(position, angle, Vector2.One);
        canvas.DrawStringOutline(font, origin, text,
            HorizontalAlignment.Left, -1, fontSize, size, modulate, justificationFlags, direction, orientation);
        canvas.DrawSetTransform(Vector2.Zero, 0, Vector2.One);

        return canvas;
    }

    /// <summary> Origin of the text in the rotated frame, so that its box is aligned to the position. </summary>
    /// <remarks> The text is shaped to measure it only when the alignment needs its size. </remarks>
    private static Vector2 TextBoxOrigin(Font font, string text, int fontSize,
        HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment, TextServer.Orientation orientation)
    {
        var shift = TextBoxShift(horizontalAlignment, verticalAlignment, orientation);

        return shift == Vector2.Zero ? shift : shift * font.GetStringSize(text, fontSize: fontSize, orientation: orientation);
    }

    /// <summary> Shift of the origin of the text by its alignment, in multiples of the size of the text. </summary>
    internal static Vector2 TextBoxShift(HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment,
        TextServer.Orientation orientation)
    {
        // a vertical text hangs down from its origin, which is in the middle of its width
        if (orientation == TextServer.Orientation.Vertical)
        {
            return new Vector2(
                horizontalAlignment == HorizontalAlignment.Right ? -0.5f : 0,
                verticalAlignment == VerticalAlignment.Center ? -0.5f : 0);
        }

        // the vertical shift is halved, as it always was
        return new Vector2(
            horizontalAlignment switch
            {
                HorizontalAlignment.Center => -0.5f,
                HorizontalAlignment.Right => -1f,
                _ => 0f,
            },
            verticalAlignment switch
            {
                VerticalAlignment.Center => 0.25f,
                VerticalAlignment.Top => 0.5f,
                _ => 0f,
            });
    }
}