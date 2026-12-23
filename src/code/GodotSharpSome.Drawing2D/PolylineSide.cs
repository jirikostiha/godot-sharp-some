using System.Runtime.CompilerServices;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary> A side of a polyline: its first vertex, direction, and the distances of its start and end along the polyline. </summary>
internal readonly struct PolylineSide
{
    public PolylineSide(Vector2 origin, Vector2 direction, float start, float end)
    {
        Origin = origin;
        Direction = direction;
        Start = start;
        End = end;
    }

    public Vector2 Origin { get; }
    public Vector2 Direction { get; }
    public float Start { get; }
    public float End { get; }

    /// <summary> A straight line as a side with no end to pass, so that no point of it is ever beyond the side. </summary>
    public static PolylineSide Straight(Vector2 from, Vector2 to, out float length)
        => new(from, UnitDirection(from, to, out length), 0, float.PositiveInfinity);

    /// <summary> Point at the distance along the polyline. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 At(float distance) => Origin + Direction * (distance - Start);

    /// <summary> Unit direction from one point to another, and their distance. </summary>
    /// <remarks> The direction is normalized by the distance just found, as Normalized would, with no second square root. </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 UnitDirection(Vector2 from, Vector2 to, out float distance)
    {
        var difference = to - from;
        distance = difference.Length();

        return distance > 0 ? difference / distance : Vector2.Zero;
    }
}
