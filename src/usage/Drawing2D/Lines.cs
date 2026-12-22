using Godot;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static Godot.Mathf;

namespace GodotSharpSome.Drawing2D.Examples;

public partial class Lines : ExampleNodeBase
{
    private float _value;

    /// <summary> One multiline reused for every drawing, so that a frame allocates no multiline and no point array. </summary>
    private readonly Multiline _multiline = new(16 * 2);

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private Tween _tween;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

    public override void _Ready()
    {
        base._Ready();
        StartTween();
    }

    public override void _Draw()
    {
        // I
        DrawLineTypes(LeftBottom(1), RowHeight / 3f, CellWidth / 2f, CellWidth);

        // II
        DrawContinuationLineByDiffTypes(LeftBottom(2));

        // III
        DrawLineFromRef(LeftBottom(3));

        // IV
        DrawParallelLine(LeftBottom(4));

        // V
        DrawParallelLines(LeftBottom(5), RightTop(5));

        // VI
        DrawDashedCurve();
    }

    /// <summary> Points of a Bézier curve, tessellated once; any curve of Godot is drawn by a line type this way. </summary>
    private Vector2[]? _curvePoints;

    private void DrawDashedCurve()
    {
        if (_curvePoints is null)
        {
            var curve = new Curve2D();
            // the control points lie inside the cell, so the curve does too
            curve.AddPoint(LeftBottom(6), @out: new Vector2(0, RowHeight / 2f));
            curve.AddPoint(RightTop(6), @in: new Vector2(0, -RowHeight / 2f));
            _curvePoints = curve.TessellateEvenLength(5, 4);
        }

        this.DrawPolyline(_curvePoints, LineColor, 1, DashDottedLine.Default, antialiased: true);
    }

    // reused for the points of each line, so that drawing allocates nothing
    private readonly List<Vector2> _linePoints = new(64);
    private readonly Vector2[] _line = new Vector2[2];

    private void DrawLineTypes(Vector2 origin, float ystep, float minLength, float maxLength)
    {
        _linePoints.Clear();
        DottedLine.AppendLine(
            _linePoints,
            origin,
            origin + (minLength + _value * (maxLength - minLength)) * Vector2.Right);
        DrawMultiline(CollectionsMarshal.AsSpan(_linePoints), LineColor, 1, true);

        _linePoints.Clear();
        DashedLine.AppendLine(
            _linePoints,
            origin + ystep * Vector2.Down,
            origin + ystep * Vector2.Down + (minLength + _value * (maxLength - minLength)) * Vector2.Right);
        DrawMultiline(CollectionsMarshal.AsSpan(_linePoints), LineColor, 1, true);

        _linePoints.Clear();
        DashDottedLine.AppendLine(
            _linePoints,
            origin + 2 * ystep * Vector2.Down,
            origin + 2 * ystep * Vector2.Down + (minLength + _value * (maxLength - minLength)) * Vector2.Right);
        DrawMultiline(CollectionsMarshal.AsSpan(_linePoints), LineColor, 1, true);
    }

    private Multiline _ml = new(
        (nameof(LineType.Solid), new SolidLine()),
        (nameof(LineType.Dotted), new DottedLine()),
        (nameof(LineType.Dashed), new DashedLine()));

    private DashDottedLine _ddLine = new(dashLength: 10, spaceLength: 4);

    private void DrawContinuationLineByDiffTypes(Vector2 origin)
    {
        var start = origin + 10 * Vector2.Right;

        var points = _ml
            .Clear()
            .SetPen("Solid")
            .AppendLine(start, start + Vector2.Right * 60)
            .SetPen(nameof(LineType.Dotted))
            .AppendLine(start + Vector2.Right * 60 + Vector2.Down * 60)
            .SetPen(2)
            .AppendLine(start + Vector2.Down * 60)
            .SetPen(_ddLine)
            .AppendLine(start)
            .AsSpan();

        DrawMultiline(points, LineColor, 1, true);
    }

    private void DrawLineFromRef(Vector2 origin)
    {
        var start = origin + Vector2.Right * 25;

        // create line directly by appender's static method
        DrawMultiline(SolidLine.AppendStraightLine(_line, 0, origin, start), Colors.LightBlue, 1, true);

        // a multiline reused by Clear and drawn as a span allocates nothing per frame
        _multiline.Clear();
        for (int i = 0; i < 8; i++)
            _multiline.AppendLineFromRef(origin, start, i * Pi / 2f / 7, 40);

        DrawMultiline(_multiline.AsSpan(), LineColor, 1, true);

        _multiline.Clear().AppendLine(origin + Vector2.Down * 50, origin + Vector2.Down * 50 + Vector2.Right * 25);
        for (int i = 0; i < 8; i++)
            _multiline.AppendLineFromRef((1 + i) * Pi / 12f, 15 - i);

        DrawMultiline(_multiline.AsSpan(), LineColor, 1, true);
    }

    private void DrawParallelLine(Vector2 start)
    {
        var end = start + new Vector2(70, 20);

        DrawMultiline(
            SolidLine.AppendStraightLine(_line, 0, start, end),
            LineColor.Lightened(0.3f), 1, true);

        // three lines of one color are one draw call
        DrawMultiline(
            _multiline.Clear()
            .AppendParallelLine(start, end, 10)
            .AppendParallelLine(start, end, 20, 10, -10)
            .AppendParallelLine(start, end, 30, -10, 10)
            .AsSpan(),
            LineColor, 1, true);
    }

    private static readonly float[] s_parallelDistances = { 0, 10, 20, 30, 20 };

    private void DrawParallelLines(Vector2 corner1, Vector2 corner2)
    {
        DrawMultiline(
            _multiline.Clear()
            .AppendParallelLines(
                corner1,
                corner1 + new Vector2(corner2.X - corner1.X, 0),
                (corner2.Y - corner1.Y) / 7f,
                8)
            .AppendParallelLines(
                corner1 + new Vector2(0, corner2.Y - corner1.Y),
                corner1,
                s_parallelDistances)
            .AsSpan(),
            LineColor, 1, true);
    }

    public void Interpolate(float value)
    {
        _value = value;
    }

    private void StartTween()
    {
        _tween = CreateTween().SetLoops();
        _tween.TweenMethod(new Callable(this, nameof(Interpolate)), 0f, 1f, 2f);
        _tween.TweenMethod(new Callable(this, nameof(Interpolate)), 1f, 0f, 2f);
    }
}