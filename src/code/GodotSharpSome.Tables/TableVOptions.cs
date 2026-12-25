using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Tables;

/// <summary> Table visualization options. </summary>
public record TableVOptions
{
    /// <summary> Lines and cells of the table; the header is its first row. </summary>
    public GridVOptions Grid { get; set; } = new();

    /// <summary> Line under the header; drawn as the other lines when null. </summary>
    public LineVOptions? HeaderLine { get; set; }

    /// <summary> Fill of the header; transparent leaves the color of the grid cells. </summary>
    public Color HeaderColor { get; set; }

    /// <summary> Text of the header. </summary>
    public TextVOptions HeaderText { get; set; } = new();

    /// <summary> Text of the body. </summary>
    public TextVOptions BodyText { get; set; } = new();

    /// <summary> Space between the text and the border of its cell; finite and not negative. </summary>
    public float TextMargin { get; set => field = EnsureSize(value); } = 4;

    /// <summary> Columns from the first one; a column with no options has its text on the left. </summary>
    public IList<TableColumnVOptions> Columns { get; set; } = [];

    // rejected here, as a table with a wrong size could be neither laid out nor drawn
    internal static float EnsureSize(float value) => value >= 0 && float.IsFinite(value) ? value
        : throw new ArgumentOutOfRangeException(nameof(value), value, "The size must be finite and not negative.");
}

/// <summary> Table column visualization options. </summary>
public record TableColumnVOptions
{
    /// <summary> Alignment of the text. </summary>
    public HorizontalAlignment Alignment { get; set; }

    /// <summary> Width the column has even if its text is shorter; finite and not negative. </summary>
    public float MinWidth { get; set => field = TableVOptions.EnsureSize(value); }
}
