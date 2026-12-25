namespace GodotSharpSome.Drawing2D.Tests;

public class TextBoxShiftTest
{
    [Theory]
    [InlineData(HorizontalAlignment.Left, VerticalAlignment.Bottom, 0, 0)]
    [InlineData(HorizontalAlignment.Center, VerticalAlignment.Center, 0, -0.5f)]
    [InlineData(HorizontalAlignment.Right, VerticalAlignment.Top, -0.5f, 0)]
    public void VerticalText_HangsFromTheMiddleOfItsWidth(HorizontalAlignment horizontal, VerticalAlignment vertical, float x, float y) =>
        Assert.Equal(new Vector2(x, y), CanvasItemExtension.TextBoxShift(horizontal, vertical, TextServer.Orientation.Vertical));
}
