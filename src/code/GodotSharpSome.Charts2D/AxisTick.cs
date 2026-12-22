namespace GodotSharpSome.Charts2D;

/// <summary> Mark on an axis. </summary>
/// <param name="Position"> Canvas coordinate along the axis. </param>
/// <param name="Text"> Text of the value. </param>
/// <param name="TextWidth"> Width of the text. </param>
public readonly record struct AxisTick(float Position, string Text, float TextWidth);
