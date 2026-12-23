using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Graphs2D;

/// <summary> Geometry of a network of layers from top to bottom, each node connected with all the nodes of the next layer. </summary>
public sealed class LayeredNetworkLayout
{
    private readonly List<int> _layerSizes = [];
    private float _maxNodeRadius;
    private int _largestLayer;

    /// <summary> Area of the network. </summary>
    public Rect2 Area { get; private set; }

    /// <summary> Radius of the nodes. </summary>
    public float NodeRadius { get; private set; }

    /// <summary> Number of the layers. </summary>
    public int Layers => _layerSizes.Count;

    /// <summary> Lay out the layers in the area. </summary>
    /// <param name="area"> Area of the network. </param>
    /// <param name="layers"> Nodes of the layers, from the input to the output. </param>
    /// <param name="maxNodeRadius"> The largest radius of a node; it is smaller where the nodes would not fit. </param>
    /// <returns> False when nothing has changed. </returns>
    public bool Arrange<TNode>(Rect2 area, IReadOnlyList<TNode[]> layers, float maxNodeRadius)
    {
        if (area == Area && maxNodeRadius == _maxNodeRadius && HasSizesOf(layers))
        {
            return false;
        }

        (Area, _maxNodeRadius, _largestLayer) = (area, maxNodeRadius, 0);
        _layerSizes.Clear();
        for (int layer = 0; layer < layers.Count; layer++)
        {
            _layerSizes.Add(layers[layer].Length);
            _largestLayer = Math.Max(_largestLayer, layers[layer].Length);
        }

        // the space between two nodes is at least as wide as a node
        NodeRadius = _largestLayer == 0
            ? 0
            : Math.Min(maxNodeRadius, Math.Min(area.Size.X / (2 * _largestLayer - 1), area.Size.Y / (2 * Layers - 1)) / 2);

        return true;
    }

    /// <summary> Center of a node. </summary>
    public Vector2 NodeCenter(int layer, int node)
    {
        var size = _layerSizes[layer];
        // the largest layer reaches the sides, the nodes of the others are in the middle of equal parts
        var x = size == _largestLayer
            ? Spread(node, size, Area.Position.X, Area.Size.X)
            : Area.Position.X + Area.Size.X / size * (node + 0.5f);

        return new Vector2(x, Spread(layer, Layers, Area.Position.Y, Area.Size.Y));
    }

    /// <summary> Append the lines between the nodes by the current pen. </summary>
    public Multiline AppendConnections(Multiline multiline)
    {
        var offset = new Vector2(0, NodeRadius);
        for (int layer = 1; layer < Layers; layer++)
        {
            for (int node = 0; node < _layerSizes[layer]; node++)
            {
                var input = NodeCenter(layer, node) - offset;
                for (int source = 0; source < _layerSizes[layer - 1]; source++)
                    multiline.AppendLine(NodeCenter(layer - 1, source) + offset, input);
            }
        }

        return multiline;
    }

    private float Spread(int index, int count, float start, float length) => count == 1
        ? start + length / 2
        : start + NodeRadius + (length - 2 * NodeRadius) / (count - 1) * index;

    private bool HasSizesOf<TNode>(IReadOnlyList<TNode[]> layers)
    {
        if (layers.Count != Layers)
        {
            return false;
        }

        for (int layer = 0; layer < Layers; layer++)
        {
            if (layers[layer].Length != _layerSizes[layer])
            {
                return false;
            }
        }

        return true;
    }
}
