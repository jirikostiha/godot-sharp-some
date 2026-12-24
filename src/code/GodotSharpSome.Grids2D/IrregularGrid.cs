using Godot;

namespace GodotSharpSome.Grids2D;

/// <summary> Control with a grid of columns and rows sized in proportion to their weights. </summary>
public partial class IrregularGrid : GridControl
{
    private float[] _columnWeights = [40, 60];
    private float[] _rowWeights = [30, 50];

    /// <summary> Weights of the columns; none makes a single column. Set the array again after a change of its items. </summary>
    [Export]
    public float[] ColumnWeights { get => _columnWeights; set { GridLayout.Total(value, nameof(value)); _columnWeights = value ?? []; InvalidateLayout(); } }

    /// <summary> Weights of the rows; none makes a single row. Set the array again after a change of its items. </summary>
    [Export]
    public float[] RowWeights { get => _rowWeights; set { GridLayout.Total(value, nameof(value)); _rowWeights = value ?? []; InvalidateLayout(); } }

    protected override void Arrange(GridLayout layout, Rect2 area, float overlap) =>
        layout.SetWeighted(area, _columnWeights, _rowWeights, overlap);
}
