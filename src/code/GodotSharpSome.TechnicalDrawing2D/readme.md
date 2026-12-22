# Godot Sharp Some - Technical Drawing 2D

Dimensions and sheets of technical drawings for Godot engine, drawn on any `CanvasItem`.

- `TechDrawingBuilder` - linear, radius, diameter and angular dimensions, leaders and center marks, with measured values
- `MultilineDimensionExtension` - only the lines of dimensions, for your own `Multiline`
- `SheetVisualizer` - frame with named zones and a title block

```csharp
private readonly TechDrawingBuilder _dimensions = new TechDrawingBuilder { Scale = 0.5f }
    .AppendLinearDimension(new(10, 100), new(110, 100), distance: -20)
    .AppendDiameterDimension(new(60, 50), radius: 30, angle: 0.7f);

public override void _Draw() => _dimensions.Draw(this);
```
