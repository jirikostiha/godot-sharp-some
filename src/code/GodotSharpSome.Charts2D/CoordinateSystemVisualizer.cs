using System;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Draws a coordinate system on a canvas item: axes with ticks and names, and the lines across the plot. </summary>
/// <remarks> Arrange it when the area or the options change and draw as often as needed. </remarks>
public class CoordinateSystemVisualizer
{
    private const float ArrowHeadLength = 10;

    private static readonly LineVOptions s_noLine = new() { Color = Colors.Transparent };

    private readonly GridVisualizer _gridVisualizer;

    public CoordinateSystemVisualizer(CanvasItem canvas, CoordinateSystemOptions? options = null)
    {
        Canvas = canvas;
        Options = options ?? new CoordinateSystemOptions();
        _gridVisualizer = new GridVisualizer(canvas);
    }

    protected CanvasItem Canvas { get; }

    /// <summary> Buffer of lines of one color and width. </summary>
    protected Multiline Lines { get; } = Multiline.FourLineTypes();

    /// <summary> Options; call <see cref="Arrange"/> after a change of their values. </summary>
    public CoordinateSystemOptions Options
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary> Geometry, with the mapping of values to the canvas. </summary>
    public CoordinateSystemLayout Layout { get; } = new();

    /// <summary> Fit the axes with their texts into the area. </summary>
    public virtual void Arrange(Rect2 area) =>
        Layout.Arrange(area, Options, TextMeasure.Of(Options.XAxis.Text), TextMeasure.Of(Options.YAxis.Text));

    /// <summary> Draw the lines across the plot, then the axes. </summary>
    public virtual void Draw()
    {
        // a horizontal line marks a value of the vertical axis
        _gridVisualizer.VOptions.XLine = Options.YAxis.GridLine ?? s_noLine;
        _gridVisualizer.VOptions.YLine = Options.XAxis.GridLine ?? s_noLine;
        _gridVisualizer.DrawLines(Layout.Grid);

        DrawXAxis();
        DrawYAxis();
    }

    /// <summary> Draw the lines of the buffer and clear it. </summary>
    protected void Flush(Color color, float width)
    {
        if (Lines.Segments > 0)
        {
            Canvas.DrawMultiline(Lines, color, width);
        }

        Lines.Clear();
    }

    private void DrawXAxis()
    {
        var axis = Options.XAxis;
        var (start, end) = (new Vector2(Layout.Plot.Position.X, Layout.Plot.End.Y), Layout.Plot.End);
        end.X += CoordinateSystemLayout.ArrowLength;

        AppendAxisLine(start, end, axis.Line);
        foreach (var tick in Layout.XTicks)
            Lines.AppendLine(start with { X = tick.Position }, new Vector2(tick.Position, start.Y + CoordinateSystemLayout.TickLength));

        Flush(axis.Line.Color, axis.Line.Width);

        var (font, fontSize, color) = (axis.Text.FontOrFallback, axis.Text.FontSize, axis.Text.Color);
        var baseline = start.Y + CoordinateSystemLayout.TickLength + font.GetAscent(fontSize);
        foreach (var tick in Layout.XTicks)
            Canvas.DrawString(font, new Vector2(tick.Position - tick.TextWidth / 2, baseline), tick.Text, fontSize: fontSize, modulate: color);

        if (axis.Title.Length > 0)
        {
            var width = axis.Text.WidthOf(axis.Title);
            var y = axis.MaxTickParts > 0 ? baseline + axis.Text.LineHeight : baseline;
            Canvas.DrawString(font, new Vector2(end.X - width, y), axis.Title, fontSize: fontSize, modulate: color);
        }
    }

    private void DrawYAxis()
    {
        var axis = Options.YAxis;
        var (start, end) = (new Vector2(Layout.Plot.Position.X, Layout.Plot.End.Y), Layout.Plot.Position);
        end.Y -= CoordinateSystemLayout.ArrowLength;

        AppendAxisLine(start, end, axis.Line);
        foreach (var tick in Layout.YTicks)
            Lines.AppendLine(start with { Y = tick.Position }, new Vector2(start.X - CoordinateSystemLayout.TickLength, tick.Position));

        Flush(axis.Line.Color, axis.Line.Width);

        var (font, fontSize, color) = (axis.Text.FontOrFallback, axis.Text.FontSize, axis.Text.Color);
        var (ascent, descent) = (font.GetAscent(fontSize), font.GetDescent(fontSize));
        var right = start.X - CoordinateSystemLayout.TickLength - CoordinateSystemLayout.TextGap;
        foreach (var tick in Layout.YTicks)
        {
            Canvas.DrawString(font, new Vector2(right - tick.TextWidth, tick.Position + (ascent - descent) / 2), tick.Text,
                fontSize: fontSize, modulate: color);
        }

        if (axis.Title.Length > 0)
        {
            Canvas.DrawString(font, end - new Vector2(0, descent), axis.Title, fontSize: fontSize, modulate: color);
        }
    }

    private void AppendAxisLine(Vector2 start, Vector2 end, LineVOptions line) =>
        Lines.SetPen((int)line.LineType)
            .AppendLine(start, end)
            .SetPen((int)LineType.Solid)
            .AppendArrowHead(start.DirectionTo(end), end, ArrowHeadLength);
}
