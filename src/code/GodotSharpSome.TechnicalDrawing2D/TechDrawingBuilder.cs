using System.Collections.Generic;
using System.Globalization;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.TechnicalDrawing2D;

/// <summary> Collects dimensions and notes of a drawing and draws them at once. </summary>
/// <remarks>
/// Append when the drawing changes and draw as often as needed: the geometry and the texts are kept.
/// A dimension with no text shows its measured value.
/// </remarks>
public class TechDrawingBuilder
{
    private readonly List<(string Text, TextPlacement Placement)> _texts = [];

    /// <summary> Lines of the dimensions; append own lines of the same color and width here. </summary>
    public Multiline Multiline { get; } = Multiline.FourLineTypes();

    /// <summary> Texts with their places. </summary>
    public IReadOnlyList<(string Text, TextPlacement Placement)> Texts => _texts;

    /// <summary> Proportions of the dimensions appended next. </summary>
    public DimensionStyle Style { get; set; } = new();

    /// <summary> Color and width of the lines. </summary>
    public LineVOptions Line { get; set; } = new();

    /// <summary> Font, size and color of the texts. </summary>
    public TextVOptions Text { get; set; } = new() { FontSize = 12 };

    /// <summary> Units of the drawing per one unit of the canvas. </summary>
    public float Scale { get; set; } = 1;

    /// <summary> Format of the measured values. </summary>
    public string ValueFormat { get; set; } = "0.##";

    /// <summary> Remove everything appended. </summary>
    public TechDrawingBuilder Clear()
    {
        Multiline.Clear();
        _texts.Clear();

        return this;
    }

    /// <summary> Append the distance of two points. </summary>
    /// <param name="point1"> The first measured point. </param>
    /// <param name="point2"> The second measured point. </param>
    /// <param name="distance"> Distance of the dimension line from the points: on the left when looking from the first to the second one,
    /// on the right when negative. </param>
    /// <param name="text"> Text instead of the measured value. </param>
    /// <param name="arrows"> Placement of the arrows. </param>
    public TechDrawingBuilder AppendLinearDimension(Vector2 point1, Vector2 point2, float distance = 20, string? text = null,
        ArrowPlacement arrows = ArrowPlacement.Auto) =>
        AppendText(text ?? Length(point1.DistanceTo(point2)), Solid().AppendLinearDimension(point1, point2, distance, Style, arrows));

    /// <summary> Append the radius of a circle or an arc, from its center. </summary>
    public TechDrawingBuilder AppendRadiusDimension(Vector2 center, float radius, float angle, string? text = null) =>
        AppendText(text ?? "R" + Length(radius), Solid().AppendRadiusDimension(center, radius, angle, Style));

    /// <summary> Append the diameter of a circle, across its center. </summary>
    public TechDrawingBuilder AppendDiameterDimension(Vector2 center, float radius, float angle, string? text = null,
        ArrowPlacement arrows = ArrowPlacement.Auto) =>
        AppendText(text ?? "Ø" + Length(2 * radius), Solid().AppendDiameterDimension(center, radius, angle, Style, arrows));

    /// <summary> Append the angle of two directions, from the start in the direction of growing angles. </summary>
    public TechDrawingBuilder AppendAngularDimension(Vector2 vertex, float radius, float start, float end, string? text = null,
        ArrowPlacement arrows = ArrowPlacement.Auto) =>
        AppendText(text ?? Value(Mathf.RadToDeg(MultilineDimensionExtension.Sweep(start, end))) + "°",
            Solid().AppendAngularDimension(vertex, radius, start, end, Style, arrows));

    /// <summary> Append a note with an arrow to the target. </summary>
    public TechDrawingBuilder AppendLeader(Vector2 target, Vector2 elbow, string text) =>
        AppendText(text, Solid().AppendLeader(target, elbow, Style));

    /// <summary> Append the center lines of a circle. </summary>
    public TechDrawingBuilder AppendCenterMark(Vector2 center, float radius)
    {
        Multiline.SetPen((int)LineType.DashDotted).AppendCross(center, radius + Style.ExtensionOverhang);

        return this;
    }

    /// <summary> Draw everything appended. </summary>
    /// <param name="canvas"> Target of the drawing. </param>
    /// <param name="transform"> Transform of the drawing, such as a pan and zoom; none when null. Set it here, not by
    /// <see cref="CanvasItem.DrawSetTransform"/>, which is replaced. It stays set for what is drawn next. </param>
    public void Draw(CanvasItem canvas, Transform2D? transform = null)
    {
        var drawing = transform ?? Transform2D.Identity;
        canvas.DrawSetTransformMatrix(drawing);

        if (Multiline.Segments > 0)
        {
            canvas.DrawMultiline(Multiline, Line.Color, Line.Width);
        }

        foreach (var (text, place) in _texts)
        {
            // the rotation is in the transform, as a rotated text would reset it
            canvas.DrawSetTransformMatrix(drawing * new Transform2D(place.Angle, place.Position));
            canvas.DrawString(Text.FontOrFallback, Vector2.Zero, text, 0, place.Horizontal, place.Vertical, Text.FontSize, Text.Color);
        }

        canvas.DrawSetTransformMatrix(drawing);
    }

    private Multiline Solid() => Multiline.SetPen((int)LineType.Solid);

    private TechDrawingBuilder AppendText(string text, TextPlacement placement)
    {
        _texts.Add((text, placement));

        return this;
    }

    private string Length(float length) => Value(length * Scale);

    private string Value(float value) => value.ToString(ValueFormat, CultureInfo.InvariantCulture);
}
