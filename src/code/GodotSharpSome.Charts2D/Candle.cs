using System;

namespace GodotSharpSome.Charts2D;

/// <summary> Values in a period of time, such as prices. </summary>
public readonly record struct Candle
{
    /// <summary> The first value. </summary>
    public float Open { get; init; }

    /// <summary> The highest value. </summary>
    public float High { get; init; }

    /// <summary> The lowest value. </summary>
    public float Low { get; init; }

    /// <summary> The last value. </summary>
    public float Close { get; init; }

    /// <summary> Whether the last value is not lower than the first. </summary>
    public bool IsRising => Close >= Open;

    /// <summary> The candle after the next value. </summary>
    public Candle With(float value) =>
        this with { High = Math.Max(High, value), Low = Math.Min(Low, value), Close = value };
}
