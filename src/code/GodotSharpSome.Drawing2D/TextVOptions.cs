namespace GodotSharpSome.Drawing2D;

/// <summary>Text visualization options.</summary>
public record TextVOptions
{
    /// <summary>Font of the text; the fallback font of the theme when null.</summary>
    public Font? Font { get; set; }

    /// <summary>Size of the font.</summary>
    public int FontSize { get; set; } = 16;

    /// <summary>Color of the text.</summary>
    public Color Color { get; set; } = Colors.Gray;

    /// <summary>The font to draw with.</summary>
    public Font FontOrFallback => Font ?? ThemeDB.FallbackFont;
}
