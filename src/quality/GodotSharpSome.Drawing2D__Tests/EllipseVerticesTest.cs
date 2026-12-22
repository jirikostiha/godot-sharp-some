namespace GodotSharpSome.Drawing2D.Tests;

public class EllipseVerticesTest
{
    [Fact]
    public void NoAngle_AxesAlongXAndY()
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        CanvasItemExtension.EllipseVertices(new Vector2(10, 20), 3, 2, 0, vertices);

        TestAssert.Near(new Vector2(13, 20), vertices[0]);
        TestAssert.Near(new Vector2(10, 22), vertices[1]);
        TestAssert.Near(new Vector2(7, 20), vertices[2]);
        TestAssert.Near(new Vector2(10, 18), vertices[3]);
    }

    [Fact]
    public void QuarterTurn_AxisARotatedToY()
    {
        Span<Vector2> vertices = stackalloc Vector2[4];
        CanvasItemExtension.EllipseVertices(Vector2.Zero, 3, 2, Mathf.Pi / 2, vertices);

        TestAssert.Near(new Vector2(0, 3), vertices[0]);
        TestAssert.Near(new Vector2(-2, 0), vertices[1]);
    }

    [Fact]
    public void AllVerticesOnEllipse()
    {
        const float a = 40, b = 15, angle = 0.7f;
        Span<Vector2> vertices = stackalloc Vector2[64];
        CanvasItemExtension.EllipseVertices(Vector2.One, a, b, angle, vertices);

        foreach (var vertex in vertices)
        {
            // back to the frame of the axes, where the ellipse is x²/a² + y²/b² = 1
            var local = (vertex - Vector2.One).Rotated(-angle);
            Assert.Equal(1d, local.X * local.X / (a * a) + local.Y * local.Y / (b * b), 4);
        }
    }

    [Fact]
    public void Arc_IncludesBothEnds()
    {
        Span<Vector2> vertices = stackalloc Vector2[3];
        CanvasItemExtension.EllipticArcVertices(new Vector2(10, 20), 3, 2, 0, 0, Mathf.Pi, vertices);

        TestAssert.Near(new Vector2(13, 20), vertices[0]);
        TestAssert.Near(new Vector2(10, 22), vertices[1]);
        TestAssert.Near(new Vector2(7, 20), vertices[2]);
    }

    [Fact]
    public void Arc_Rotated_SameAsEllipse()
    {
        Span<Vector2> ellipse = stackalloc Vector2[8];
        Span<Vector2> arc = stackalloc Vector2[8];
        CanvasItemExtension.EllipseVertices(Vector2.One, 40, 15, 0.7f, ellipse);
        CanvasItemExtension.EllipticArcVertices(Vector2.One, 40, 15, 0.7f, 0, 2 * Mathf.Pi * 7 / 8, arc);

        for (int i = 0; i < ellipse.Length; i++)
        {
            TestAssert.Near(ellipse[i], arc[i]);
        }
    }

    [Fact]
    public void Arc_SinglePoint_AtStart()
    {
        Span<Vector2> vertices = stackalloc Vector2[1];
        CanvasItemExtension.EllipticArcVertices(Vector2.Zero, 3, 2, 0, Mathf.Pi / 2, Mathf.Pi, vertices);

        TestAssert.Near(new Vector2(0, 2), vertices[0]);
    }
}
