# Godot Sharp Some - Tables

Tables of texts for Godot engine, drawn on any `CanvasItem` or as a control.

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.Tables
```

## Contents

| Type | Use for |
| :--- | :------ |
| `DrawnTable` | control as large as its table |
| `TableVisualizer` | draws a table in your own `_Draw` |
| `TableColumn<T>` | column of a table of items |

## Usage

```csharp
var table = new DrawnTable();
table.SetItems(players, [new("Name", p => p.Name), new("Score", p => p.Score.ToString())]);
AddChild(table);
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/Tables) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)
