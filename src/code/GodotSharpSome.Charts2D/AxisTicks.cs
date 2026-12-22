using System.Globalization;

namespace GodotSharpSome.Charts2D;

/// <summary> Round values to mark on an axis. </summary>
public static class AxisTicks
{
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
        // the tolerance, wider than the rounding of a float range, keeps a step that fits exactly
        var multiple = raw / power * (1 - 1e-6);

        return multiple <= 1 ? power : multiple <= 2 ? 2 * power : multiple <= 5 ? 5 * power : 10 * power;
    }

    /// <summary> Fill the list by the multiples of the step from the minimum to the maximum, both included. </summary>
    public static void Fill(List<double> ticks, double min, double max, double step)
    {
        ticks.Clear();
        var last = Math.Floor(max / step + 1e-6);
        for (var i = Math.Ceiling(min / step - 1e-6); i <= last; i++)
            ticks.Add(i == 0 ? 0 : i * step);
    }

    /// <summary> Text of a tick, with as many decimal places as its step needs. </summary>
    public static string Format(double value, double step)
    {
        var decimals = Math.Max(0, -(int)Math.Floor(Math.Log10(step) + 1e-9));

        if (decimals <= 6 && Math.Abs(value) < 1e7)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture);
        }

        // digits from the first one of the value to that of the step; a double has no more than 15
        var digits = Math.Clamp(Math.Floor(Math.Log10(Math.Abs(value)) + 1e-9) - Math.Floor(Math.Log10(step) + 1e-9), 0, 15);

        return value.ToString($"0.{new string('#', (int)digits)}E+0", CultureInfo.InvariantCulture);
    }
}
