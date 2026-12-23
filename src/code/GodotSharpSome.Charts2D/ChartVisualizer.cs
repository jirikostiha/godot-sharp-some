using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Tables;

namespace GodotSharpSome.Charts2D;

/// <summary> Draws series of data in a coordinate system on a canvas item. </summary>
/// <remarks>
/// Arrange it when the area, the options or the names of the series change. Changed data need only a new draw.
/// </remarks>
public class ChartVisualizer : CoordinateSystemVisualizer
{
    private const float LegendMargin = 6;
    private const float SwatchWidth = 28;

    private static readonly TableColumn<Series>[] s_legendColumns = [new(null, _ => null), new(null, series => series.Name)];

    private readonly SeriesGeometry _geometry = new();
    private readonly List<Vector2> _points = [];
    private readonly List<(Rect2 Body, bool IsRising)> _bodies = [];
    private readonly List<Series> _named = [];
    private readonly TableVisualizer _legend;

    public ChartVisualizer(CanvasItem canvas, CoordinateSystemOptions? options = null)
        : base(canvas, options)
    {
        _legend = new TableVisualizer(canvas, new()
        {
            Grid = new() { XLine = new() { Color = Colors.Transparent }, YLine = new() { Color = Colors.Transparent } },
            TextMargin = 2,
            Columns = [new() { MinWidth = SwatchWidth }],
        });
    }

    /// <summary> Series in the order they are drawn. </summary>
    public IList<Series> Series { get; } = new List<Series>();

    /// <summary> Text of the legend in the upper right corner of the plot; no legend when null. </summary>
    public TextVOptions? LegendText { get; set; } = new() { FontSize = 12 };

    /// <summary> Fit the axes, their texts and the legend into the area. </summary>
    public override void Arrange(Rect2 area)
    {
        base.Arrange(area);

        _named.Clear();
        if (LegendText is not null)
        {
            _legend.VOptions.BodyText = LegendText;
            foreach (var series in Series)
            {
                if (!string.IsNullOrEmpty(series.Name))
                {
                    _named.Add(series);
                }
            }
        }

        _legend.SetItems(_named, s_legendColumns);
        _legend.Position = new Vector2(Layout.Plot.End.X - _legend.Size.X - LegendMargin, Layout.Plot.Position.Y + LegendMargin);
    }

    /// <summary> Set the ranges of the axes to whole ticks around all the data; arrange the chart then. </summary>
    /// <returns> False when there are no data; the ranges then stay. </returns>
    public bool FitRanges()
    {
        if (!TryGetRange(Series, out var min, out var max))
        {
            return false;
        }

        SetRange(Options.XAxis, min.X, max.X);
        SetRange(Options.YAxis, min.Y, max.Y);

        return true;
    }

    /// <summary> Draw the coordinate system, the series and the legend. </summary>
    public override void Draw()
    {
        base.Draw();

        foreach (var series in Series)
        {
            switch (series)
            {
                case LineSeriesBase line:
                    DrawLine(line);
                    break;

                case CandleSeriesBase candles:
                    DrawCandles(candles);
                    break;
            }
        }

        DrawLegend();
    }

    internal static bool TryGetRange(IEnumerable<Series> allSeries, out Vector2 min, out Vector2 max)
    {
        (min, max) = (Vector2.Inf, -Vector2.Inf);
        foreach (var series in allSeries)
        {
            for (int i = 0; i < series.Count; i++)
            {
                var (low, high) = series.RangeOf(i);
                if (low.IsFinite() && high.IsFinite())
                {
                    (min, max) = (min.Min(low), max.Max(high));
                }
            }
        }

        return min.IsFinite();
    }

    /// <summary> Set the range of the axis, widened to whole ticks. </summary>
    internal static void SetRange(AxisOptions axis, float min, float max)
    {
        if (min == max)
        {
            var margin = Math.Max(0.5f, MathF.Abs(min) * 0.01f);
            (min, max) = (min - margin, max + margin);
        }

        var step = AxisTicks.Step((double)max - min, Math.Max(axis.MaxTickParts, 1));
        axis.Min = (float)(AxisTicks.FloorIndex(min, step) * step);
        axis.Max = (float)(AxisTicks.CeilingIndex(max, step) * step);
    }

    private void DrawLine(LineSeriesBase series)
    {
        if (series.LineWidth > 0)
        {
            Lines.SetPen((int)series.LineType);
            _geometry.AppendLine(Lines, series, Layout);
            Flush(series.Color, series.LineWidth);
        }

        if (series.PointRadius > 0)
        {
            _points.Clear();
            SeriesGeometry.AppendPoints(_points, series, Layout);
            foreach (var point in _points)
                Canvas.DrawCircleRegion(point, series.PointRadius, series.Color);
        }
    }

    private void DrawCandles(CandleSeriesBase series)
    {
        _bodies.Clear();
        SeriesGeometry.AppendCandles(Lines.SetPen((int)LineType.Solid), _bodies, series, Layout);

        foreach (var (body, isRising) in _bodies)
            Canvas.DrawRect(body, isRising ? series.RisingColor : series.FallingColor);

        Flush(series.Color, 1);
    }

    private void DrawLegend()
    {
        _legend.Draw();
        for (int row = 0; row < _named.Count; row++)
        {
            var cell = _legend.Layout.Cell(0, row);
            var middle = new Vector2(cell.Position.X, cell.GetCenter().Y);
            Lines.SetPen((int)(_named[row] is LineSeriesBase line ? line.LineType : LineType.Solid))
                .AppendLine(middle, middle + new Vector2(cell.Size.X - 4, 0));
            Flush(_named[row].Color, 2);
        }
    }
}
