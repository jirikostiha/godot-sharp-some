using Godot;
using static Godot.Mathf;

namespace GodotSharpSome.Drawing2D.Examples;

public partial class Arrows : ExampleNodeBase
{
    private double _time;
    private int _iteration;
    private float _headRadius = 15;
    // a head three times as long as wide, the drafting convention
    private float _arrowAngle = Atan(1f / 6f);

    /// <summary> One multiline reused for every drawing, so that a frame allocates no multiline and no point array. </summary>
    private readonly Multiline _multiline = new(16);

    protected override void NextState(double delta)
    {
        _time += delta;
        _iteration++;

        if (_iteration % 20 == 0)
        {
            _headRadius = NextFloat(4, 25);
            _arrowAngle = NextFloat(Pi * 0.04f, Pi * 0.25f);
        }
    }

    public override void _Draw()
    {
        DrawMultiline(
            _multiline.Clear().AppendArrow(LeftBottom(1), RightTop(1), _headRadius, _arrowAngle).AsSpan(),
            LineColor, 1, true);

        DrawMultiline(
            _multiline.Clear().AppendArrow(LeftBottom(2), Middle(2), _headRadius, Pi - _arrowAngle).AsSpan(),
            LineColor, 1, true);

        DrawMultiline(
            _multiline.Clear().AppendDoubleArrow(LeftBottom(3), RightTop(3), _headRadius, _arrowAngle).AsSpan(),
            LineColor, 1, true);

        DrawMultiline(
            _multiline.Clear().AppendArrowHead(Vector2.Right.Rotated((float)_time), Middle(4), _headRadius, _arrowAngle).AsSpan(),
            LineColor, 1, true);
    }
}
