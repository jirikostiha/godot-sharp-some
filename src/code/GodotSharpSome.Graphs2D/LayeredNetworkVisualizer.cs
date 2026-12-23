using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Graphs2D;

/// <summary> Draws a layered network, such as a neural one, on a canvas item. </summary>
/// <remarks> The geometry is kept while the area and the sizes of the layers stay; changed values need only a new draw. </remarks>
public class LayeredNetworkVisualizer
{
    private readonly Multiline _connections = Multiline.FourLineTypes();
    private LineType _connectionType;

    public LayeredNetworkVisualizer(CanvasItem canvas)
    {
        Canvas = canvas;
    }

    protected CanvasItem Canvas { get; }

    /// <summary> Area of the network. </summary>
    public Rect2 Area { get; set; }

    /// <summary> The largest radius of a node. </summary>
    public float MaxNodeRadius { get; set; } = 25;

    /// <summary> Lines between the nodes. </summary>
    public LineVOptions ConnectionVOptions { get; set; } = new();

    /// <summary> Nodes of the first layer. </summary>
    public NodeVOptions InputNodeVOptions { get; set; } = new();

    /// <summary> Nodes of the layers between the first and the last one. </summary>
    public NodeVOptions NodeVOptions { get; set; } = new();

    /// <summary> Nodes of the last layer. </summary>
    public NodeVOptions OutputNodeVOptions { get; set; } = new();

    /// <summary> Geometry of the network drawn last. </summary>
    public LayeredNetworkLayout Layout { get; } = new();

    /// <summary> Draw the network. </summary>
    /// <param name="layers"> Nodes of the layers, from the input to the output; the text of a node is its value. </param>
    public void Draw<TNode>(IReadOnlyList<TNode[]> layers)
    {
        if (Layout.Arrange(Area, layers, MaxNodeRadius) || _connectionType != ConnectionVOptions.LineType)
        {
            _connectionType = ConnectionVOptions.LineType;
            Layout.AppendConnections(_connections.Clear().SetPen((int)_connectionType));
        }

        if (_connections.Segments > 0)
        {
            Canvas.DrawMultiline(_connections, ConnectionVOptions.Color, ConnectionVOptions.Width);
        }

        for (int layer = 0; layer < layers.Count; layer++)
        {
            var voptions = layer == 0 ? InputNodeVOptions : layer == layers.Count - 1 ? OutputNodeVOptions : NodeVOptions;
            for (int node = 0; node < layers[layer].Length; node++)
                DrawNode(Layout.NodeCenter(layer, node), layers[layer][node]?.ToString(), voptions);
        }
    }

    private void DrawNode(Vector2 center, string? text, NodeVOptions voptions)
    {
        Canvas.DrawCircle(center, Layout.NodeRadius, voptions.Outline.Color, voptions.FillColor, voptions.Outline.Width);
        if (!string.IsNullOrEmpty(text))
        {
            Canvas.DrawString(voptions.Text.FontOrFallback, center, text, 0,
                HorizontalAlignment.Center, VerticalAlignment.Center, voptions.Text.FontSize, voptions.Text.Color);
        }
    }
}
