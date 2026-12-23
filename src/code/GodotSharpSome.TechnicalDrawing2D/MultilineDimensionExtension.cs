using System;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.TechnicalDrawing2D;

/// <summary> Lines of dimensions (ISO 129), appended by the current pen; each method returns the place of the text. </summary>
public static class MultilineDimensionExtension
{
    /// <summary> Shortest dimension line with the arrows inside, in lengths of the arrow. </summary>
    private const float MinInnerLength = 3;

    /// <summary> Append the distance of two points. </summary>
    /// <param name="multiline"> Target of the lines. </param>
    /// <param name="point1"> The first measured point. </param>
    /// <param name="point2"> The second measured point. </param>
    /// <param name="distance"> Distance of the dimension line from the points: on the left when looking from the first to the second one,
    /// on the right when negative. </param>
    /// <param name="style"> Proportions. </param>
    /// <param name="arrows"> Placement of the arrows. </param>
    public static TextPlacement AppendLinearDimension(this Multiline multiline, Vector2 point1, Vector2 point2, float distance,
        DimensionStyle style, ArrowPlacement arrows = ArrowPlacement.Auto)
    {
        var direction = point1.DirectionTo(point2);
        var side = direction.Orthogonal() * (distance < 0 ? -1 : 1);
        var length = MathF.Abs(distance);
        if (length > style.ExtensionGap)
        {
            var (from, to) = (side * style.ExtensionGap, side * (length + style.ExtensionOverhang));
            multiline.AppendLine(point1 + from, point1 + to).AppendLine(point2 + from, point2 + to);
        }

        var (start, end) = (point1 + side * length, point2 + side * length);
        if (IsInner(arrows, start.DistanceTo(end), style))
        {
            multiline.AppendDoubleArrow(start, end, style.ArrowLength);
        }
        else
        {
            var tail = direction * 2 * style.ArrowLength;
            multiline.AppendLine(start - tail, end + tail)
                .AppendArrowHead(direction, start, style.ArrowLength)
                .AppendArrowHead(-direction, end, style.ArrowLength);
        }

        return TextOver((start + end) / 2, direction, style);
    }

    /// <summary> Append the radius of a circle or an arc, from its center. </summary>
    /// <param name="multiline"> Target of the lines. </param>
    /// <param name="center"> Center of the circle. </param>
    /// <param name="radius"> Radius of the circle. </param>
    /// <param name="angle"> Direction of the line. </param>
    /// <param name="style"> Proportions. </param>
    public static TextPlacement AppendRadiusDimension(this Multiline multiline, Vector2 center, float radius, float angle, DimensionStyle style)
    {
        var direction = Vector2.FromAngle(angle);
        multiline.AppendArrow(center, center + direction * radius, style.ArrowLength);

        return TextOver(center + direction * radius / 2, direction, style);
    }

    /// <summary> Append the diameter of a circle, across its center. </summary>
    /// <param name="multiline"> Target of the lines. </param>
    /// <param name="center"> Center of the circle. </param>
    /// <param name="radius"> Radius of the circle. </param>
    /// <param name="angle"> Direction of the line. </param>
    /// <param name="style"> Proportions. </param>
    /// <param name="arrows"> Placement of the arrows. </param>
    public static TextPlacement AppendDiameterDimension(this Multiline multiline, Vector2 center, float radius, float angle,
        DimensionStyle style, ArrowPlacement arrows = ArrowPlacement.Auto)
    {
        var offset = Vector2.FromAngle(angle) * radius;

        return multiline.AppendLinearDimension(center - offset, center + offset, distance: 0, style, arrows);
    }

    /// <summary> Append the angle of two directions. </summary>
    /// <param name="multiline"> Target of the lines. </param>
    /// <param name="vertex"> Vertex of the angle. </param>
    /// <param name="radius"> Radius of the dimension arc. </param>
    /// <param name="start"> Angle the arc starts at. </param>
    /// <param name="end"> Angle the arc ends at, in the direction of growing angles. </param>
    /// <param name="style"> Proportions. </param>
    /// <param name="arrows"> Placement of the arrows. </param>
    public static TextPlacement AppendAngularDimension(this Multiline multiline, Vector2 vertex, float radius, float start, float end,
        DimensionStyle style, ArrowPlacement arrows = ArrowPlacement.Auto)
    {
        end = start + Sweep(start, end);
        var isInner = IsInner(arrows, (end - start) * radius, style);
        var tail = isInner ? 0 : 2 * style.ArrowLength / radius;
        multiline.AppendArc(vertex, radius, start - tail, end + tail);

        var headDirection = isInner ? -1 : 1;
        AppendHead(start, headDirection);
        AppendHead(end, -headDirection);

        var middle = Vector2.FromAngle((start + end) / 2);

        return TextOver(vertex + middle * radius, middle.Orthogonal(), style);

        void AppendHead(float angle, int sign)
        {
            var normal = Vector2.FromAngle(angle);
            multiline.AppendArrowHead(normal.Orthogonal() * -sign, vertex + normal * radius, style.ArrowLength);
        }
    }

    /// <summary> Append a leader: an arrow from a note to the shape. </summary>
    /// <param name="multiline"> Target of the lines. </param>
    /// <param name="target"> Point of the shape. </param>
    /// <param name="elbow"> Point where the line turns to the level of the note. </param>
    /// <param name="style"> Proportions. </param>
    public static TextPlacement AppendLeader(this Multiline multiline, Vector2 target, Vector2 elbow, DimensionStyle style)
    {
        var isRight = elbow.X >= target.X;
        var end = elbow + new Vector2(isRight ? style.ArrowLength : -style.ArrowLength, 0);
        multiline.AppendLine(end, elbow).AppendArrow(elbow, target, style.ArrowLength);

        return new TextPlacement(end + new Vector2(isRight ? style.TextGap : -style.TextGap, 0), 0,
            isRight ? HorizontalAlignment.Left : HorizontalAlignment.Right, VerticalAlignment.Center);
    }

    /// <summary> Angle from the start to the end, in the direction of growing angles; a full turn when they are whole turns apart. </summary>
    internal static float Sweep(float start, float end)
    {
        var sweep = Mathf.PosMod(end - start, Mathf.Tau);

        // the tolerance covers the rounding of a turn added to the start
        return sweep < 1e-5f && MathF.Abs(end - start) > Mathf.Pi ? Mathf.Tau : sweep;
    }

    private static bool IsInner(ArrowPlacement arrows, float length, DimensionStyle style) =>
        arrows == ArrowPlacement.Inner || (arrows == ArrowPlacement.Auto && length >= MinInnerLength * style.ArrowLength);

    /// <summary> Place over the line, readable from below or, on a vertical line, from the right. </summary>
    private static TextPlacement TextOver(Vector2 middle, Vector2 direction, DimensionStyle style)
    {
        // the tolerance keeps a vertical text the same whatever the rounding
        if (direction.X < -1e-4f || (direction.X < 1e-4f && direction.Y > 0))
        {
            direction = -direction;
        }

        return new TextPlacement(middle + direction.Orthogonal() * style.TextGap, direction.Angle());
    }
}
