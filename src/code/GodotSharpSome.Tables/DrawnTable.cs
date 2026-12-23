using System.Collections.Generic;
using Godot;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Tables;

/// <summary> Control with a table of texts; its minimum size is that of the table. </summary>
public partial class DrawnTable : ColorRect
{
    private readonly TableVisualizer _visualizer;

    public DrawnTable()
        : this(new TableVOptions())
    { }

    public DrawnTable(TableVOptions voptions)
    {
        _visualizer = new TableVisualizer(this, voptions);
    }

    /// <summary> Visualization options; call <see cref="Refresh"/> after a change of their values. </summary>
    public TableVOptions VOptions
    {
        get => _visualizer.VOptions;
        set
        {
            _visualizer.VOptions = value;
            Refresh();
        }
    }

    /// <summary> Geometry of the table in the coordinates of the control; the header is its first row. </summary>
    public GridLayout Layout => _visualizer.Layout;

    /// <inheritdoc cref="TableVisualizer.SetRows(IReadOnlyList{string[]}, IReadOnlyList{string})"/>
    public void SetRows(IReadOnlyList<string?[]> rows, IReadOnlyList<string?>? header = null)
    {
        _visualizer.SetRows(rows, header);
        UpdateSize();
    }

    /// <inheritdoc cref="TableVisualizer.SetItems{T}(IReadOnlyList{T}, IReadOnlyList{TableColumn{T}})"/>
    public void SetItems<T>(IReadOnlyList<T> items, IReadOnlyList<TableColumn<T>> columns)
    {
        _visualizer.SetItems(items, columns);
        UpdateSize();
    }

    /// <summary> Measure and draw the table again. </summary>
    public void Refresh()
    {
        _visualizer.Measure();
        UpdateSize();
    }

    public override Vector2 _GetMinimumSize() => _visualizer.Size;

    public override void _Draw() => _visualizer.Draw();

    private void UpdateSize()
    {
        UpdateMinimumSize();
        QueueRedraw();
    }
}
