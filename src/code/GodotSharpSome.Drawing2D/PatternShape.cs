using System;

namespace GodotSharpSome.Drawing2D;

/// <summary> Sums of a pattern of dashes, dots and spaces, found once for all lines drawn by it. </summary>
internal readonly struct PatternShape
{
    private PatternShape(float dashes, float spaces, float dots, int marks)
    {
        StretchDashes = dashes > 0;
        Stretching = StretchDashes ? dashes : spaces;
        Fixed = StretchDashes ? spaces + dots : dots;
        Period = Stretching + Fixed;
        Marks = marks;
    }

    /// <summary> Whether the dashes are stretched; with no dash the spaces are. </summary>
    public bool StretchDashes { get; }

    /// <summary> Total length of the parts that are stretched. </summary>
    public float Stretching { get; }

    /// <summary> Total length of the parts that keep their lengths. </summary>
    public float Fixed { get; }

    /// <summary> Length of the pattern unstretched. </summary>
    public float Period { get; }

    /// <summary> Count of the dashes and dots. </summary>
    public int Marks { get; }

    public static PatternShape Of(ReadOnlySpan<float> pattern)
    {
        float dashes = 0, spaces = 0, dots = 0;
        for (int j = 0; j < pattern.Length; j += 2)
        {
            if (pattern[j] > 0)
                dashes += pattern[j];
            else
                dots += PatternLine.DotLength;

            spaces += pattern[j + 1];
        }

        return new(dashes, spaces, dots, pattern.Length / 2);
    }
}
