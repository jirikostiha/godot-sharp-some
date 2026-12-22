using System;
using System.Collections.Generic;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D;

/// <summary> Draws a grid of any layout on a canvas item. </summary>
/// <remarks> Keep the instance between the draws; its buffers are reused, so that drawing again allocates nothing. </remarks>
public class GridVisualizer
{
    private readonly Multiline _multiline = Multiline.FourLineTypes(3, 6);
    private readonly List<(Rect2 Area, Color Color)> _fills = [];

    public GridVisualizer(CanvasItem canvas, GridVOptions? voptions = null)
    {
        Canvas = canvas;
        VOptions = voptions ?? new GridVOptions();
    }

    protected CanvasItem Canvas { get; }

    /// <summary> Visualization options. </summary>
    public GridVOptions VOptions
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary> Draw the cells and the lines over them. </summary>
    public void Draw(GridLayout layout)
    {
        DrawCells(layout);
        DrawLines(layout);
    }

    /// <summary> Draw the filled cells only. </summary>
    public void DrawCells(GridLayout layout)
    {
        _fills.Clear();
        AppendFills(_fills, layout, VOptions);
        foreach (var (area, color) in _fills)
            Canvas.DrawRect(area, color);
    }

    /// <summary> Draw the lines only. </summary>
    public void DrawLines(GridLayout layout)
    {
        var (xLine, yLine) = (VOptions.XLine, VOptions.YLine);

        _multiline.Clear();
        layout.AppendHorizontalLines(_multiline.SetPen((int)xLine.LineType));

        // lines of one look go in one draw call
        if (xLine.Color != yLine.Color || xLine.Width != yLine.Width)
        {
            Flush(xLine);
        }

        layout.AppendVerticalLines(_multiline.SetPen((int)yLine.LineType));
        Flush(yLine);
    }

    /// <summary> Draw a single line, such as one that stands out of the grid. </summary>
    public void DrawLine(Vector2 start, Vector2 end, LineVOptions line)
    {
        _multiline.Clear().SetPen((int)line.LineType).AppendLine(start, end);
        Flush(line);
    }

    private void Flush(LineVOptions line)
    {
        if (_multiline.Segments > 0 && line.Color.A > 0)
        {
            Canvas.DrawMultiline(_multiline, line.Color, line.Width);
        }

        _multiline.Clear();
    }

    /// <summary> Append the rectangles to fill, neighbors of one color joined, so that a striped grid takes a call per stripe, not per cell. </summary>
    internal static void AppendFills(List<(Rect2 Area, Color Color)> fills, GridLayout layout, GridVOptions voptions)
    {
        if (layout.Columns == 0 || layout.Rows == 0)
        {
            return;
        }

        var (odd, even) = (voptions.OddRows, voptions.EvenRows);
        if (odd == even)
        {
            AppendRowFills(fills, layout, odd, 0, layout.Rows);
            return;
        }

        for (int row = 0; row < layout.Rows; row++)
            AppendRowFills(fills, layout, row % 2 == 0 ? odd : even, row, 1);
    }

    private static void AppendRowFills(List<(Rect2 Area, Color Color)> fills, GridLayout layout, CellColorsVOptions? colors, int row, int rowCount)
    {
        if (colors is null)
        {
            return;
        }

        if (colors.OddCellColor == colors.EvenCellColor)
        {
            Add(layout.Cells(0, row, layout.Columns, rowCount), colors.OddCellColor);
            return;
        }

        for (int column = 0; column < layout.Columns; column++)
            Add(layout.Cells(column, row, 1, rowCount), column % 2 == 0 ? colors.OddCellColor : colors.EvenCellColor);

        void Add(Rect2 area, Color color)
        {
            if (color.A > 0)
            {
                fills.Add((area, color));
            }
        }
    }
}
