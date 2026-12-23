using System.Linq;
using Godot;
using GodotSharpSome.Drawing2D.Examples;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Tables.Examples;

/// <summary> Control with a table of changing items. </summary>
public partial class TableControl : ExampleNodeBase
{
    private readonly (string Name, float Score)[] _players = [("Melvil", 25), ("Overlord", 21), ("Kira", 9.5f), ("Lukas", 0.8f)];
    private readonly DrawnTable _table = new() { Color = Colors.Transparent };

    private int _iteration;

    public override void _Ready()
    {
        base._Ready();

        _table.Position = LeftBottom(1);
        _table.VOptions.Columns = [new() { MinWidth = 90 }, new() { MinWidth = 60, Alignment = HorizontalAlignment.Right }];
        _table.VOptions.Grid = GridVOptions.CreateRowPattern(default, new Color(Colors.DarkOrange, 0.3f));
        ShowPlayers();
        AddChild(_table);
    }

    public override void _Draw()
    {
        _table.VOptions.HeaderText.Color = _table.VOptions.BodyText.Color = TextColor;
        _table.VOptions.Grid.XLine.Color = LineColor;
        _table.QueueRedraw();
    }

    protected override void NextState(double delta)
    {
        if (++_iteration % 20 != 0)
        {
            return;
        }

        for (int i = 0; i < _players.Length; i++)
            _players[i].Score += NextFloat(0, 3);

        ShowPlayers();
    }

    private void ShowPlayers() => _table.SetItems(
        _players.OrderByDescending(player => player.Score).ToArray(),
        [new("Name", player => player.Name), new("Score", player => player.Score.ToString("0.0"))]);
}
