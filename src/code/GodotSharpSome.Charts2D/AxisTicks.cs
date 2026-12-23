using System;
using System.Collections.Generic;
using System.Globalization;

namespace GodotSharpSome.Charts2D;

/// <summary> Round values to mark on an axis. </summary>
public static class AxisTicks
{
    /// <summary> Part of a step within which a value lies on a tick; it is wider than the rounding of a float range. </summary>
    private const double Tolerance = 1e-6;

    /// <summary> The smallest step of 1, 2 or 5 times a power of ten that divides the range into at most the given number of parts. </summary>
    public static double Step(double range, int maxParts)
    {
        if (!(range > 0) || !double.IsFinite(range))
        {
            throw new ArgumentOutOfRangeException(nameof(range), range, "The range must be positive and finite.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxParts);

        var raw = range / maxParts;
        var power = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        // the tolerance keeps a step that fits exactly
        var multiple = raw / power * (1 - Tolerance);

        return multiple <= 1 ? power : multiple <= 2 ? 2 * power : multiple <= 5 ? 5 * power : 10 * power;
    }

    /// <summary> Fill the list by the multiples of the step from the minimum to the maximum, both included. </summary>
    public static void Fill(List<double> ticks, double min, double max, double step)
    {
        if (!(step > 0) || !double.IsFinite(step))
        {
            throw new ArgumentOutOfRangeException(nameof(step), step, "The step must be positive and finite.");
        }

        if (!double.IsFinite(max - min))
        {
            throw new ArgumentOutOfRangeException(nameof(max), max, "The range must be finite.");
        }

        ticks.Clear();
        var last = FloorIndex(max, step);
        for (var i = CeilingIndex(min, step); i <= last; i++)
            ticks.Add(i == 0 ? 0 : i * step);
    }

    /// <summary> Text of a tick, with as many decimal places as its step needs. </summary>
    public static string Format(double value, double step)
    {
        var stepExponent = Exponent(step);
        var decimals = Math.Max(0, -(int)stepExponent);

        if (decimals <= 6 && Math.Abs(value) < 1e7)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture);
        }

        // digits from the first one of the value to that of the step; a double has no more than 15
        var digits = Math.Clamp(Exponent(Math.Abs(value)) - stepExponent, 0, 15);

        return value.ToString($"0.{new string('#', (int)digits)}E+0", CultureInfo.InvariantCulture);
    }

    /// <summary> Number of steps from zero to the last tick that is not over the value. </summary>
    internal static double FloorIndex(double value, double step) => Math.Floor(value / step + Tolerance);

    /// <summary> Number of steps from zero to the first tick that is not under the value. </summary>
    internal static double CeilingIndex(double value, double step) => Math.Ceiling(value / step - Tolerance);

    private static double Exponent(double value) => Math.Floor(Math.Log10(value) + 1e-9);
}
