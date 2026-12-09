# Features

## CanvasItem Extensions

- Dot(s)
- Circle (outline, region)
- Ellipse (outline, region, vertices) and elliptic arc (vertices)
- Triangle (outline, region)
- Rectangle (outline, region)
- Regular convex polygon (outline, region)
- Rotated string

Outlines of the triangle, rectangle and regular convex polygon use predefined or custom line types.
All shapes and their regions can be antialiased.

## Multiline

Dot(s), line, parallel lines, cross, arrow, vector, triangle, rectangle, regular convex polygon, mirroring, rotating.  
All with predefined or custom line types (solid, dotted, dashed, dash-dotted).

Points are drawn without a copy by `DrawMultiline(multiline, color)`.
Dots, parallel lines, vectors and rotation angles are taken as arrays or spans, with no allocation.

---

## Visual Previews

### Primitives & Shapes

![Primitives](images/primitives_animation.gif)

### Dots & Lines

![Dots and Lines](images/dots_and_lines_animation.gif)

### Vectors & Connections

![Vectors](images/vectors_animation.gif)
