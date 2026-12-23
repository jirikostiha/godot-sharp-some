using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary> Options of a stacked bond: tiles in straight columns and rows, with two alternating colors. </summary>
public record StackedBondOptions
{
    /// <summary> Number of the tiles along the first side. </summary>
    public int XCount { get; set; } = 4;

    /// <summary> Number of the tiles along the height. </summary>
    public int YCount { get; set; } = 1;

    /// <summary> Fill of the first tile and of every other one in both directions; none when null. </summary>
    public Color? OddColor { get; set; }

    /// <summary> Fill of the tiles between the odd ones; none when null. </summary>
    public Color? EvenColor { get; set; }
}
