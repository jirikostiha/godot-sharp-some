using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D.Examples;

/// <summary> Position on a draughts board, with the moves of a bridge shot. </summary>
/// <remarks> https://bonaludo.com/2019/04/04/draughts-tutorial-p-6-bridge-shot/ </remarks>
public partial class Checkers : OrthogonalGrid
{
    private const float FigureRadius = 0.35f;

    private static readonly int[] s_player1Figures = [2, 4, 6, 10, 17, 48, 51, 57];
    private static readonly int[] s_player2Figures = [55, 66, 71, 75, 77, 93, 95, 97];
    private static readonly (int From, int To)[] s_player1Moves = [(57, 35), (51, 73), (73, 55), (44, 8)];
    private static readonly (int From, int To)[] s_player2Moves = [(55, 46), (71, 62), (75, 64), (66, 44)];

    private readonly Multiline _multiline = new();

    public Checkers()
    {
        Columns = 10;
        Rows = 10;
        VOptions = GridVOptions.CreateCheckPattern(Colors.LightGray, Colors.DarkGray);
    }

    [Export] public Color Player1Color { get; set; } = Colors.White;
    [Export] public Color Player2Color { get; set; } = Colors.Black;

    public override void _Draw()
    {
        base._Draw();

        for (int tile = 1; tile <= Columns * Rows; tile++)
        {
            var (column, row) = Layout.CellOfNumber(tile - 1);
            DrawString(ThemeDB.FallbackFont, Layout.CellOrigin(column, row) + new Vector2(2, 11), tile.ToString(),
                fontSize: 10, modulate: Colors.DarkSlateGray);
        }

        DrawFigures(s_player1Figures, Player1Color);
        DrawFigures(s_player2Figures, Player2Color);
        DrawMoves(s_player1Moves, Player1Color, Vector2.One * 3);
        DrawMoves(s_player2Moves, Player2Color, Vector2.One * -3);
    }

    private void DrawFigures(int[] tiles, Color color)
    {
        var radius = FigureRadius * Layout.Cell(0, 0).Size.X;
        foreach (var tile in tiles)
            this.DrawCircleRegion(TileCenter(tile), radius, color);
    }

    private void DrawMoves((int From, int To)[] moves, Color color, Vector2 offset)
    {
        _multiline.Clear();
        foreach (var (from, to) in moves)
            _multiline.AppendArrow(TileCenter(from) + offset, TileCenter(to) + offset);

        this.DrawMultiline(_multiline, color, 3);
    }

    /// <summary> Center of a tile; the tiles are numbered from one. </summary>
    private Vector2 TileCenter(int tile)
    {
        var (column, row) = Layout.CellOfNumber(tile - 1);

        return Layout.CellCenter(column, row);
    }
}
