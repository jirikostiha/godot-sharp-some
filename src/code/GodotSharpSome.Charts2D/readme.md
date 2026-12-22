# Godot Sharp Some - Charts 2D

Coordinate systems and charts for Godot engine, drawn on any `CanvasItem` or as a control.

- `Chart` - control with series of data: `LineSeries`, `CandleSeries`, or both over your own items
- `CoordinateSystem` - control with axes only, for your own drawing by `Layout.Map(point)`
- `ChartVisualizer`, `CoordinateSystemVisualizer` - the same in your own `_Draw`

```csharp
var chart = new Chart();
chart.Series.Add(new LineSeries<Sample>(s => s.Time, s => s.Speed) { Name = "Speed", Data = samples });
chart.FitRanges();
AddChild(chart);
```
