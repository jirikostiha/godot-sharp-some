using System;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Graphs2D.Examples;

/// <summary> Control with a network of changing values, and only the lines of a network with changing layers. </summary>
public partial class NetworkControl : ExampleNodeBase
{
    private static readonly Vector2 s_size = new(330, 180);

    private readonly float[][] _values = [new float[4], new float[6], new float[3]];
    private readonly Network _network = new() { Color = Colors.Transparent, InputNodeColor = Colors.LightBlue, OutputNodeColor = Colors.LightGreen };
    private readonly float[][] _connected = [new float[3], new float[4], new float[2]];
    private readonly LayeredNetworkLayout _layout = new();
    private readonly Multiline _multiline = new();

    private float _time;

    public override void _Ready()
    {
        base._Ready();

        _network.Position = LeftBottom(1);
        _network.Size = s_size;
        _network.Layers = _values;
        AddChild(_network);

        NextState(0);
    }

    public override void _Draw()
    {
        var area = new Rect2(LeftBottom(1) + new Vector2(s_size.X + Margin, 0), s_size);
        if (_layout.Arrange(area, _connected, maxNodeRadius: 10))
        {
            _layout.AppendConnections(_multiline.Clear());
        }

        this.DrawMultiline(_multiline, LineColor);

        _network.ConnectionColor = AreaColor;
        foreach (var node in new[] { _network.InputNodeVOptions, _network.NodeVOptions, _network.OutputNodeVOptions })
            node.Outline.Color = LineColor;
    }

    protected override void NextState(double delta)
    {
        _time += (float)delta;
        Array.Resize(ref _connected[1], 4 + (int)(3 * Mathf.Sin(_time)));

        for (int layer = 0; layer < _values.Length; layer++)
        {
            for (int node = 0; node < _values[layer].Length; node++)
                _values[layer][node] = MathF.Round((1 + Mathf.Sin(_time + layer + node)) / 2, 1);
        }

        _network.QueueRedraw();
    }

    private partial class Network : LayeredNetwork<float>;
}
