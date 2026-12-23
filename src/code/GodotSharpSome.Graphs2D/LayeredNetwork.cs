using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Graphs2D;

/// <summary> Control with a layered network. </summary>
/// <typeparam name="TNode"> Type of the nodes; their text is written in them. </typeparam>
public partial class LayeredNetwork<TNode> : ColorRect
{
    private readonly LayeredNetworkVisualizer _visualizer;
    private IReadOnlyList<TNode[]> _layers = [];

    public LayeredNetwork()
    {
        _visualizer = new LayeredNetworkVisualizer(this);
    }

    /// <summary> Nodes of the layers, from the input to the output; call <see cref="CanvasItem.QueueRedraw"/> after a change of their values. </summary>
    public IReadOnlyList<TNode[]> Layers { get => _layers; set { _layers = value; QueueRedraw(); } }

    /// <inheritdoc cref="LayeredNetworkVisualizer.ConnectionVOptions"/>
    public LineVOptions ConnectionVOptions { get => _visualizer.ConnectionVOptions; set { _visualizer.ConnectionVOptions = value; QueueRedraw(); } }

    /// <inheritdoc cref="LayeredNetworkVisualizer.InputNodeVOptions"/>
    public NodeVOptions InputNodeVOptions { get => _visualizer.InputNodeVOptions; set { _visualizer.InputNodeVOptions = value; QueueRedraw(); } }

    /// <inheritdoc cref="LayeredNetworkVisualizer.NodeVOptions"/>
    public NodeVOptions NodeVOptions { get => _visualizer.NodeVOptions; set { _visualizer.NodeVOptions = value; QueueRedraw(); } }

    /// <inheritdoc cref="LayeredNetworkVisualizer.OutputNodeVOptions"/>
    public NodeVOptions OutputNodeVOptions { get => _visualizer.OutputNodeVOptions; set { _visualizer.OutputNodeVOptions = value; QueueRedraw(); } }

    [Export] public float MaxNodeRadius { get => _visualizer.MaxNodeRadius; set { _visualizer.MaxNodeRadius = value; QueueRedraw(); } }
    [Export] public Color InputNodeColor { get => InputNodeVOptions.FillColor; set { InputNodeVOptions.FillColor = value; QueueRedraw(); } }
    [Export] public Color NodeColor { get => NodeVOptions.FillColor; set { NodeVOptions.FillColor = value; QueueRedraw(); } }
    [Export] public Color OutputNodeColor { get => OutputNodeVOptions.FillColor; set { OutputNodeVOptions.FillColor = value; QueueRedraw(); } }
    [Export] public LineType ConnectionLine { get => ConnectionVOptions.LineType; set { ConnectionVOptions.LineType = value; QueueRedraw(); } }
    [Export] public Color ConnectionColor { get => ConnectionVOptions.Color; set { ConnectionVOptions.Color = value; QueueRedraw(); } }
    [Export] public float ConnectionWidth { get => ConnectionVOptions.Width; set { ConnectionVOptions.Width = value; QueueRedraw(); } }

    public override void _Draw()
    {
        _visualizer.Area = new Rect2(Vector2.Zero, Size);
        _visualizer.Draw(_layers);
    }
}
