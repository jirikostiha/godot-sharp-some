using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.TechnicalDrawing2D.Examples;

/// <summary> Lines of moving dimensions and of a sheet, appended to one multiline. </summary>
public partial class DimensionLines : ExampleNodeBase
{
    private readonly DimensionStyle _style = new();
    private readonly SheetLayout _sheet = new();
    private readonly Multiline _multiline = new();

    private float _time;

    protected override void NextState(double delta) => _time += (float)delta;

    public override void _Draw()
    {
        // 0 to 1 and back
        var phase = (1 + Mathf.Sin(_time)) / 2;
        _multiline.Clear();

        // I
        var length = 20 + 60 * phase;
        var text = _multiline.AppendLinearDimension(LeftTop(1), LeftTop(1) + new Vector2(length, 0), distance: 30, _style);
        this.DrawString(Font, text.Position, $"{length:0}", text.Angle, text.Horizontal, text.Vertical, fontSize: 12, modulate: TextColor);

        // II
        this.DrawCircleOutline(Middle(2), 40, LineColor, antialiased: true);
        _multiline.AppendRadiusDimension(Middle(2), 40, _time, _style);

        // III
        var radius = 20 + 20 * phase;
        this.DrawCircleOutline(Middle(3), radius, LineColor, antialiased: true);
        _multiline.AppendDiameterDimension(Middle(3), radius, -0.7f, _style);

        // IV
        var angle = -0.6f - 0.8f * phase;
        DrawLine(LeftTop(4), LeftTop(4) + CellWidthVector, LineColor);
        DrawLine(LeftTop(4), LeftTop(4) + CellWidth * Vector2.FromAngle(angle), LineColor);
        _multiline.AppendAngularDimension(LeftTop(4), 60, angle, 0, _style);

        // V
        _multiline.AppendLeader(Middle(5) + 20 * Vector2.FromAngle(_time), RightBottom(5) - new Vector2(20, 0), _style);

        // VI
        _sheet.Arrange(CellArea(6), columns: 2 + (int)(4 * phase), rows: 3, border: 10).AppendLines(_multiline);

        this.DrawMultiline(_multiline, LineColor2);
    }
}
