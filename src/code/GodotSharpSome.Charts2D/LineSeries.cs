using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Points joined by a line; a point that is not a number makes a gap in it. </summary>
public abstract class LineSeriesBase : Series
{
    /// <summary> Type of the line. </summary>
    public LineType LineType { get; set; } = LineType.Solid;

    /// <summary> Width of the line; zero draws only the points. </summary>
    public float LineWidth { get; set; } = 1;

    /// <summary> Radius of the points; zero draws only the line. </summary>
    public float PointRadius { get; set; }

    /// <summary> Point at the index, in the values of the axes. </summary>
    public abstract Vector2 this[int index] { get; }

    internal override (Vector2 Min, Vector2 Max) RangeOf(int index)
    {
        var point = this[index];

        return (point, point);
    }
}

/// <summary> Line series of points. </summary>
public class LineSeries : LineSeriesBase
{
    /// <summary> Points in the values of the axes. </summary>
    public IReadOnlyList<Vector2> Data { get; set; } = [];

    public override int Count => Data.Count;

    public override Vector2 this[int index] => Data[index];
}

/// <summary> Line series of any items. </summary>
/// <param name="x"> Gets the horizontal value; the index of the item when null. </param>
/// <param name="y"> Gets the vertical value. </param>
public class LineSeries<T>(Func<T, float>? x, Func<T, float> y) : LineSeriesBase
{
    /// <summary> Series of items one unit of the horizontal axis apart. </summary>
    public LineSeries(Func<T, float> y)
        : this(null, y)
    { }

    /// <summary> Items the points are taken from. </summary>
    public IReadOnlyList<T> Data { get; set; } = [];

    public override int Count => Data.Count;

    public override Vector2 this[int index]
    {
        get
        {
            var item = Data[index];

            return new Vector2(x?.Invoke(item) ?? index, y(item));
        }
    }
}
