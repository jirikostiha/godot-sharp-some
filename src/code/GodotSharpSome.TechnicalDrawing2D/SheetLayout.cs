using System;
using System.Globalization;
using Godot;
using GodotSharpSome.Drawing2D;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.TechnicalDrawing2D;

/// <summary> Geometry of a drawing sheet: the frame of the drawing and its zones (ISO 5457). </summary>
public sealed class SheetLayout
{
    /// <summary> Letters of the rows; I and O are left out, as they look like digits. </summary>
    private const string RowLetters = "ABCDEFGHJKLMNPQRSTUVWXYZ";

    /// <summary> The largest number of rows that can be named. </summary>
    public static int MaxRows => RowLetters.Length;

    /// <summary> The whole sheet. </summary>
    public Rect2 Area { get; private set; }

    /// <summary> Zones of the drawing; their area is the frame. </summary>
    public GridLayout Zones { get; } = new();

    /// <summary> Lay out the sheet. </summary>
    /// <param name="area"> The whole sheet. </param>
    /// <param name="columns"> Number of the zones along the sheet. </param>
    /// <param name="rows"> Number of the zones across the sheet. </param>
    /// <param name="border"> Width of the border with the names of the zones; at most half of the sheet. </param>
    public SheetLayout Arrange(Rect2 area, int columns, int rows, float border)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rows, MaxRows);

        // a sheet too small for the border has an empty frame in its middle
        border = Math.Min(border, Math.Max(0, Math.Min(area.Size.X, area.Size.Y)) / 2);

        // first the zones, so that a wrong number of them leaves the sheet as it was
        Zones.SetUniform(area.Grow(-border), columns, rows);
        Area = area;

        return this;
    }

    /// <summary> Name of a column, from one. </summary>
    public static string ColumnName(int column) => (column + 1).ToString(CultureInfo.InvariantCulture);

    /// <summary> Name of a row, from A. </summary>
    public static string RowName(int row) => RowLetters[row].ToString();

    /// <summary> Name of the zone at the point, such as B3; null outside of the frame. </summary>
    public string? ZoneAt(Vector2 point) => Zones.TryGetCell(point, out var cell) ? RowName(cell.Y) + ColumnName(cell.X) : null;

    /// <summary> Append the border of the sheet, the frame and the marks between the zones. </summary>
    public Multiline AppendLines(Multiline multiline)
    {
        AppendRectangle(multiline, Area);
        AppendRectangle(multiline, Zones.Area);

        var (start, end) = (Area.Position, Area.End);
        var (frameStart, frameEnd) = (Zones.Area.Position, Zones.Area.End);
        for (int i = 1; i < Zones.Columns; i++)
        {
            var x = Zones.X[i];
            multiline.AppendLine(new Vector2(x, start.Y), new Vector2(x, frameStart.Y))
                .AppendLine(new Vector2(x, frameEnd.Y), new Vector2(x, end.Y));
        }

        for (int i = 1; i < Zones.Rows; i++)
        {
            var y = Zones.Y[i];
            multiline.AppendLine(new Vector2(start.X, y), new Vector2(frameStart.X, y))
                .AppendLine(new Vector2(frameEnd.X, y), new Vector2(end.X, y));
        }

        return multiline;
    }

    private static void AppendRectangle(Multiline multiline, Rect2 area) =>
        multiline.AppendRectangle(area.GetCenter(), area.Size.X / 2, area.Size.Y / 2, 0);
}
