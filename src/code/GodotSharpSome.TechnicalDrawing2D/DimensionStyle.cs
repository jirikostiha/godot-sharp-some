using Godot;

namespace GodotSharpSome.TechnicalDrawing2D;

/// <summary> Proportions of dimensions. </summary>
public record DimensionStyle
{
    /// <summary> Length of the arrow heads. </summary>
    public float ArrowLength { get; set; } = 10;

    /// <summary> Space between the shape and its extension lines. </summary>
    public float ExtensionGap { get; set; } = 2;

    /// <summary> Length of the extension lines behind the dimension line. </summary>
    public float ExtensionOverhang { get; set; } = 4;

    /// <summary> Space between the line and the text. </summary>
    public float TextGap { get; set; } = 2;
}

/// <summary> Side of the measured points the arrows are on. </summary>
public enum ArrowPlacement
{
    /// <summary> Between the points, or outside when there is no room for both arrows. </summary>
    Auto,

    /// <summary> Between the points. </summary>
    Inner,

    /// <summary> Outside of the points, pointing at each other. </summary>
    Outer,
}

/// <summary> Place of the text of a dimension. </summary>
/// <param name="Position"> Point the box of the text is aligned to. </param>
/// <param name="Angle"> Rotation, such that the text is never upside down. </param>
/// <param name="Horizontal"> Horizontal alignment of the box. </param>
/// <param name="Vertical"> Vertical alignment of the box. </param>
public readonly record struct TextPlacement(Vector2 Position, float Angle,
    HorizontalAlignment Horizontal = HorizontalAlignment.Center, VerticalAlignment Vertical = VerticalAlignment.Bottom);
