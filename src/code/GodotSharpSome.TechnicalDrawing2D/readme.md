# Godot Sharp Some - Technical Drawing 2D

Dimensions and sheets of technical drawings for Godot engine, drawn on any `CanvasItem`.

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.TechnicalDrawing2D
```

## Contents

| Type | Use for |
| :--- | :------ |
| `TechDrawingBuilder` | linear, radius, diameter and angular dimensions, leaders and center marks, with measured values |
| `MultilineDimensionExtension` | only the lines of dimensions, for your own `Multiline` |
| `SheetVisualizer` | frame with named zones and a title block |

## Usage

```csharp
private readonly TechDrawingBuilder _dimensions = new TechDrawingBuilder { Scale = 0.5f }
    .AppendLinearDimension(new(10, 100), new(110, 100), distance: -20)
    .AppendDiameterDimension(new(60, 50), radius: 30, angle: 0.7f);

public override void _Draw() => _dimensions.Draw(this);
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/TechnicalDrawing2D) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)
