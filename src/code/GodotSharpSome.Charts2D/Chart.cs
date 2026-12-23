using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Control with series of data in a coordinate system. </summary>
public partial class Chart : CoordinateSystem
{
    public Chart()
    { }

    public Chart(CoordinateSystemOptions options)
        : base(options)
    { }

    /// <summary> Series in the order they are drawn; call <see cref="CoordinateSystem.Refresh"/> after a change of the list or of a name. </summary>
    /// <remarks> Changed data need only <see cref="CanvasItem.QueueRedraw"/>. </remarks>
    public IList<Series> Series => ChartVisualizer.Series;

    /// <summary> Text of the legend in the upper right corner of the plot; no legend when null. </summary>
    public TextVOptions? LegendText
    {
        get => ChartVisualizer.LegendText;
        set
        {
            ChartVisualizer.LegendText = value;
            Refresh();
        }
    }

    private ChartVisualizer ChartVisualizer => (ChartVisualizer)Visualizer;

    /// <summary> Set the ranges of the axes to whole ticks around all the data; with no data they stay. </summary>
    public void FitRanges()
    {
        if (ChartVisualizer.FitRanges())
        {
            Refresh();
        }
    }

    private protected override CoordinateSystemVisualizer CreateVisualizer(CoordinateSystemOptions? options) => new ChartVisualizer(this, options);
}
