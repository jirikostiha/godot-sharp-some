using Godot;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Charts2D.Examples;

/// <summary> Controls: a chart of passing samples and a coordinate system with moving ranges. </summary>
public partial class ChartControls : ExampleNodeBase
{
    private const int SampleCount = 60;

    private static readonly Vector2 s_size = new(330, 230);

    private readonly Vector2[] _samples = new Vector2[SampleCount];
    private readonly Chart _chart = new() { Color = Colors.Transparent, XName = "Time", XUnits = "s", YName = "Load", YMin = 0, YMax = 1 };
    private readonly CoordinateSystem _system = new() { Color = Colors.Transparent, XName = "x", YName = "y" };

    private float _time;

    public override void _Ready()
    {
        base._Ready();

        _chart.Position = LeftBottom(1);
        _chart.Size = s_size;
        _chart.Series.Add(new LineSeries { Color = Colors.SteelBlue, LineWidth = 2, Data = _samples });
        AddChild(_chart);

        _system.Position = LeftBottom(1) + new Vector2(s_size.X + Margin, 0);
        _system.Size = s_size;
        AddChild(_system);

        NextState(0);
    }

    public override void _Draw()
    {
        // the chart is a coordinate system too
        foreach (var system in new[] { _chart, _system })
        {
            foreach (var axis in new[] { system.Options.XAxis, system.Options.YAxis })
                (axis.Line.Color, axis.Text.Color) = (LineColor, TextColor);

            system.Refresh();
        }
    }

    protected override void NextState(double delta)
    {
        _time += (float)delta;

        for (int i = 0; i < _samples.Length; i++)
        {
            var time = _time + i * 0.1f;
            _samples[i] = new Vector2(time, 0.5f + 0.4f * Mathf.Sin(time) * Mathf.Cos(3 * time));
        }

        _chart.XMin = _samples[0].X;
        _chart.XMax = _samples[^1].X;

        _system.XMax = 10 + 5 * Mathf.Sin(_time);
        _system.YMax = 10 + 5 * Mathf.Cos(_time);
    }
}
