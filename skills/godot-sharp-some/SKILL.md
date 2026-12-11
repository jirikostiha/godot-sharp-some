---
name: godot-sharp-some
description: "Drawing 2D shapes in Godot C# with the GodotSharpSome.Drawing2D library: which call draws which shape, dashed, dotted and custom line patterns, batching lines into one draw call, vertex generation, and drawing without allocations. Use when writing or changing Godot C# drawing code or its geometry, in a project that references GodotSharpSome.Drawing2D or could."
license: MIT
---

# GodotSharpSome.Drawing2D

Extensions of the Godot `CanvasItem` drawing API: shapes, line patterns and point batches.
NuGet package and namespace `GodotSharpSome.Drawing2D`.
Source and documentation: <https://github.com/jirikostiha/godot-sharp-some>.

## Before writing drawing code

1. Find the package version the project references (`Directory.Packages.props` or the `.csproj`).
2. Take the members and exact signatures of that version from its XML doc, not from memory or
   from this skill: `~/.nuget/packages/godotsharpsome.drawing2d/<version>/lib/<tfm>/GodotSharpSome.Drawing2D.xml`.
3. A call below that the version lacks: tell the user that a newer version has it and propose the
   upgrade; do not copy the code from the library into the project.
4. Search the library before writing geometry yourself: a hand-written ellipse, arc, arrow, dash
   loop or polygon point list is a defect when the library has it.

## Which call

All angles are in radians. Shape calls take an optional `antialiased` last.

| Need | Call |
| --- | --- |
| Circle, ellipse, triangle, rectangle, regular polygon | `this.Draw<Shape>(…, lineColor, regionColor)`; `…Outline` = edge only, `…Region` = fill only |
| Rotated rectangle | `DrawRectangle(center, length, width, rotationAngle, …)` or `(vertex1, vertex2, height, …)` |
| Dashed, dotted or patterned outline | `lineType:` argument of the outline calls; see Line types |
| Polyline with a pattern | `DrawPolyline(vertices, color, width, lineType, closed)`; the pattern runs on across the vertices |
| Many dots | `DrawDots(positions, color)` |
| Rotated or outlined text | `DrawString(font, position, text, angle, …)`, `DrawStringOutline(…)` |
| Ellipse or elliptic arc points into your own buffer | `CanvasItemExtension.EllipseVertices(…, span)`, `EllipticArcVertices(…, start, end, span)` |
| Regular polygon points | `Multiline.RegularConvexPolygonVertices(center, radius, rotationAngle, span)` |
| Arrows, vectors, crosses, parallel lines, mixed line types in one draw call | `Multiline`, see below |
| Mirror or rotate a point | `Vector2DExtension`: `Rotated(center, angle)`, `MirrorX`, `MirrorY`, `MirrorByPoints`, `Normal1`, `Normal2` |

Use the built-in Godot call when it already does the job (solid filled circle, axis-aligned
`DrawRect`, solid `DrawLine`). The library adds patterns, ellipses, rotation and batching.

## Line types

A line type is an `IStraightLineAppender`. Every one is immutable.

| Type | Create |
| --- | --- |
| Solid | `SolidLine.Default` |
| Dotted | `DottedLine.Default`, `new DottedLine(spaceLength)` |
| Dashed | `DashedLine.Default`, `new DashedLine(spaceLength, dashLength)` |
| Dash-dotted | `DashDottedLine.Default`, `new DashDottedLine(spaceLength, dashLength)` |
| Any pattern | `new PatternLine(dash, space, dash, space, …)`; a dash of `0` is a dot; `.WithOffset(offset)` shifts it |

- Constructors take the **space length first**, then the dash length.
- Dashes stretch so that whole patterns fit; spaces and dots keep their length. A closed line has whole patterns only.
- Keep a custom line type in a `static readonly` field. Never create it in `_Draw`.

## Multiline

A point buffer of line segments, drawn by one `DrawMultiline` call. Use it for composite figures.

```cs
private static readonly DashedLine Dashed = new(4, 8);
private readonly Multiline _figure = new(Dashed);

public override void _Draw()
{
    _figure.Clear()
        .AppendArrow(start, top)
        .AppendCircle(center, radius)
        .AppendLine(a, b).AppendLine(c);   // AppendLine(end) continues from the last end
    this.DrawMultiline(_figure, Colors.White);
}
```

- Several line types: `Multiline.FourLineTypes()` gives a palette keyed `"Solid"`, `"Dotted"`,
  `"Dashed"`, `"DashDotted"`; switch with `SetPen(key)` or `SetPen(index)`. Own palette:
  `new Multiline(("main", SolidLine.Default), ("aux", Dashed))`.
- Transform what is appended: `Rotate(center, angle)`, `Rotate(center, angle, repeatCount)`,
  `MirrorX`, `MirrorY`, `MirrorByPoints`.
- `AppendRectangle(center, halfLength, halfWidth, rotationAngle)` takes **half** sizes;
  `DrawRectangle` takes full ones.

## Performance in `_Draw`

`_Draw` runs on every redraw. Allocate nothing there.

- Keep the `Multiline` in a field and call `Clear()`; never `new Multiline()` per frame.
- Draw it with `this.DrawMultiline(multiline, color)`. Never pass `multiline.Points()`: it copies all points.
- Pass spans or arrays to `DrawDots`, `AppendDots`, `AppendVectors…`, `AppendParallelLines`, `Rotate`, never LINQ results.
- Generate vertices into a reused array or `stackalloc` span with the `…Vertices(…, span)` methods.
- A figure that does not change: build the `Multiline` once, draw it many times.
- Redraw only on change: call `QueueRedraw()` from the code that changes the state.

## Library gaps

When the library lacks a shape or option, tell the user and suggest an issue at
<https://github.com/jirikostiha/godot-sharp-some/issues>.
