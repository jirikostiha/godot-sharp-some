using Godot;

namespace GodotSharpSome.Grids2D;

/// <summary> Colors of the cells of a row; the first cell is odd. </summary>
public record CellColorsVOptions
{
    /// <summary> Color of the first, third and each next odd cell. </summary>
    public Color OddCellColor { get; set; }

    /// <summary> Color of the second, fourth and each next even cell. </summary>
    public Color EvenCellColor { get; set; }
}
