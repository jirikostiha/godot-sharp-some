using System;
using Godot;

namespace GodotSharpSome.Grids2D;

/// <summary> Control with a grid of cells of the same size. </summary>
public partial class OrthogonalGrid : GridControl
{
    private int _columns = 4;
    private int _rows = 3;

    /// <summary> Number of columns, at least one. </summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")]
    public int Columns { get => _columns; set { _columns = Math.Max(value, 1); InvalidateLayout(); } }

    /// <summary> Number of rows, at least one. </summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")]
    public int Rows { get => _rows; set { _rows = Math.Max(value, 1); InvalidateLayout(); } }

    protected override void Arrange(GridLayout layout, Rect2 area, float overlap) =>
        layout.SetUniform(area, _columns, _rows, overlap);
}
