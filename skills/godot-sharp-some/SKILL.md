---
name: godot-sharp-some
description: "Drawing 2D shapes, patterned lines and batched lines in Godot C# with the GodotSharpSome.Drawing2D library. Use when writing or changing Godot C# drawing code in a project that references GodotSharpSome.Drawing2D or could."
license: MIT
---

# GodotSharpSome.Drawing2D

`CanvasItem` drawing extensions; source <https://github.com/jirikostiha/godot-sharp-some>.

- Exact signatures: `~/.nuget/packages/godotsharpsome.drawing2d/<version>/lib/<tfm>/GodotSharpSome.Drawing2D.xml`.
  Missing call: propose an upgrade or an issue on GitHub; never copy library code.
- Never hand-write geometry the library has; use Godot built-ins for plain solid shapes.
- Angles in radians; shape calls end with optional `antialiased`.

## Calls

- `Draw<Shape>(…, lineColor, regionColor)` for Circle, Ellipse, Triangle, Rectangle, RegularConvexPolygon;
  `…Outline` edge only (with `lineType:`), `…Region` fill only.
- `DrawTiledRectangle(vertex1, vertex2, height, lineColor, new StackedBondOptions { XCount, YCount, OddColor, EvenColor })`:
  checkerboard, tiles; `Multiline.AppendTiledRectangle` for its lines only.
- `DrawPolyline(vertices, color, width, lineType, closed)`, `DrawDots`, `DrawString(font, position, text, angle, …)`.
- Vertices into a span: `CanvasItemExtension.EllipseVertices`, `EllipticArcVertices`, `Multiline.RegularConvexPolygonVertices`.
- `Vector2DExtension`: `Rotated(center, angle)`, `MirrorX`, `MirrorY`, `MirrorByPoints`.

## Line types

`SolidLine`, `DottedLine`, `DashedLine`, `DashDottedLine` (`.Default`), `new PatternLine(dash, space, …)` (dash `0` = dot,
`.WithOffset`). Immutable. `DashedLine` and `DashDottedLine` take **space first**, then dash; `PatternLine` dash first.
Dashes stretch so whole patterns fit.

## Multiline

Segments of mixed line types drawn by one call: lines, arrows, vectors, crosses, parallel lines, shapes, arcs.

```cs
private static readonly DashedLine Dashed = new(4, 8);
private readonly Multiline _figure = new(Dashed);

public override void _Draw() =>
    this.DrawMultiline(_figure.Clear().AppendArrow(start, top).AppendLine(a, b).AppendLine(c), Colors.White);
```

- `AppendLine(end)` continues from the last end.
- Palette: `Multiline.FourLineTypes()` or `new Multiline(("main", SolidLine.Default), ("aux", Dashed))`; `SetPen(key|index)`.
- `Rotate`, `MirrorX`, `MirrorY`, `MirrorByPoints` append transformed copies.
- `AppendRectangle(center, …)` takes **half** sizes; `DrawRectangle` full ones.

## No allocations in `_Draw`

Line types and `Multiline` live in fields (`Clear()`, never `new`); draw by `this.DrawMultiline(multiline, color)`,
never `Points()`; pass arrays or spans, not LINQ.
