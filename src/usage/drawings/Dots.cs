using Godot;
using System;
using System.Linq;
using static Godot.Mathf;

namespace GodotSharpSome.Drawing2D.Examples;

public partial class Dots : ExampleNodeBase
{
    private float _time;

    private Multiline _multiline = new(30, new DottedLine());

    private float[] _sinSamplePointsX = Enumerable.Range(0, 150).Select(i => 2f * i).ToArray();

    private int[] _powerSamplePointsX = Enumerable.Range(-25, 51).ToArray();
    private int _powerPointCount;

    // buffers filled on each draw, so that drawing allocates nothing
    private readonly Vector2[] _powerPoints;
    private readonly Vector2[] _sinPoints;

    public Dots()
    {
        _powerPointCount = _powerSamplePointsX.Length;
        _powerPoints = new Vector2[_powerSamplePointsX.Length];
        _sinPoints = new Vector2[_sinSamplePointsX.Length];
    }

    protected override void NextState(double delta)
    {
        _time += 0.02f;

        _powerPointCount = _powerPointCount < _powerSamplePointsX.Length
            ? _powerPointCount + 1
            : 0;
    }

    public override void _Draw()
    {
        // I
        DrawPower(MiddleBottom(1));

        // II
        DrawSin(LeftMiddle(2));

        // VI
        for (int i = 1; i <= 8; i++)
            this.DrawDot(Middle(6) + new Vector2(5 * i, 0).Rotated(4 * _time / i), LineColor);
    }

    private void DrawPower(Vector2 origin)
    {
        for (int i = 0; i < _powerPointCount; i++)
        {
            var x = _powerSamplePointsX[i];
            _powerPoints[i] = origin + new Vector2(x, (x / 10f) * (x / 10f) * 10);
        }

        var points = _multiline
            .Clear()
            .AppendLine(origin + new Vector2(0, -4), origin + new Vector2(0, 70))
            .AppendLine(origin + new Vector2(-30, 0), origin + new Vector2(30, 0))
            .AppendDots(_powerPoints.AsSpan(0, _powerPointCount))
            .AsSpan();

        DrawMultiline(points, LineColor, 1, true);
    }

    private void DrawSin(Vector2 start)
    {
        for (int i = 0; i < _sinSamplePointsX.Length; i++)
        {
            var x = _sinSamplePointsX[i];
            _sinPoints[i] = start + new Vector2(x, 40 * Sin(_time + 0.1f * x));
        }

        this.DrawDots(_sinPoints, LineColor);
    }
}