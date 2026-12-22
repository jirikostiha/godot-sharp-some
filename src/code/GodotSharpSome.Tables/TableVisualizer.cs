using System.Runtime.InteropServices;

namespace GodotSharpSome.Tables;

/// <summary> Draws a table of texts on a canvas item, its columns as wide as their longest text. </summary>
/// <remarks> Set the rows when the data change and draw as often as needed: the texts are formatted and measured only when set. </remarks>
public class TableVisualizer
{
    private readonly GridVisualizer _gridVisualizer;
    private readonly GridLayout _layout = new();
    private readonly TableContent _content = new();
    private readonly List<float> _widths = [];
    private readonly List<float> _heights = [];
    private Vector2 _position;

    public TableVisualizer(CanvasItem canvas, TableVOptions? voptions = null)
    {
        Canvas = canvas;
        VOptions = voptions ?? new TableVOptions();
        _gridVisualizer = new GridVisualizer(canvas, VOptions.Grid);
    }

    protected CanvasItem Canvas { get; }

    /// <summary> Visualization options; call <see cref="Measure"/> after a change of a font, margin or column. </summary>
    public TableVOptions VOptions { get; set; }

    /// <summary> Corner of the table with the lowest x and y. </summary>
    public Vector2 Position
    {
        get => _position;
        set
        {
            _position = value;
            Place();
        }
    }

    /// <summary> Size of the table. </summary>
    public Vector2 Size => _layout.Area.Size;

    /// <summary> Geometry of the table; the header is its first row. </summary>
    public GridLayout Layout => _layout;

    /// <summary> Set the texts. </summary>
    /// <param name="rows"> Rows of the body; a shorter one ends with empty cells. </param>
    /// <param name="header"> Names of the columns. </param>
    public void SetRows(IReadOnlyList<string?[]> rows, IReadOnlyList<string?>? header = null)
    {
        _content.Set(rows, header);
        Measure();
    }

    /// <summary> Set the texts from items, one per row. </summary>
    public void SetItems<T>(IReadOnlyList<T> items, IReadOnlyList<TableColumn<T>> columns)
    {
        _content.Set(items, columns);
        Measure();
    }

    /// <summary> Measure the texts again. </summary>
    public void Measure()
    {
        var margin = VOptions.TextMargin;
        _content.MeasureColumns(_widths, WidthBy(VOptions.HeaderText), WidthBy(VOptions.BodyText), margin, VOptions.Columns);

        var bodyHeight = HeightOf(VOptions.BodyText);
        _heights.Clear();
        for (int row = 0; row < _content.Rows; row++)
            _heights.Add(row == 0 && _content.HasHeader ? HeightOf(VOptions.HeaderText) : bodyHeight);

        Place();

        static Func<string, float> WidthBy(TextVOptions text)
        {
            var (font, size) = (text.FontOrFallback, text.FontSize);

            return value => font.GetStringSize(value, fontSize: size).X;
        }

        float HeightOf(TextVOptions text) => text.FontOrFallback.GetHeight(text.FontSize) + 2 * margin;
    }

    /// <summary> Draw the table. </summary>
    public void Draw()
    {
        if (_content.Rows == 0)
        {
            return;
        }

        _gridVisualizer.VOptions = VOptions.Grid;
        _gridVisualizer.DrawCells(_layout);
        if (_content.HasHeader && VOptions.HeaderColor.A > 0)
        {
            Canvas.DrawRect(_layout.Cells(0, 0, _layout.Columns, 1), VOptions.HeaderColor);
        }

        _gridVisualizer.DrawLines(_layout);
        if (_content.HasHeader && VOptions.HeaderLine is { } line)
        {
            var area = _layout.Cells(0, 0, _layout.Columns, 1);
            _gridVisualizer.DrawLine(area.Position with { Y = area.End.Y }, area.End, line);
        }

        for (int row = 0; row < _content.Rows; row++)
            DrawTexts(row, row == 0 && _content.HasHeader ? VOptions.HeaderText : VOptions.BodyText);
    }

    private void DrawTexts(int row, TextVOptions voptions)
    {
        var (font, fontSize, color) = (voptions.FontOrFallback, voptions.FontSize, voptions.Color);
        var margin = VOptions.TextMargin;
        var baseline = margin + font.GetAscent(fontSize);
        for (int column = 0; column < _content.Columns; column++)
        {
            var text = _content[column, row];
            if (text.Length == 0)
            {
                continue;
            }

            var cell = _layout.Cell(column, row);
            var alignment = column < VOptions.Columns.Count ? VOptions.Columns[column].Alignment : HorizontalAlignment.Left;
            var shift = _content.AlignmentShift(column, row, cell.Size.X - 2 * margin, alignment);
            Canvas.DrawString(font, cell.Position + new Vector2(margin + shift, baseline), text, fontSize: fontSize, modulate: color);
        }
    }

    private void Place() =>
        _layout.SetSizes(_position, CollectionsMarshal.AsSpan(_widths), CollectionsMarshal.AsSpan(_heights));
}
