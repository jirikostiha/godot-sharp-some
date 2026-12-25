using System;

namespace GodotSharpSome.Charts2D;

/// <summary> Maps the values of an axis to canvas coordinates and back. </summary>
public readonly record struct AxisScale
{
    private readonly float _factor;

    /// <param name="min"> Value at the start of the axis. </param>
    /// <param name="max"> Value at the end of the axis. </param>
    /// <param name="start"> Canvas coordinate of the start. </param>
    /// <param name="end"> Canvas coordinate of the end; lower than the start on an axis pointing up. </param>
    public AxisScale(float min, float max, float start, float end)
    {
        (Min, Max, Start, End) = (min, max, start, end);
        // a range too narrow for the length overflows the factor, and the axis then has no scale
        var factor = (end - start) / (max - min);
        _factor = IsValid(min, max) && float.IsFinite(factor) ? factor : 0;
    }

    /// <summary> Value at the start of the axis. </summary>
    public float Min { get; }

    /// <summary> Value at the end of the axis. </summary>
    public float Max { get; }

    /// <summary> Canvas coordinate of the start. </summary>
    public float Start { get; }

    /// <summary> Canvas coordinate of the end. </summary>
    public float End { get; }

    /// <summary> Canvas length of one unit of the axis; zero when the range is empty or too narrow. </summary>
    public float UnitLength => MathF.Abs(_factor);

    /// <summary> Canvas coordinate of the value. </summary>
    public float Map(float value) => Start + (value - Min) * _factor;

    /// <summary> Value at the canvas coordinate. </summary>
    public float Unmap(float coordinate) => _factor == 0 ? Min : Min + (coordinate - Start) / _factor;

    internal static bool IsValid(float min, float max) => max > min && float.IsFinite(max - min);
}
