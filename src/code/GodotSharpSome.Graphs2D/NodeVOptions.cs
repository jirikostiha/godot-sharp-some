using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Graphs2D;

/// <summary> Node visualization options. </summary>
public record NodeVOptions
{
    /// <summary> Line around the node. </summary>
    public LineVOptions Outline { get; set; } = new();

    /// <summary> Fill of the node. </summary>
    public Color FillColor { get; set; } = Colors.LightGray;

    /// <summary> Text of the value in the node. </summary>
    public TextVOptions Text { get; set; } = new() { Color = Colors.Black };
}
