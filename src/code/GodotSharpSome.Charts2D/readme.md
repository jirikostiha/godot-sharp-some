# Godot Sharp Some - Charts 2D

Coordinate systems and charts for Godot engine, drawn on any `CanvasItem` or as a control.

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.Charts2D
```

## Contents

| Type | Use for |
| :--- | :------ |
| `Chart` | control with series of data: `LineSeries`, `CandleSeries`, or both over your own items |
| `CoordinateSystem` | control with axes only, for your own drawing by `Layout.Map(point)` |
| `ChartVisualizer`, `CoordinateSystemVisualizer` | the same in your own `_Draw` |

## Usage

```csharp
var chart = new Chart();
chart.Series.Add(new LineSeries<Sample>(s => s.Time, s => s.Speed) { Name = "Speed", Data = samples });
chart.FitRanges();
AddChild(chart);
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/Charts2D) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)
