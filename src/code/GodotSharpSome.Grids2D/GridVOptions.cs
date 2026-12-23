using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D;

/// <summary> Grid visualization options. </summary>
public record GridVOptions
{
    /// <summary> Horizontal lines; a transparent color draws none. </summary>
    public LineVOptions XLine { get; set; } = new();

    /// <summary> Vertical lines; a transparent color draws none. </summary>
    public LineVOptions YLine { get; set; } = new();

    /// <summary> Length by which the lines stick out of the cells. </summary>
    public float Overlap { get; set; }

    /// <summary> Cells of the first, third and each next odd row; not filled when null. </summary>
    public CellColorsVOptions? OddRows { get; set; }

    /// <summary> Cells of the second, fourth and each next even row; not filled when null. </summary>
    public CellColorsVOptions? EvenRows { get; set; }

    /// <summary> Rows of alternating colors. </summary>
    public static GridVOptions CreateRowPattern(Color oddColor, Color evenColor = default) =>
        Create(oddColor, oddColor, evenColor, evenColor);

    /// <summary> Columns of alternating colors. </summary>
    public static GridVOptions CreateColumnPattern(Color oddColor, Color evenColor = default) =>
        Create(oddColor, evenColor, oddColor, evenColor);

    /// <summary> Cells of alternating colors, as on a chessboard. </summary>
    public static GridVOptions CreateCheckPattern(Color oddColor, Color evenColor = default) =>
        Create(oddColor, evenColor, evenColor, oddColor);

    private static GridVOptions Create(Color oddRowOdd, Color oddRowEven, Color evenRowOdd, Color evenRowEven) =>
        new()
        {
            OddRows = new() { OddCellColor = oddRowOdd, EvenCellColor = oddRowEven },
            EvenRows = new() { OddCellColor = evenRowOdd, EvenCellColor = evenRowEven },
        };
}
