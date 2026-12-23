using System;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Charts2D;

/// <summary> Measures of a text; the layout gets them apart from the font, which needs a running engine. </summary>
internal readonly record struct TextMeasure(Func<string, float> Width, float Height)
{
    public static TextMeasure Of(TextVOptions text) => new(text.WidthOf, text.LineHeight);
}
