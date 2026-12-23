using System;
using System.Collections.Generic;
using Godot;

namespace GodotSharpSome.Tables;

/// <summary> Texts of a table, read from the data once, so that a draw neither formats nor measures them. </summary>
internal sealed class TableContent
{
    private string[] _texts = [];
    private float[] _textWidths = [];

    public int Columns { get; private set; }

    /// <summary> Number of rows with the header. </summary>
    public int Rows { get; private set; }

    public bool HasHeader { get; private set; }

    public bool IsHeader(int row) => HasHeader && row == 0;

    public string this[int column, int row] => _texts[row * Columns + column];

    /// <summary> Shift of the text from the left of its column, margins left out, so that the text is aligned. </summary>
    public float AlignmentShift(int column, int row, float columnWidth, HorizontalAlignment alignment)
    {
        var space = columnWidth - _textWidths[row * Columns + column];

        return alignment switch
        {
            HorizontalAlignment.Center => space / 2,
            HorizontalAlignment.Right => space,
            _ => 0,
        };
    }

    public void Set(IReadOnlyList<string?[]> rows, IReadOnlyList<string?>? header)
    {
        var columns = header?.Count ?? 0;
        for (int i = 0; i < rows.Count; i++)
            columns = Math.Max(columns, rows[i].Length);

        Resize(columns, rows.Count, header is not null);

        var index = 0;
        for (int column = 0; header is not null && column < columns; column++)
            _texts[index++] = column < header.Count ? header[column] ?? "" : "";

        for (int i = 0; i < rows.Count; i++)
        {
            for (int column = 0; column < columns; column++)
                _texts[index++] = column < rows[i].Length ? rows[i][column] ?? "" : "";
        }
    }

    public void Set<T>(IReadOnlyList<T> items, IReadOnlyList<TableColumn<T>> columns)
    {
        var hasHeader = false;
        for (int column = 0; column < columns.Count; column++)
            hasHeader |= columns[column].Header is not null;

        Resize(columns.Count, items.Count, hasHeader);

        var index = 0;
        for (int column = 0; hasHeader && column < columns.Count; column++)
            _texts[index++] = columns[column].Header ?? "";

        for (int i = 0; i < items.Count; i++)
        {
            for (int column = 0; column < columns.Count; column++)
                _texts[index++] = columns[column].Text(items[i]) ?? "";
        }
    }

    /// <summary> Fill the width of each column by its longest text. </summary>
    public void MeasureColumns(List<float> widths, Func<string, float> headerWidth, Func<string, float> bodyWidth,
        float textMargin, IList<TableColumnVOptions> voptions)
    {
        widths.Clear();
        for (int column = 0; column < Columns; column++)
        {
            var width = 0f;
            for (int row = 0; row < Rows; row++)
            {
                var text = this[column, row];
                var textWidth = text.Length == 0 ? 0 : IsHeader(row) ? headerWidth(text) : bodyWidth(text);
                _textWidths[row * Columns + column] = textWidth;
                width = Math.Max(width, textWidth);
            }

            var minWidth = column < voptions.Count ? voptions[column].MinWidth : 0;
            widths.Add(Math.Max(width + 2 * textMargin, minWidth));
        }
    }

    private void Resize(int columns, int bodyRows, bool hasHeader)
    {
        Columns = columns;
        Rows = columns == 0 ? 0 : bodyRows + (hasHeader ? 1 : 0);
        HasHeader = hasHeader && columns > 0;

        // the array is kept unless too small; the texts behind the used part must not be held
        if (_texts.Length < Columns * Rows)
        {
            _texts = new string[Columns * Rows];
            _textWidths = new float[Columns * Rows];
        }
        else
        {
            Array.Clear(_texts, Columns * Rows, _texts.Length - Columns * Rows);
        }
    }
}
