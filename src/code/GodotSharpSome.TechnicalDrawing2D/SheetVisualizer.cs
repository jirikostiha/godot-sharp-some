using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Tables;

namespace GodotSharpSome.TechnicalDrawing2D;

/// <summary> Draws a drawing sheet on a canvas item: the frame with named zones, and the title block in its corner. </summary>
/// <remarks> Arrange it when the area, the options or the title block change and draw as often as needed. </remarks>
public class SheetVisualizer
{
    private readonly CanvasItem _canvas;
    private readonly Multiline _multiline = Multiline.FourLineTypes();

    public SheetVisualizer(CanvasItem canvas)
    {
        _canvas = canvas;
        TitleBlock = new TableVisualizer(canvas);
    }

    /// <summary> Number of the zones along the sheet. </summary>
    public int Columns { get; set; } = 8;

    /// <summary> Number of the zones across the sheet. </summary>
    public int Rows { get; set; } = 6;

    /// <summary> Width of the border with the names of the zones. </summary>
    public float Border { get; set; } = 16;

    /// <summary> Lines of the frame. </summary>
    public LineVOptions Line { get; set; } = new();

    /// <summary> Names of the zones. </summary>
    public TextVOptions Text { get; set; } = new() { FontSize = 10 };

    /// <summary> Table in the lower right corner of the frame; not there until its rows are set. </summary>
    public TableVisualizer TitleBlock { get; }

    /// <summary> Geometry of the sheet. </summary>
    public SheetLayout Layout { get; } = new();

    /// <summary> Lay out the sheet in the area. </summary>
    public void Arrange(Rect2 area)
    {
        Layout.Arrange(area, Columns, Rows, Border);
        TitleBlock.Position = Layout.Zones.Area.End - TitleBlock.Size;
        Layout.AppendLines(_multiline.Clear().SetPen((int)Line.LineType));
    }

    /// <summary> Draw the sheet. </summary>
    public void Draw()
    {
        if (_multiline.Segments == 0)
        {
            return;
        }

        _canvas.DrawMultiline(_multiline, Line.Color, Line.Width);

        var (zones, middle) = (Layout.Zones, (Layout.Zones.Area.Position - Layout.Area.Position) / 2);
        for (int column = 0; column < zones.Columns; column++)
        {
            var (name, x) = (SheetLayout.ColumnName(column), zones.CellCenter(column, 0).X);
            DrawName(name, new Vector2(x, Layout.Area.Position.Y + middle.Y));
            DrawName(name, new Vector2(x, Layout.Area.End.Y - middle.Y));
        }

        for (int row = 0; row < zones.Rows; row++)
        {
            var (name, y) = (SheetLayout.RowName(row), zones.CellCenter(0, row).Y);
            DrawName(name, new Vector2(Layout.Area.Position.X + middle.X, y));
            DrawName(name, new Vector2(Layout.Area.End.X - middle.X, y));
        }

        TitleBlock.Draw();
    }

    private void DrawName(string name, Vector2 center) =>
        _canvas.DrawString(Text.FontOrFallback, center, name, 0, HorizontalAlignment.Center, VerticalAlignment.Center, Text.FontSize, Text.Color);
}
