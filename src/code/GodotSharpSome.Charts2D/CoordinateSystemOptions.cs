using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Options of a coordinate system. </summary>
public record CoordinateSystemOptions
{
    /// <summary> Horizontal axis. </summary>
    public AxisOptions XAxis { get; set; } = new();

    /// <summary> Vertical axis, which points up. </summary>
    public AxisOptions YAxis { get; set; } = new();
}

/// <summary> Options of an axis. </summary>
public record AxisOptions
{
    /// <summary> Name written at the end of the axis. </summary>
    public string Name { get; set; } = "";

    /// <summary> Units written after the name. </summary>
    public string Units { get; set; } = "";

    /// <summary> Lowest value on the axis. </summary>
    public float Min { get; set; }

    /// <summary> Highest value on the axis. </summary>
    public float Max { get; set; } = 1;

    /// <summary> Largest number of parts the ticks divide the axis into; fewer where the texts would not fit, zero for no ticks. </summary>
    public int MaxTickParts { get; set; } = 10;

    /// <summary> Line of the axis and of its ticks. </summary>
    public LineVOptions Line { get; set; } = new();

    /// <summary> Lines across the plot at the ticks; none when null. </summary>
    public LineVOptions? GridLine { get; set; }

    /// <summary> Text of the name and of the ticks. </summary>
    public TextVOptions Text { get; set; } = new() { FontSize = 12 };

    /// <summary> Name with the units. </summary>
    public string Title => Units.Length == 0 ? Name : $"{Name} [{Units}]".TrimStart();
}
