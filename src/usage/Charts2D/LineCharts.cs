using System;
using System.Linq;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Charts2D.Examples;

public partial class LineCharts : ExampleNodeBase
{
    private static readonly Vector2 s_size = new(380, 230);

    private readonly float[] _samples = new float[200];
    private float _phase;
    private ChartVisualizer? _functions;
    private ChartVisualizer? _measurement;

    public override void _Ready()
    {
        base._Ready();

        _functions = new ChartVisualizer(this);
        _functions.Options.XAxis.Name = "x";
        _functions.Options.YAxis.Name = "y";
        _functions.Options.XAxis.GridLine = new() { Color = AreaColor, LineType = LineType.Dotted };
        _functions.Options.YAxis.GridLine = new() { Color = AreaColor, LineType = LineType.Dotted };
        // the index of the sample is on the horizontal axis
        _functions.Series.Add(new LineSeries<float>(x => MathF.Sin(x)) { Name = "sin", Color = Colors.SteelBlue, LineWidth = 2, Data = _samples });
        _functions.Series.Add(new LineSeries<float>(x => MathF.Cos(x)) { Name = "cos", Color = Colors.Orange, LineType = LineType.Dashed, Data = _samples });
        NextState(0);
        _functions.FitRanges();
        _functions.Arrange(new Rect2(LeftBottom(1), s_size));

        _measurement = new ChartVisualizer(this);
        _measurement.Options.XAxis.Name = "Time";
        _measurement.Options.XAxis.Units = "s";
        _measurement.Options.YAxis.Name = "Speed";
        _measurement.Options.YAxis.Units = "m/s";
        _measurement.Series.Add(new LineSeries
        {
            Color = Colors.IndianRed,
            PointRadius = 3,
            // a value not measured makes a gap
            Data = Enumerable.Range(0, 16).Select(i => new Vector2(i / 2f, i == 9 ? float.NaN : NextFloat(10, 20))).ToArray(),
        });
        _measurement.FitRanges();
        _measurement.Arrange(new Rect2(LeftBottom(5), s_size));
    }

    public override void _Draw()
    {
        DrawChart(_functions);
        DrawChart(_measurement);
    }

    protected override void NextState(double delta)
    {
        _phase += (float)delta;
        for (int i = 0; i < _samples.Length; i++)
            _samples[i] = _phase + i * 0.05f;
    }

    private void DrawChart(ChartVisualizer? chart)
    {
        if (chart is null)
        {
            return;
        }

        foreach (var axis in new[] { chart.Options.XAxis, chart.Options.YAxis })
            (axis.Line.Color, axis.Text.Color) = (LineColor, TextColor);

        chart.LegendText!.Color = TextColor;
        chart.Draw();
    }
}
