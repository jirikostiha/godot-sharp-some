using Godot;
using System.Linq;

namespace GodotSharpSome.Drawing2D.Examples;

public sealed partial class ExampleList : Control
{
    public static readonly Color LightBack = Colors.White;
    public static readonly Color DarkBack = Colors.Black;
    public static readonly Color LightStroke = Colors.White;
    public static readonly Color DarkStroke = Colors.Black;
    public static readonly Color LightRegion = Colors.LightGray;
    public static readonly Color DarkRegion = Colors.DarkGray;

    public bool AnimateAll { get; set; }

    public bool InvertAll { get; set; }

    public void _on_AnimateAll_pressed()
    {
        AnimateAll = !AnimateAll;
        var nodes = GetTree().GetNodesInGroup("ExampleContents").OfType<ExampleNodeBase>();
        foreach (var node in nodes)
            node.Animate = AnimateAll;
    }

    public void _on_InvertAll_pressed()
    {
        InvertAll = !InvertAll;

        // each node keeps its own state, so that its own invert button goes on from the shared one
        var nodes = GetTree().GetNodesInGroup("ExampleContents").OfType<ExampleNodeBase>();
        foreach (var node in nodes)
            node.SetInverted(InvertAll);
    }
}
