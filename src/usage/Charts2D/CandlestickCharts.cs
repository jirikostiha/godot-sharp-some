using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.Charts2D.Examples;

public partial class CandlestickCharts : ExampleNodeBase
{
    private const int CandleCount = 20;
    private const int ValuesPerCandle = 10;

    private static readonly Vector2 s_size = new(380, 230);

    private readonly List<Candle> _candles = [];
    private int _iteration;
    private ChartVisualizer? _filled;
    private ChartVisualizer? _crossed;

    public override void _Ready()
    {
        base._Ready();

        for (int i = 0; i < CandleCount * ValuesPerCandle; i++)
            NextState(0);

        _filled = CreateChart(column: 1, isCrossed: false);
        _crossed = CreateChart(column: 5, isCrossed: true);
    }

    public override void _Draw()
    {
        DrawChart(_filled);
        DrawChart(_crossed);
    }

    protected override void NextState(double delta)
    {
        var last = _candles.Count > 0 ? _candles[^1].Close : 0.5f;
        if (_iteration++ % ValuesPerCandle == 0)
        {
            if (_candles.Count == CandleCount)
            {
                _candles.RemoveAt(0);
            }

            _candles.Add(new Candle { Open = last, High = last, Low = last, Close = last });
        }

        _candles[^1] = _candles[^1].With(Mathf.Clamp(last + NextFloat(-0.05f, 0.05f), 0, 1));
    }

    private ChartVisualizer CreateChart(int column, bool isCrossed)
    {
        var chart = new ChartVisualizer(this);
        chart.Series.Add(new CandleSeries { Data = _candles, IsCrossed = isCrossed });
        chart.Options.YAxis.Name = "Price";
        chart.Options.XAxis.Min = -1;
        chart.Options.XAxis.Max = CandleCount;
        chart.Arrange(new Rect2(LeftBottom(column), s_size));

        return chart;
    }

    private void DrawChart(ChartVisualizer? chart)
    {
        if (chart is null)
        {
            return;
        }

        foreach (var axis in new[] { chart.Options.XAxis, chart.Options.YAxis })
            (axis.Line.Color, axis.Text.Color) = (LineColor, TextColor);

        chart.Series[0].Color = LineColor;
        chart.Draw();
    }
}
