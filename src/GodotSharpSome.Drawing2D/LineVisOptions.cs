namespace GodotSharpSome.Drawing2D
{
    using Godot;

    /// <summary>
    /// Line visualization options.
    /// </summary>
    public record LineVisOptions
    {
        public Color Color { get; set; } = Colors.Black;

        public LineType Type { get; set; } = LineType.Solid;

        public float Width { get; set; } = 1;
    }
}
