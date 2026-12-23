using System;
using System.Collections.Generic;
using Godot;

namespace GodotSharpSome.Charts2D;

/// <summary> Candlesticks. </summary>
public abstract class CandleSeriesBase : Series
{
    /// <summary> Fill of the rising candles. </summary>
    public Color RisingColor { get; set; } = Colors.SeaGreen;

    /// <summary> Fill of the falling candles. </summary>
    public Color FallingColor { get; set; } = Colors.IndianRed;

    /// <summary> Cross the body by a line in the direction of the values instead of the fill, to tell the candles apart in one color. </summary>
    public bool IsCrossed { get; set; }

    /// <summary> Width of the body in the values of the horizontal axis. </summary>
    public float BodyWidth { get; set; } = 0.6f;

    /// <summary> Candle at the index with its horizontal value. </summary>
    public abstract (float X, Candle Candle) this[int index] { get; }

    internal override (Vector2 Min, Vector2 Max) RangeOf(int index)
    {
        var (x, candle) = this[index];

        return (new Vector2(x - BodyWidth / 2, candle.Low), new Vector2(x + BodyWidth / 2, candle.High));
    }
}

/// <summary> Candlesticks one unit of the horizontal axis apart. </summary>
public class CandleSeries : CandleSeriesBase
{
    /// <summary> Candles from the first one, at zero. </summary>
    public IReadOnlyList<Candle> Data { get; set; } = [];

    public override int Count => Data.Count;

    public override (float X, Candle Candle) this[int index] => (index, Data[index]);
}

/// <summary> Candlesticks of any items. </summary>
/// <param name="x"> Gets the horizontal value; the index of the item when null. </param>
/// <param name="candle"> Gets the candle. </param>
public class CandleSeries<T>(Func<T, float>? x, Func<T, Candle> candle) : CandleSeriesBase
{
    /// <summary> Series of items one unit of the horizontal axis apart. </summary>
    public CandleSeries(Func<T, Candle> candle)
        : this(null, candle)
    { }

    /// <summary> Items the candles are taken from. </summary>
    public IReadOnlyList<T> Data { get; set; } = [];

    public override int Count => Data.Count;

    public override (float X, Candle Candle) this[int index]
    {
        get
        {
            var item = Data[index];

            return (x?.Invoke(item) ?? index, candle(item));
        }
    }
}
