using Godot;
using System;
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

    /// <summary> Physics ticks per second at speed 1, as the project sets them. </summary>
    private int _baseTicks;

    public override void _Ready()
    {
        _baseTicks = Engine.PhysicsTicksPerSecond;

        // a button per row hides its drawing, so that the rows below move up; the other children are headings of libraries
        foreach (var row in GetNode("VBoxContainer/ScrollContainer/Rows").GetChildren().OfType<VBoxContainer>())
        {
            var content = row.GetNode<Control>("Content");
            var hide = new Button { Text = "Hide" };
            hide.Pressed += () =>
            {
                content.Visible = !content.Visible;
                hide.Text = content.Visible ? "Hide" : "Show";
            };
            row.GetNode("HBoxContainer").AddChild(hide);
        }
    }

    public void _on_AnimateAll_pressed()
    {
        AnimateAll = !AnimateAll;
        var nodes = GetTree().GetNodesInGroup("ExampleContents").OfType<ExampleNodeBase>();
        foreach (var node in nodes)
            node.Animate = AnimateAll;
    }

    public void _on_SpeedSlider_value_changed(double value)
    {
        // the ticks follow the clock, so that examples stepped per tick speed up as those moved by delta do
        Engine.TimeScale = value;
        Engine.PhysicsTicksPerSecond = (int)Math.Round(_baseTicks * value);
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
