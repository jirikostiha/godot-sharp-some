using Godot;

namespace GodotSharpSome.Drawing2D.Examples;

public partial class Pendulum : ExampleNodeBase
{
    private const float Amplitude = 0.25f;
    private const float Period = 4;

    private readonly Multiline _multiline = Multiline.FourLineTypes();

    private float _time;

    protected override void NextState(double delta) => _time = (_time + (float)delta) % Period;

    public override void _Draw()
    {
        var center = Size / 2;
        var pivot = new Vector2(center.X, 10);

        _multiline
            .Clear()
            // outer line
            .AppendLine(pivot, new(10, Size.Y * 0.2f))
            .AppendLine(new(center.X * 0.6f, Size.Y * 0.85f))
            .AppendLine(new(center.X, Size.Y - 10))
            // inner line
            .AppendLine(new(center.X, Size.Y * 0.4f), new(center.X * 0.2f, Size.Y * 0.22f))
            .AppendLine(new(center.X * 0.7f, Size.Y * 0.84f))
            .AppendLine(new(center.X, Size.Y * 0.8f))
            .MirrorY(center.X);

        // it hangs on the top corner
        var angle = Amplitude * Mathf.Sin(Mathf.Tau * _time / Period);
        DrawSetTransform(pivot - pivot.Rotated(angle), angle);
        this.DrawMultiline(_multiline, LineColor);
    }
}
