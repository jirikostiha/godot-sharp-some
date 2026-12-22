# Godot Sharp Some - Tables

Tables of texts for Godot engine, drawn on any `CanvasItem` or as a control.

- `DrawnTable` - control as large as its table
- `TableVisualizer` - draws a table in your own `_Draw`
- `TableColumn<T>` - column of a table of items

```csharp
var table = new DrawnTable();
table.SetItems(players, [new("Name", p => p.Name), new("Score", p => p.Score.ToString())]);
AddChild(table);
```
