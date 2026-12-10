namespace GodotSharpSome.Drawing2D.Tests;

public class SegmentedLineHelperTest
{
    [Fact]
    public void FlexibleTail_MoreRepetitionsThanFixedPartsFit_CountLimited()
    {
        var dash = 1f;

        var count = SegmentedLineHelper.AdaptSubinterval2(58, 20, ref dash);

        Assert.Equal(2, count);
        Assert.Equal(6, dash, 4);
    }

    [Fact]
    public void FlexibleTail_ShorterThanFixedPart_OneDashWholeLength()
    {
        var dash = 1f;

        var count = SegmentedLineHelper.AdaptSubinterval2(15, 21, ref dash);

        Assert.Equal(0, count);
        Assert.Equal(15, dash, 4);
    }

    [Fact]
    public void FixedTail_NoRoomForSpace_NoRepetition()
    {
        var space = 0.5f;

        var count = SegmentedLineHelper.AdaptSubinterval(1.2f, 1, ref space);

        Assert.Equal(0, count);
    }

    [Fact]
    public void Closed_MoreRepetitionsThanFixedPartsFit_CountLimited()
    {
        var dash = 0.1f;

        var count = SegmentedLineHelper.AdaptClosedSubinterval(29.5f, 10, ref dash);

        Assert.Equal(2, count);
        Assert.Equal(4.75f, dash, 4);
    }

    [Fact]
    public void DashDotted_ShortLine_NoPointBeforeStart()
    {
        var points = DashDottedLine.AppendLine(new List<Vector2>(), Vector2.Zero, new Vector2(58, 0), spaceLength: 9.5f, dashLength: 1);

        Assert.All(points, p => Assert.InRange(p.X, 0, 58));
    }
}
