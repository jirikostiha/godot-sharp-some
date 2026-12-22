# Godot Sharp Some - Graphs 2D

Layered networks for Godot engine, drawn on any `CanvasItem` or as a control.

## Installation

For Godot 4.8 and .NET 10:

```sh
dotnet add package GodotSharpSome.Graphs2D
```

## Contents

| Type | Use for |
| :--- | :------ |
| `LayeredNetwork<TNode>` | control with a network of your own nodes |
| `LayeredNetworkVisualizer` | the same in your own `_Draw` |
| `LayeredNetworkLayout` | only the positions of nodes and the lines between them |

## Usage

```csharp
public partial class Net : LayeredNetwork<float>
{
    public Net() => Layers = [[0.1f, 0.5f], [0.3f, 0.2f, 0.9f], [0.7f]];
}
```

## Links

[Examples](https://github.com/jirikostiha/godot-sharp-some/tree/main/src/usage/Graphs2D) ·
[Documentation](https://jirikostiha.github.io/godot-sharp-some/) ·
[Changelog](https://github.com/jirikostiha/godot-sharp-some/releases) ·
[Issues](https://github.com/jirikostiha/godot-sharp-some/issues) ·
[License](https://github.com/jirikostiha/godot-sharp-some/blob/main/LICENSE)
