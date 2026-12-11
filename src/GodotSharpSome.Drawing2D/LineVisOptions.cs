namespace GodotSharpSome.Drawing2D
{
    using System;
    using Godot;

    /// <summary>
    /// Line visualization options.
    /// </summary>
    /// <remarks> Compared by value, as a C# 7.3 class instead of a record. </remarks>
    public class LineVisOptions : IEquatable<LineVisOptions>
    {
        public Color Color { get; set; } = Colors.Black;

        public LineType Type { get; set; } = LineType.Solid;

        public float Width { get; set; } = 1;

        public static bool operator ==(LineVisOptions left, LineVisOptions right) =>
            ReferenceEquals(left, right) || (left is object && left.Equals(right));

        public static bool operator !=(LineVisOptions left, LineVisOptions right) => !(left == right);

        public virtual bool Equals(LineVisOptions other) =>
            ReferenceEquals(this, other)
            || (other is object && GetType() == other.GetType()
                && Color.Equals(other.Color) && Type == other.Type && Width.Equals(other.Width));

        public override bool Equals(object obj) => Equals(obj as LineVisOptions);

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = Color.GetHashCode();
                hash = (hash * 397) ^ (int)Type;
                return (hash * 397) ^ Width.GetHashCode();
            }
        }

        public override string ToString() =>
            $"{nameof(LineVisOptions)} {{ Color = {Color}, Type = {Type}, Width = {Width} }}";
    }
}
