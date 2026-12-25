using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Grids2D;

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
        _gridVisualizer = new GridVisualizer(canvas);
    }

    protected CanvasItem Canvas { get; }

    /// <summary> Visualization options; call <see cref="Measure"/> after a change of a font, margin or column. </summary>
    public TableVOptions VOptions
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
        _content.MeasureColumns(_widths, VOptions.HeaderText.WidthOf, VOptions.BodyText.WidthOf, margin, VOptions.Columns);

        var (headerHeight, bodyHeight) = (VOptions.HeaderText.LineHeight + 2 * margin, VOptions.BodyText.LineHeight + 2 * margin);
        _heights.Clear();
        for (int row = 0; row < _content.Rows; row++)
            _heights.Add(_content.IsHeader(row) ? headerHeight : bodyHeight);

        Place();
    }

    /// <summary> Draw the table. </summary>
    public void Draw()
    {
        if (_content.Rows == 0)
        {
            return;
        }

        var header = _layout.Cells(0, 0, _layout.Columns, 1);

        _gridVisualizer.VOptions = VOptions.Grid;
        _gridVisualizer.DrawCells(_layout);
        if (_content.HasHeader && VOptions.HeaderColor.A > 0)
        {
            Canvas.DrawRect(header, VOptions.HeaderColor);
        }

        _gridVisualizer.DrawLines(_layout);
        if (_content.HasHeader && VOptions.HeaderLine is { } line)
        {
            _gridVisualizer.DrawLine(header.Position with { Y = header.End.Y }, header.End, line);
        }

        for (int row = 0; row < _content.Rows; row++)
            DrawTexts(row, _content.IsHeader(row) ? VOptions.HeaderText : VOptions.BodyText);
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
