using Godot;
using GodotSharpSome.Drawing2D.Examples;
using GodotSharpSome.Grids2D;

namespace GodotSharpSome.Tables.Examples;

public partial class Tables : ExampleNodeBase
{
    private static readonly string[][] s_rows =
    [
        ["1", "Melvil", "2h", "250"],
        ["2", "Overlord", "2h:30m", "210"],
        ["3", "Kira", "3h:10m", "95"],
        ["4", "Lukas", "3h:50m", "8"],
    ];

    private TableVisualizer? _plain;
    private TableVisualizer? _header;
    private TableVisualizer? _striped;

    public override void _Ready()
    {
        base._Ready();

        // measured once here, only drawn in _Draw
        _plain = new TableVisualizer(this) { Position = LeftBottom(1) };
        _plain.SetRows(s_rows);

        _header = new TableVisualizer(this) { Position = LeftBottom(4) };
        _header.VOptions.HeaderLine = new() { Width = 3 };
        _header.VOptions.Columns = [new(), new() { MinWidth = 90 }];
        _header.SetItems(s_rows, [new("Rank", r => r[0]), new("Name", r => r[1])]);

        _striped = new TableVisualizer(this) { Position = LeftBottom(6) };
        _striped.VOptions.Grid = GridVOptions.CreateRowPattern(default, new Color(Colors.LightSeaGreen, 0.3f));
        _striped.VOptions.Grid.YLine.Color = Colors.Transparent;
        _striped.VOptions.HeaderColor = new Color(Colors.Orange, 0.5f);
        _striped.VOptions.Columns =
        [
            new() { Alignment = HorizontalAlignment.Center },
            new(),
            new() { Alignment = HorizontalAlignment.Right },
        ];
        _striped.SetItems(s_rows, [new("Rank", r => r[0]), new("Name", r => r[1]), new("Time", r => r[2])]);
    }

    public override void _Draw()
    {
        DrawTable(_plain);
        DrawTable(_header);
        DrawTable(_striped);
    }

    private void DrawTable(TableVisualizer? table)
    {
        if (table is null)
        {
            return;
        }

        table.VOptions.HeaderText.Color = TextColor;
        table.VOptions.BodyText.Color = TextColor;
        table.VOptions.Grid.XLine.Color = LineColor;
        table.Draw();
    }
}
