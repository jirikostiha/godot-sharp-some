using Godot;
using GodotSharpSome.Drawing2D.Examples;

namespace GodotSharpSome.TechnicalDrawing2D.Examples;

public partial class Dimensions : ExampleNodeBase
{
    private const float HoleRadius = 40;
    private const float WedgeAngle = -0.9f;
    private const float WedgeLength = 160;

    private static readonly Rect2 s_sheetArea = new(10, 10, 780, 380);
    private static readonly Rect2 s_plate = new(90, 110, 240, 150);
    private static readonly Vector2 s_hole = s_plate.Position + new Vector2(80, 75);
    private static readonly Vector2 s_vertex = new(480, 230);

    private readonly TechDrawingBuilder _dimensions = new();
    private SheetVisualizer? _sheet;

    public override void _Ready()
    {
        base._Ready();

        _sheet = new SheetVisualizer(this);
        _sheet.TitleBlock.SetRows([["Title", "Plate and wedge"], ["Scale", "2:1"], ["Units", "mm"]]);
        _sheet.Arrange(s_sheetArea);

        // two canvas units are one millimeter; everything is measured once here, only drawn in _Draw
        _dimensions.Scale = 0.5f;
        var (leftTop, rightBottom) = (s_plate.Position, s_plate.End);
        var rightTop = new Vector2(rightBottom.X, leftTop.Y);
        _dimensions
            .AppendCenterMark(s_hole, HoleRadius)
            .AppendDiameterDimension(s_hole, HoleRadius, -0.7f)
            .AppendLinearDimension(leftTop, rightTop, 45)
            .AppendLinearDimension(leftTop, new Vector2(s_hole.X, leftTop.Y), 20)
            .AppendLinearDimension(rightTop - new Vector2(16, 0), rightTop, 20)
            .AppendLinearDimension(rightBottom, rightTop, -25)
            .AppendLeader(rightBottom - new Vector2(60, 0), rightBottom + new Vector2(-30, 40), "ground")
            .AppendAngularDimension(s_vertex, 120, WedgeAngle, 0)
            .AppendRadiusDimension(s_vertex, WedgeLength, WedgeAngle / 4);
    }

    public override void _Draw()
    {
        if (_sheet is null)
        {
            return;
        }

        _sheet.Line.Color = LineColor;
        _sheet.Text.Color = TextColor;
        _sheet.TitleBlock.VOptions.BodyText.Color = TextColor;
        _sheet.TitleBlock.VOptions.Grid.XLine.Color = LineColor;
        _sheet.TitleBlock.VOptions.Grid.YLine.Color = LineColor;
        _sheet.Draw();

        DrawRect(s_plate, LineColor, filled: false, width: 2);
        DrawArc(s_hole, HoleRadius, 0, Mathf.Tau, 48, LineColor, 2);
        DrawLine(s_vertex, s_vertex + Vector2.FromAngle(WedgeAngle) * WedgeLength, LineColor, 2);
        DrawLine(s_vertex, s_vertex + Vector2.Right * WedgeLength, LineColor, 2);
        DrawArc(s_vertex, WedgeLength, WedgeAngle, 0, 32, LineColor, 2);

        _dimensions.Line.Color = LineColor2;
        _dimensions.Text.Color = TextColor;
        _dimensions.Draw(this);
    }
}
