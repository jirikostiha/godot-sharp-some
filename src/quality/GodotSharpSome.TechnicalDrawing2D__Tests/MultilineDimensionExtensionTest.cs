using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.TechnicalDrawing2D.Tests;

public class MultilineDimensionExtensionTest
{
    private static readonly DimensionStyle s_style = new() { ArrowLength = 10, ExtensionGap = 2, ExtensionOverhang = 4, TextGap = 3 };

    [Theory]
    [InlineData(20, -20)]
    [InlineData(-20, 20)]
    public void Linear_SideByDistance(float distance, float y)
    {
        var multiline = Multiline.FourLineTypes();

        var text = multiline.AppendLinearDimension(new(0, 0), new(100, 0), distance, s_style);

        // two extension lines, the dimension line and two heads of two lines
        Assert.Equal(7, multiline.Segments);
        var points = multiline.Points();
        AssertNear(new(0, Math.Sign(y) * 2), points[0]);
        AssertNear(new(0, Math.Sign(y) * 24), points[1]);
        AssertNear(new(0, y), points[4]);
        AssertNear(new(100, y), points[5]);
        AssertNear(new(50, y - 3), text.Position);
        Assert.Equal(0, text.Angle, 0.001f);
    }

    [Theory]
    [InlineData(30, ArrowPlacement.Auto, 30)]
    [InlineData(29, ArrowPlacement.Auto, 69)]
    [InlineData(29, ArrowPlacement.Inner, 29)]
    [InlineData(100, ArrowPlacement.Outer, 140)]
    public void Linear_ArrowPlacement_LengthOfLine(float length, ArrowPlacement arrows, float expected)
    {
        var multiline = Multiline.FourLineTypes();

        multiline.AppendLinearDimension(new(0, 0), new(length, 0), distance: 0, s_style, arrows);

        var points = multiline.Points();
        Assert.Equal(expected, points[0].DistanceTo(points[1]), 0.001f);
        // the heads touch the measured points
        Assert.Contains(points[2..], p => p.IsEqualApprox(Vector2.Zero));
        Assert.Contains(points[2..], p => p.IsEqualApprox(new Vector2(length, 0)));
    }

    [Theory]
    [InlineData(100, 0, 0)]
    [InlineData(-100, 0, 0)]
    [InlineData(0, 100, -90)]
    [InlineData(0, -100, -90)]
    [InlineData(100, 100, 45)]
    [InlineData(-100, -100, 45)]
    [InlineData(-100, 100, -45)]
    public void Linear_AnyDirection_TextNotUpsideDown(float x, float y, float expectedDegrees)
    {
        var text = Multiline.FourLineTypes().AppendLinearDimension(new(0, 0), new(x, y), 10, s_style);

        Assert.Equal(expectedDegrees, Mathf.RadToDeg(text.Angle), 0.01f);
    }

    [Fact]
    public void Radius_ArrowFromCenterToCircle()
    {
        var multiline = Multiline.FourLineTypes();

        var text = multiline.AppendRadiusDimension(new(10, 10), 50, 0, s_style);

        Assert.Equal(3, multiline.Segments);
        AssertNear(new(10, 10), multiline.Points()[0]);
        AssertNear(new(60, 10), multiline.Points()[1]);
        AssertNear(new(35, 7), text.Position);
    }

    [Fact]
    public void Diameter_AcrossCenter()
    {
        var multiline = Multiline.FourLineTypes();

        multiline.AppendDiameterDimension(new(10, 10), 50, 0, s_style);

        Assert.Equal(5, multiline.Segments);
        AssertNear(new(-40, 10), multiline.Points()[0]);
        AssertNear(new(60, 10), multiline.Points()[1]);
    }

    [Theory]
    [InlineData(0, 90)]
    [InlineData(-90, 0)]
    [InlineData(270, 30)]
    public void Angular_InnerHeads_EndsOfArc(float start, float end)
    {
        var multiline = Multiline.FourLineTypes();
        var (startAngle, endAngle) = (Mathf.DegToRad(start), Mathf.DegToRad(end));

        multiline.AppendAngularDimension(Vector2.Zero, 100, startAngle, endAngle, s_style);

        // the last eight points are the heads, each of two lines from its top
        var points = multiline.Points();
        AssertNear(Vector2.FromAngle(startAngle) * 100, points[0]);
        AssertNear(Vector2.FromAngle(startAngle) * 100, points[^8]);
        AssertNear(Vector2.FromAngle(endAngle) * 100, points[^4]);
        var middle = Vector2.FromAngle(startAngle + MultilineDimensionExtension.Sweep(startAngle, endAngle) / 2) * 100;
        Assert.True(points[^7].DistanceTo(middle) < points[^8].DistanceTo(middle));
        Assert.True(points[^3].DistanceTo(middle) < points[^4].DistanceTo(middle));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 360, 360)]
    [InlineData(17, 377, 360)]
    [InlineData(-90, 0, 90)]
    [InlineData(270, 30, 120)]
    public void Sweep(float start, float end, float expected) =>
        Assert.Equal(expected, Mathf.RadToDeg(MultilineDimensionExtension.Sweep(Mathf.DegToRad(start), Mathf.DegToRad(end))), 0.01f);

    [Fact]
    public void Angular_NoRoom_ArcLongerThanAngle()
    {
        var multiline = Multiline.FourLineTypes();

        multiline.AppendAngularDimension(Vector2.Zero, 100, 0, 0.1f, s_style);

        AssertNear(Vector2.FromAngle(-0.2f) * 100, multiline.Points()[0]);
    }

    [Theory]
    [InlineData(50, 63, HorizontalAlignment.Left)]
    [InlineData(-50, -63, HorizontalAlignment.Right)]
    public void Leader_TextAwayFromTarget(float elbowX, float textX, HorizontalAlignment alignment)
    {
        var text = Multiline.FourLineTypes().AppendLeader(Vector2.Zero, new(elbowX, -30), s_style);

        Assert.Equal(new TextPlacement(new(textX, -30), 0, alignment, VerticalAlignment.Center), text);
    }

    private static void AssertNear(Vector2 expected, Vector2 actual) =>
        Assert.True(expected.DistanceTo(actual) < 0.01f, $"{expected} {actual}");
}
