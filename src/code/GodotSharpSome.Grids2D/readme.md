# Godot Sharp Some - Grids 2D

Grids for Godot engine, drawn on any `CanvasItem` or as a control.

- `OrthogonalGrid`, `IrregularGrid` - controls with cells of the same size, or sized by weights
- `GridVisualizer` - draws a grid in your own `_Draw`
- `GridLayout` - geometry only: lines, cells, cell under a point

```csharp
private readonly GridLayout _layout = new();
private readonly GridVisualizer _grid;

public Board() => _grid = new GridVisualizer(this, GridVOptions.CreateCheckPattern(Colors.White, Colors.Black));

public override void _Draw() =>
    _grid.Draw(_layout.SetUniform(new Rect2(Vector2.Zero, Size), columns: 8, rows: 8));
```
