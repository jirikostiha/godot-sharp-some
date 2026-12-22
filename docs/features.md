# Features

## CanvasItem Extensions

- Dot(s)
- Circle (outline, region)
- Ellipse (outline, region, vertices) and elliptic arc (vertices)
- Triangle (outline, region)
- Rectangle (outline, region)
- Tiled rectangle (stacked bond in two colors)
- Regular convex polygon (outline, region)
- Polyline, open or closed
- Rotated string

Outlines of all shapes and the polyline use predefined or custom line types.
On a polyline, circle and ellipse the pattern runs on across the vertices; a closed one has whole dashes only.
All shapes and their regions can be antialiased.

## Multiline

Dot(s), line, polyline, parallel lines, cross, arrow, vector, triangle, rectangle, tiled rectangle, regular convex polygon, circle, ellipse, arc, elliptic arc, mirroring, rotating.  
All with predefined or custom line types (solid, dotted, dashed, dash-dotted, or any pattern of dashes, dots and spaces by `PatternLine`).

Points are drawn without a copy by `DrawMultiline(multiline, color)`.
Dots, parallel lines, vectors and rotation angles are taken as arrays or spans, with no allocation.

## Grids

Orthogonal grids with cells of the same size, or columns and rows sized by weights, by sizes or by given positions.  
Lines of predefined types, cells filled by row, column or check pattern, search of the cell under a point.
Drawn on any canvas item by `GridVisualizer`, or as the controls `OrthogonalGrid` and `IrregularGrid`.

## Tables

Tables of texts with columns as wide as their longest text, from rows of texts or from items by `TableColumn<T>`.  
Header, alignment and minimum width of columns, and the lines and cell patterns of grids.
Drawn on any canvas item by `TableVisualizer`, or as the control `DrawnTable`.

## Charts

Coordinate systems with ticks at round values, names and units of axes, and lines across the plot.  
Line series and candlesticks over your own items, cut at the border of the plot, with a legend and ranges fitted to the data.
Drawn on any canvas item by `ChartVisualizer`, or as the controls `Chart` and `CoordinateSystem`.

## Technical drawing

Linear, radius, diameter and angular dimensions with measured values, leaders and center marks, by `TechDrawingBuilder`.  
Sheet frame with named zones and a title block, by `SheetVisualizer`.

## Graphs

Layered networks, such as neural ones, with values in the nodes, by `LayeredNetworkVisualizer` or as the control `LayeredNetwork<TNode>`.

---

## Visual Previews

### Shapes & Connections

![Shapes and connections](images/primitives_animation.gif)

### Dots, Mirroring, Strings & Vectors

![Dots, mirroring, strings and vectors](images/dots_and_lines_animation.gif)
