# Godot Sharp Some - Drawing 2D

Extensions of the custom drawing API of Godot engine: shapes, arrows, dots and lines of many types.

![Shapes and connections](https://raw.githubusercontent.com/jirikostiha/godot-sharp-some/main/docs/images/primitives_animation.gif)

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.Drawing2D
```

## Contents

| Type | Use for |
| :--- | :------ |
| `CanvasItemExtension` | shapes in your own `_Draw`: `Draw<Shape>Outline`, `Draw<Shape>Region`, or both by `Draw<Shape>` |
| `Multiline` | many lines and shapes in one draw call, with mirroring and rotating |
| `SolidLine`, `DottedLine`, `DashedLine`, `DashDottedLine`, `PatternLine` | types of line |

All [features](https://github.com/jirikostiha/godot-sharp-some/blob/main/docs/features.md).

## Usage

```csharp
using Godot;
using GodotSharpSome.Drawing2D;

public partial class Example : ColorRect
{
    private readonly Multiline _lines = Multiline.FourLineTypes();

    public override void _Draw()
    {
        this.DrawCircle(new Vector2(50, 50), 20, Colors.Black, Colors.Green, antialiased: true);

        _lines.Clear()
            .SetPen("Solid").AppendArrow(new Vector2(100, 80), new Vector2(160, 20))
            .SetPen("Dashed").AppendCross(new Vector2(50, 50), 30);
        this.DrawMultiline(_lines, Colors.Gray);
    }
}
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/Drawing2D) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)

The [agent skill](https://github.com/jirikostiha/godot-sharp-some/blob/main/skills/godot-sharp-some/SKILL.md) in the package teaches an AI coding agent to use the library.
