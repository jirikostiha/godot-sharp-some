using Godot;

namespace GodotSharpSome.Charts2D.Examples;

internal static class CoordinateSystemOptionsExtension
{
    public static void SetColors(this CoordinateSystemOptions options, Color lineColor, Color textColor)
    {
        foreach (var axis in new[] { options.XAxis, options.YAxis })
            (axis.Line.Color, axis.Text.Color) = (lineColor, textColor);
    }
}
