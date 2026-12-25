using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.TechnicalDrawing2D.Tests;

public class SheetLayoutTest
{
    private readonly SheetLayout _layout = new SheetLayout().Arrange(new Rect2(0, 0, 420, 320), columns: 4, rows: 3, border: 10);

    [Theory]
    [InlineData(11, 11, "A1")]
    [InlineData(250, 150, "B3")]
    [InlineData(409, 309, "C4")]
    [InlineData(5, 5, null)]
    [InlineData(415, 150, null)]
    public void ZoneAt(float x, float y, string? expected) => Assert.Equal(expected, _layout.ZoneAt(new Vector2(x, y)));

    [Fact]
    public void RowName_NoLettersLikeDigits()
    {
        var names = Enumerable.Range(0, SheetLayout.MaxRows).Select(SheetLayout.RowName).ToArray();

        Assert.Equal(24, names.Distinct().Count());
        Assert.DoesNotContain("I", names);
        Assert.DoesNotContain("O", names);
    }

    [Fact]
    public void Arrange_TooManyRows_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SheetLayout().Arrange(new Rect2(0, 0, 10, 10), 1, 25, 1));

    [Fact]
    public void Arrange_NoColumns_ThrowsAndKeepsSheet()
    {
        Assert.ThrowsAny<ArgumentException>(() => _layout.Arrange(new Rect2(0, 0, 10, 10), 0, 3, 1));

        Assert.Equal(new Rect2(0, 0, 420, 320), _layout.Area);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 15)]
    public void Arrange_SmallerThanBorders_FrameInside(float width, float height)
    {
        var area = new Rect2(5, 5, width, height);

        var frame = new SheetLayout().Arrange(area, 4, 3, border: 10).Zones.Area;

        Assert.True(frame.Size.X >= 0 && frame.Size.Y >= 0);
        Assert.True(area.Encloses(frame));
    }

    [Fact]
    public void AppendLines_BorderFrameAndMarks()
    {
        var multiline = _layout.AppendLines(Multiline.FourLineTypes());

        // two rectangles, and marks on both sides between 4 columns and 3 rows
        Assert.Equal(2 * 4 + 2 * 3 + 2 * 2, multiline.Segments);
        Assert.All(multiline.Points(), p => Assert.True(p.X is >= 0 and <= 420 && p.Y is >= 0 and <= 320));
    }
}
