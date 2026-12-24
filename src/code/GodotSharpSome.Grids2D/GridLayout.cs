using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D;

/// <summary> Geometry of an orthogonal grid: positions of its lines and of the cells between them. </summary>
/// <remarks>
/// It draws nothing, so that tables, charts and drawings can share one geometry. The buffers are reused:
/// setting the lines again allocates nothing once they are large enough.
/// </remarks>
[DebuggerDisplay("{Columns} x {Rows}, {Area}")]
public sealed class GridLayout
{
    private readonly List<float> _x = [];
    private readonly List<float> _y = [];

    /// <summary> Area the lines reach across; it is larger than the cells when the lines overlap them. </summary>
    public Rect2 Area { get; private set; }

    /// <summary> Number of columns between the vertical lines. </summary>
    public int Columns => Math.Max(_x.Count - 1, 0);

    /// <summary> Number of rows between the horizontal lines. </summary>
    public int Rows => Math.Max(_y.Count - 1, 0);

    /// <summary> Positions of the vertical lines, from left to right. </summary>
    /// <remarks> The span is valid only until the layout changes. </remarks>
    public ReadOnlySpan<float> X => CollectionsMarshal.AsSpan(_x);

    /// <summary> Positions of the horizontal lines, from top to bottom. </summary>
    /// <remarks> The span is valid only until the layout changes. </remarks>
    public ReadOnlySpan<float> Y => CollectionsMarshal.AsSpan(_y);

    /// <summary> Divide the area into cells of the same size. </summary>
    /// <param name="area"> Area the lines reach across. </param>
    /// <param name="columns"> Number of columns. </param>
    /// <param name="rows"> Number of rows. </param>
    /// <param name="overlap"> Length by which the lines stick out of the cells. </param>
    public GridLayout SetUniform(Rect2 area, int columns, int rows, float overlap = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);

        // the lines go up also in an area of a negative size
        Area = area = area.Abs();
        Divide(_x, area.Position.X, area.Size.X, overlap, columns);
        Divide(_y, area.Position.Y, area.Size.Y, overlap, rows);

        return this;
    }

    /// <summary> Divide the area into columns and rows sized in proportion to their weights. </summary>
    /// <param name="area"> Area the lines reach across. </param>
    /// <param name="columnWeights"> Weights of the columns; none makes a single column. </param>
    /// <param name="rowWeights"> Weights of the rows; none makes a single row. </param>
    /// <param name="overlap"> Length by which the lines stick out of the cells. </param>
    public GridLayout SetWeighted(Rect2 area, ReadOnlySpan<float> columnWeights, ReadOnlySpan<float> rowWeights, float overlap = 0)
    {
        // both checked first, so that a wrong weight leaves the layout as it was
        var columnTotal = Total(columnWeights, nameof(columnWeights));
        var rowTotal = Total(rowWeights, nameof(rowWeights));

        Area = area = area.Abs();
        Divide(_x, area.Position.X, area.Size.X, overlap, columnWeights, columnTotal);
        Divide(_y, area.Position.Y, area.Size.Y, overlap, rowWeights, rowTotal);

        return this;
    }

    /// <summary> Lay out columns and rows of the given sizes from the origin. </summary>
    /// <exception cref="ArgumentException"> A size is negative or not a number, or the sum is not finite. </exception>
    public GridLayout SetSizes(Vector2 origin, ReadOnlySpan<float> columnWidths, ReadOnlySpan<float> rowHeights)
    {
        // both checked first, so that a wrong size leaves the layout as it was
        Sum(columnWidths, nameof(columnWidths));
        Sum(rowHeights, nameof(rowHeights));
        Accumulate(_x, origin.X, columnWidths);
        Accumulate(_y, origin.Y, rowHeights);
        Area = new Rect2(origin, _x[^1] - origin.X, _y[^1] - origin.Y);

        return this;
    }

    /// <summary> Set the lines at the given positions, such as the marks of a scale. </summary>
    /// <param name="area"> Area the lines reach across. </param>
    /// <param name="x"> Positions of the vertical lines, ascending. </param>
    /// <param name="y"> Positions of the horizontal lines, ascending. </param>
    /// <exception cref="ArgumentException"> The positions are not ascending. </exception>
    public GridLayout SetLines(Rect2 area, ReadOnlySpan<float> x, ReadOnlySpan<float> y)
    {
        // both checked first, so that a wrong position leaves the layout as it was
        EnsureAscending(x, nameof(x));
        EnsureAscending(y, nameof(y));
        Area = area;
        Fill(_x, x);
        Fill(_y, y);

        return this;
    }

    /// <summary> Rectangle of a cell. </summary>
    public Rect2 Cell(int column, int row) => Cells(column, row, 1, 1);

    /// <summary> Rectangle of a block of cells. </summary>
    public Rect2 Cells(int column, int row, int columnCount, int rowCount)
    {
        var origin = CellOrigin(column, row);

        return new Rect2(origin, CellOrigin(column + columnCount, row + rowCount) - origin);
    }

    /// <summary> Corner of a cell with the lowest x and y. </summary>
    public Vector2 CellOrigin(int column, int row) => new(_x[column], _y[row]);

    /// <summary> Center of a cell. </summary>
    public Vector2 CellCenter(int column, int row) =>
        new((_x[column] + _x[column + 1]) / 2, (_y[row] + _y[row + 1]) / 2);

    /// <summary> Column and row of a cell numbered from zero along the rows. </summary>
    /// <exception cref="ArgumentOutOfRangeException"> The layout has no cell of the number. </exception>
    public Vector2I CellOfNumber(int number)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(number);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(number, (long)Columns * Rows);

        return new(number % Columns, number / Columns);
    }

    /// <summary> Find the cell under the point, such as the mouse position. </summary>
    /// <returns> False when the point is outside of the cells. </returns>
    public bool TryGetCell(Vector2 point, out Vector2I cell)
    {
        cell = new Vector2I(IndexOf(_x, point.X), IndexOf(_y, point.Y));

        return cell.X >= 0 && cell.Y >= 0;
    }

    /// <summary> Append the horizontal lines by the current pen of the multiline. </summary>
    public Multiline AppendHorizontalLines(Multiline multiline)
    {
        var (left, right) = (Area.Position.X, Area.End.X);
        foreach (var y in _y)
            multiline.AppendLine(new Vector2(left, y), new Vector2(right, y));

        return multiline;
    }

    /// <summary> Append the vertical lines by the current pen of the multiline. </summary>
    public Multiline AppendVerticalLines(Multiline multiline)
    {
        var (top, bottom) = (Area.Position.Y, Area.End.Y);
        foreach (var x in _x)
            multiline.AppendLine(new Vector2(x, top), new Vector2(x, bottom));

        return multiline;
    }

    private static int IndexOf(List<float> lines, float value)
    {
        if (lines.Count < 2 || !(value >= lines[0] && value < lines[^1]))
        {
            return -1;
        }

        var index = lines.BinarySearch(value);
        if (index < 0)
            return ~index - 1;

        // a zero weight makes lines coincide; the point belongs to the cell after the last of them, which has a size
        while (lines[index + 1] == value)
            index++;

        return index;
    }

    /// <summary> Start and size of the cells inside of the overlap; an area too small for it leaves none. </summary>
    private static (float Start, float Size) Inner(float start, float size, float overlap)
    {
        overlap = overlap > 0 ? Math.Min(overlap, size / 2) : 0;

        return (start + overlap, size - 2 * overlap);
    }

    private static void Divide(List<float> lines, float start, float size, float overlap, int count)
    {
        (start, size) = Inner(start, size, overlap);

        lines.Clear();
        lines.EnsureCapacity(count + 1);
        // each line from the start, not from the one before, so that the rounding does not add up
        for (int i = 0; i <= count; i++)
            lines.Add(start + size * i / count);
    }

    private static void Divide(List<float> lines, float start, float size, float overlap, ReadOnlySpan<float> weights, float total)
    {
        if (weights.IsEmpty)
        {
            Divide(lines, start, size, overlap, 1);
            return;
        }

        (start, size) = Inner(start, size, overlap);

        lines.Clear();
        lines.EnsureCapacity(weights.Length + 1);
        lines.Add(start);
        var sum = 0f;
        foreach (var weight in weights)
        {
            sum += weight;
            lines.Add(start + size * (sum / total));
        }
    }

    /// <summary> Sum of the weights; throws when they cannot divide an area. </summary>
    internal static float Total(ReadOnlySpan<float> weights, string name)
    {
        var total = Sum(weights, name);

        return weights.IsEmpty || total > 0
            ? total
            : throw new ArgumentException("The sum of the weights must be positive.", name);
    }

    private static void Accumulate(List<float> lines, float start, ReadOnlySpan<float> sizes)
    {
        lines.Clear();
        lines.EnsureCapacity(sizes.Length + 1);
        lines.Add(start);
        foreach (var size in sizes)
            lines.Add(start += size);
    }

    /// <summary> Sum of sizes or weights; throws when one is negative or not a number, or the sum is not finite. </summary>
    private static float Sum(ReadOnlySpan<float> values, string name)
    {
        var sum = 0f;
        foreach (var value in values)
        {
            if (!(value >= 0))
                throw new ArgumentException("The sizes and weights must be numbers that are not negative.", name);

            sum += value;
        }

        return float.IsFinite(sum) ? sum : throw new ArgumentException("The sum of the sizes or weights must be finite.", name);
    }

    private static void EnsureAscending(ReadOnlySpan<float> values, string name)
    {
        var previous = float.NegativeInfinity;
        foreach (var value in values)
        {
            if (!(value >= previous))
                throw new ArgumentException("The positions of the lines must be ascending numbers.", name);

            previous = value;
        }
    }

    private static void Fill(List<float> lines, ReadOnlySpan<float> values)
    {
        lines.Clear();
        lines.AddRange(values);
    }
}
