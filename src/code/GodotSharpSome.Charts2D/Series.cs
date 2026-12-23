using Godot;

namespace GodotSharpSome.Charts2D;

/// <summary> Data drawn in a chart. </summary>
public abstract class Series
{
    /// <summary> Name in the legend; a series with no name is not there. </summary>
    public string? Name { get; set; }

    /// <summary> Color of the lines and points. </summary>
    public Color Color { get; set; } = Colors.Gray;

    /// <summary> Number of the items. </summary>
    public abstract int Count { get; }

    /// <summary> Lowest and highest values of an item. </summary>
    internal abstract (Vector2 Min, Vector2 Max) RangeOf(int index);
}
