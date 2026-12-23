# Godot Sharp Some - Grids 2D

Grids for Godot engine, drawn on any `CanvasItem` or as a control.

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.Grids2D
```

It brings [GodotSharpSome.Drawing2D](https://www.nuget.org/packages/GodotSharpSome.Drawing2D) with it.

## Contents

| Type | Use for |
| :--- | :------ |
| `OrthogonalGrid` | control with cells of the same size |
| `IrregularGrid` | control with columns and rows sized by weights |
| `GridVisualizer` | a grid in your own `_Draw` |
| `GridLayout` | geometry only: lines, cells, cell under a point |

## Usage

```csharp
using Godot;
using GodotSharpSome.Grids2D;

public partial class Board : ColorRect
{
    private readonly GridLayout _layout = new();
    private readonly GridVisualizer _grid;

    public Board() => _grid = new GridVisualizer(this, GridVOptions.CreateCheckPattern(Colors.White, Colors.Black));

    public override void _Draw() =>
        _grid.Draw(_layout.SetUniform(new Rect2(Vector2.Zero, Size), columns: 8, rows: 8));
}
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/Grids2D) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)
