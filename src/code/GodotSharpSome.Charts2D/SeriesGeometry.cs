using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Shapes of the series in the plot, cut at its border. </summary>
internal sealed class SeriesGeometry
{
    /// <summary> Points closer to the one before are left out; dense data then cost only what can be seen. </summary>
    private const float MinDistance = 0.5f;

    /// <summary> Overlap of the border by a point still inside; the mapping may round a value at the end of an axis over it. </summary>
    private const float BorderTolerance = 0.01f;

    /// <summary> Part of the line inside of the plot, appended at once, so that a pattern runs on across the points. </summary>
    private readonly List<Vector2> _run = [];

    /// <summary> Append the line of the series by the current pen. </summary>
    public void AppendLine(Multiline multiline, LineSeriesBase series, CoordinateSystemLayout layout)
    {
        _run.Clear();
        var plot = layout.Plot.Grow(BorderTolerance);
        Vector2? previous = null;
        var count = series.Count;
        for (int i = 0; i < count; i++)
        {
            var point = layout.Map(series[i]);
            if (!point.IsFinite())
            {
                Flush(multiline);
                previous = null;
                continue;
            }

            if (previous is { } start)
            {
                if (i < count - 1 && IsNear(start, point))
                {
                    continue;
                }

                AppendSide(multiline, start, point, plot);
            }

            previous = point;
        }

        Flush(multiline);
    }

    /// <summary> Append the positions of the points inside of the plot. </summary>
    public static void AppendPoints(List<Vector2> points, LineSeriesBase series, CoordinateSystemLayout layout)
    {
        var area = layout.Plot.Grow(BorderTolerance);
        var count = series.Count;
        for (int i = 0; i < count; i++)
        {
            var point = layout.Map(series[i]);
            if (Contains(area, point))
            {
                points.Add(point);
            }
        }
    }

    /// <summary> Append the lines of the candles by the current pen, and their bodies to fill. </summary>
    public static void AppendCandles(Multiline multiline, List<(Rect2 Body, bool IsRising)> bodies, CandleSeriesBase series, CoordinateSystemLayout layout)
    {
        var plot = layout.Plot.Grow(BorderTolerance);
        var halfWidth = series.BodyWidth * layout.X.UnitLength / 2;
        Span<Vector2> corners = stackalloc Vector2[4];
        var count = series.Count;
        for (int i = 0; i < count; i++)
        {
            var (x, candle) = series[i];
            var center = layout.X.Map(x);
            var left = Math.Max(center - halfWidth, plot.Position.X);
            var right = Math.Min(center + halfWidth, plot.End.X);
            var (high, low) = (layout.Y.Map(candle.High), layout.Y.Map(candle.Low));
            var top = layout.Y.Map(Math.Max(candle.Open, candle.Close));
            var bottom = layout.Y.Map(Math.Min(candle.Open, candle.Close));

            // the comparisons are false for a value that is not a number, too
            if (!(left <= right && low >= plot.Position.Y && high <= plot.End.Y && top <= bottom))
            {
                continue;
            }

            if (center >= plot.Position.X && center <= plot.End.X)
            {
                AppendWick(multiline, center, high, top, plot);
                AppendWick(multiline, center, bottom, low, plot);
            }

            if (bottom < plot.Position.Y || top > plot.End.Y)
            {
                continue;
            }

            top = Math.Max(top, plot.Position.Y);
            bottom = Math.Min(bottom, plot.End.Y);
            corners[0] = new Vector2(left, bottom);
            corners[1] = new Vector2(right, bottom);
            corners[2] = new Vector2(right, top);
            corners[3] = new Vector2(left, top);
            multiline.AppendPolyline(corners, closed: true);

            if (!series.IsCrossed)
            {
                bodies.Add((new Rect2(left, top, right - left, bottom - top), candle.IsRising));
            }
            else if (candle.IsRising)
            {
                multiline.AppendLine(corners[0], corners[2]);
            }
            else
            {
                multiline.AppendLine(corners[3], corners[1]);
            }
        }
    }

    private static void AppendWick(Multiline multiline, float x, float top, float bottom, Rect2 plot)
    {
        top = Math.Max(top, plot.Position.Y);
        bottom = Math.Min(bottom, plot.End.Y);
        if (top < bottom)
        {
            multiline.AppendLine(new Vector2(x, top), new Vector2(x, bottom));
        }
    }

    private void AppendSide(Multiline multiline, Vector2 start, Vector2 end, Rect2 plot)
    {
        var (from, to) = (start, end);
        if (!Clip(plot, ref from, ref to))
        {
            Flush(multiline);
            return;
        }

        if (from != start || _run.Count == 0)
        {
            Flush(multiline);
            _run.Add(from);
        }

        _run.Add(to);
        if (to != end)
        {
            Flush(multiline);
        }
    }

    private void Flush(Multiline multiline)
    {
        if (_run.Count > 1)
        {
            multiline.AppendPolyline(CollectionsMarshal.AsSpan(_run));
        }

        _run.Clear();
    }

    private static bool IsNear(Vector2 a, Vector2 b) =>
        MathF.Abs(a.X - b.X) < MinDistance && MathF.Abs(a.Y - b.Y) < MinDistance;

    private static bool Contains(Rect2 area, Vector2 point) =>
        point.X >= area.Position.X && point.X <= area.End.X && point.Y >= area.Position.Y && point.Y <= area.End.Y;

    /// <summary> Cut the line at the border of the area (Liang–Barsky). </summary>
    /// <returns> False when no part of the line is inside. </returns>
    internal static bool Clip(Rect2 area, ref Vector2 start, ref Vector2 end)
    {
        if (Contains(area, start) && Contains(area, end))
        {
            return true;
        }

        var (from, to) = (0f, 1f);
        var (origin, delta) = (start, end - start);
        if (!Cut(-delta.X, origin.X - area.Position.X, ref from, ref to)
            || !Cut(delta.X, area.End.X - origin.X, ref from, ref to)
            || !Cut(-delta.Y, origin.Y - area.Position.Y, ref from, ref to)
            || !Cut(delta.Y, area.End.Y - origin.Y, ref from, ref to))
        {
            return false;
        }

        // an end inside stays exactly as it was
        if (from > 0)
        {
            start = origin + delta * from;
        }

        if (to < 1)
        {
            end = origin + delta * to;
        }

        return true;

        static bool Cut(float direction, float distance, ref float from, ref float to)
        {
            if (direction == 0)
            {
                return distance >= 0;
            }

            var part = distance / direction;
            if (direction < 0)
            {
                from = Math.Max(from, part);
            }
            else
            {
                to = Math.Min(to, part);
            }

            return from <= to;
        }
    }
}
