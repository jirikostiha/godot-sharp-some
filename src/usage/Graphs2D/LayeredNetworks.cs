using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Graphs2D.Examples;

public partial class LayeredNetworks : ExampleNodeBase
{
    private readonly (int Column, Vector2 Size, float[][] Layers, LayeredNetworkVisualizer Visualizer)[] _networks;

    public LayeredNetworks()
    {
        _networks =
        [
            Create(column: 1, new Vector2(80, 180), 1),
            Create(column: 2, new Vector2(80, 180), 2, 1),
            Create(column: 3, new Vector2(80, 180), 1, 2),
            Create(column: 4, new Vector2(380, 180), 10, 6, 5, 8),
        ];
    }

    public override void _Draw()
    {
        foreach (var (column, size, layers, visualizer) in _networks)
        {
            visualizer.Area = new Rect2(LeftBottom(column), size);
            visualizer.ConnectionVOptions.Color = AreaColor;
            foreach (var node in (IEnumerable<NodeVOptions>)[visualizer.InputNodeVOptions, visualizer.NodeVOptions, visualizer.OutputNodeVOptions])
                node.Outline.Color = LineColor;

            visualizer.Draw(layers);
        }
    }

    protected override void NextState(double delta)
    {
        foreach (var (_, _, layers, _) in _networks)
        {
            foreach (var layer in layers)
            {
                for (int i = 0; i < layer.Length; i++)
                    layer[i] = MathF.Round(Mathf.Clamp(layer[i] + NextFloat(-0.1f, 0.1f), 0, 1), 1);
            }
        }
    }

    private (int, Vector2, float[][], LayeredNetworkVisualizer) Create(int column, Vector2 size, params int[] layerSizes)
    {
        var layers = new float[layerSizes.Length][];
        for (int i = 0; i < layers.Length; i++)
        {
            layers[i] = new float[layerSizes[i]];
            for (int node = 0; node < layers[i].Length; node++)
                layers[i][node] = MathF.Round(NextUin(), 1);
        }

        var visualizer = new LayeredNetworkVisualizer(this);
        visualizer.InputNodeVOptions.FillColor = Colors.LightBlue;
        visualizer.OutputNodeVOptions.FillColor = Colors.LightGreen;
        visualizer.InputNodeVOptions.Text.FontSize = visualizer.NodeVOptions.Text.FontSize = visualizer.OutputNodeVOptions.Text.FontSize = 10;

        return (column, size, layers, visualizer);
    }
}
