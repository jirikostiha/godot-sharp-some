using Godot;
using static Godot.Mathf;

namespace GodotSharpSome.Drawing2D.Examples;

/// <summary> Shapes drawn by the pens of one multiline. </summary>
public partial class Shapes : ExampleNodeBase
{
    private readonly Multiline _multiline = Multiline.FourLineTypes();
    private readonly Multiline _cross = new();
    private readonly Vector2[] _wave = new Vector2[20];
    private readonly float[] _distances = new float[6];

    private float _time;

    protected override void NextState(double delta) => _time += (float)delta;

    public override void _Draw()
    {
        // 0 to 1 and back
        var phase = (1 + Sin(_time)) / 2;
        _multiline.Clear();

        // I
        _multiline
            .SetPen(nameof(LineType.Solid)).AppendCircle(Middle(1), 20 + 20 * phase)
            .SetPen(nameof(LineType.Dashed)).AppendArc(Middle(1), 15, _time, _time + Pi * (0.5f + phase));

        // II
        _multiline
            .SetPen(nameof(LineType.Solid)).AppendEllipse(Middle(2), 40, 10 + 20 * phase, _time)
            .SetPen(nameof(LineType.Dashed)).AppendEllipticArc(Middle(2), 25, 5 + 10 * phase, _time, 0, Pi * (0.5f + phase));

        // III
        _multiline
            .SetPen(nameof(LineType.DashDotted)).AppendRectangle(Middle(3), 15 + 15 * phase, 15, _time);

        // IV
        _multiline
            .SetPen(nameof(LineType.Dashed)).AppendRegularConvexPolygon(Middle(4), 40, 3 + (int)(5 * phase), _time)
            .Append(_cross.Clear().AppendCross(Middle(4), 5 + 5 * phase));

        // V
        for (int i = 0; i < _wave.Length; i++)
        {
            var part = i / (_wave.Length - 1f);
            _wave[i] = LeftMiddle(5) + new Vector2(CellWidth * part, 30 * Sin(2 * Pi * part + _time));
        }

        _multiline.SetPen(nameof(LineType.DashDotted)).AppendPolyline(_wave);

        // VI
        System.Array.Fill(_distances, 5 + 7 * phase);
        _multiline
            .SetPen(nameof(LineType.Dotted))
            .AppendParallelLinesAlong(LeftBottom(6), LeftBottom(6) + new Vector2(50, 0), new Vector2(1, 3), _distances);

        this.DrawMultiline(_multiline, LineColor, 1, antialiased: true);
    }
}
