using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Geometry of a coordinate system: the plot between the axes, their scales and ticks. </summary>
public sealed class CoordinateSystemLayout
{
    internal const float TickLength = 4;

    /// <summary> Length of the axes behind the plot, with the arrow heads. </summary>
    internal const float ArrowLength = 16;

    /// <summary> Space between texts, and between a text and a tick. </summary>
    internal const float TextGap = 3;

    private readonly List<double> _values = [];
    private readonly List<AxisTick> _xTicks = [];
    private readonly List<AxisTick> _yTicks = [];
    private readonly List<float> _xLines = [];
    private readonly List<float> _yLines = [];

    /// <summary> Area between the axes, where the values are drawn. </summary>
    public Rect2 Plot { get; private set; }

    /// <summary> Scale of the horizontal axis. </summary>
    public AxisScale X { get; private set; }

    /// <summary> Scale of the vertical axis, which points up. </summary>
    public AxisScale Y { get; private set; }

    /// <summary> Ticks of the horizontal axis, from left to right. </summary>
    public IReadOnlyList<AxisTick> XTicks => _xTicks;

    /// <summary> Ticks of the vertical axis, from bottom to top. </summary>
    public IReadOnlyList<AxisTick> YTicks => _yTicks;

    /// <summary> Lines across the plot at the ticks. </summary>
    public GridLayout Grid { get; } = new();

    /// <summary> Canvas position of a point given by its values. </summary>
    public Vector2 Map(Vector2 point) => new(X.Map(point.X), Y.Map(point.Y));

    /// <summary> Values at a canvas position, such as that of the mouse. </summary>
    public Vector2 Unmap(Vector2 position) => new(X.Unmap(position.X), Y.Unmap(position.Y));

    /// <summary> Fit the axes with their texts into the area. </summary>
    internal void Arrange(Rect2 area, CoordinateSystemOptions options, TextMeasure xText, TextMeasure yText)
    {
        var (xAxis, yAxis) = (options.XAxis, options.YAxis);

        // the height needs only the heights of the texts, the width then the texts of the vertical axis
        var top = area.Position.Y + ArrowLength + (yAxis.Title.Length > 0 ? yText.Height : 0);
        var bottom = Math.Max(top, area.End.Y - TickLength
            - (xAxis.MaxTickParts > 0 ? xText.Height : 0) - (xAxis.Title.Length > 0 ? xText.Height : 0));
        Y = new AxisScale(yAxis.Min, yAxis.Max, bottom, top);
        FillTicks(_yTicks, yAxis, Y, yText, isVertical: true);

        var left = area.Position.X + TickLength + TextGap + LongestText(_yTicks);
        var right = Math.Max(left, area.End.X - ArrowLength);
        ArrangeX();

        // the text of a tick at an end of the axis is centered on it, so half of it may reach out of the area
        var halfText = LongestText(_xTicks) / 2;
        var (textLeft, textRight) = (area.Position.X + halfText, area.End.X - halfText);
        if (textLeft > left || textRight < right)
        {
            left = Math.Max(left, textLeft);
            right = Math.Max(left, Math.Min(right, textRight));
            ArrangeX();
        }

        Plot = new Rect2(left, top, right - left, bottom - top);

        FillLines(_xLines, _xTicks);
        FillLines(_yLines, _yTicks);
        // the values go up, the lines of a grid down
        _yLines.Reverse();
        Grid.SetLines(Plot, CollectionsMarshal.AsSpan(_xLines), CollectionsMarshal.AsSpan(_yLines));

        void ArrangeX()
        {
            X = new AxisScale(xAxis.Min, xAxis.Max, left, right);
            FillTicks(_xTicks, xAxis, X, xText, isVertical: false);
        }
    }

    private void FillTicks(List<AxisTick> ticks, AxisOptions axis, AxisScale scale, TextMeasure text, bool isVertical)
    {
        ticks.Clear();
        if (!AxisScale.IsValid(axis.Min, axis.Max))
        {
            return;
        }

        // parts that have no room even for the gaps are not tried, so that a large maximum costs nothing
        var minLength = (isVertical ? text.Height : 0) + TextGap;
        var maxParts = (int)Math.Min(axis.MaxTickParts, Math.Ceiling((double)MathF.Abs(scale.End - scale.Start) / minLength));

        var previousStep = 0d;
        for (int parts = maxParts; parts > 0; parts--)
        {
            var step = AxisTicks.Step((double)axis.Max - axis.Min, parts);
            if (step == previousStep)
            {
                continue;
            }

            previousStep = step;
            AxisTicks.Fill(_values, axis.Min, axis.Max, step);
            ticks.Clear();
            foreach (var value in _values)
            {
                var label = AxisTicks.Format(value, step);
                ticks.Add(new AxisTick(scale.Map((float)value), label, text.Width(label)));
            }

            var textLength = isVertical ? text.Height : LongestText(ticks);
            if ((float)step * scale.UnitLength >= textLength + TextGap)
            {
                return;
            }
        }

        // not even two ticks have room for their texts
        ticks.Clear();
    }

    private static float LongestText(List<AxisTick> ticks)
    {
        var width = 0f;
        foreach (var tick in ticks)
            width = Math.Max(width, tick.TextWidth);

        return width;
    }

    private static void FillLines(List<float> lines, List<AxisTick> ticks)
    {
        lines.Clear();
        foreach (var tick in ticks)
            lines.Add(tick.Position);
    }
}
