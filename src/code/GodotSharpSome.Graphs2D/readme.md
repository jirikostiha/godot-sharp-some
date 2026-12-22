# Godot Sharp Some - Graphs 2D

Layered networks for Godot engine, drawn on any `CanvasItem` or as a control.

- `LayeredNetwork<TNode>` - control with a network of your own nodes
- `LayeredNetworkVisualizer` - the same in your own `_Draw`
- `LayeredNetworkLayout` - only the positions of nodes and the lines between them

```csharp
public partial class Net : LayeredNetwork<float>
{
    public Net() => Layers = [[0.1f, 0.5f], [0.3f, 0.2f, 0.9f], [0.7f]];
}
```
