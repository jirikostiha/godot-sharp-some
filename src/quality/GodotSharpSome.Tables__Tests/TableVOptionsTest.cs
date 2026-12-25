namespace GodotSharpSome.Tables.Tests;

public class TableVOptionsTest
{
    [Theory]
    [InlineData(-1)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void Sizes_NegativeOrNotFinite_Throw(float size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TableVOptions { TextMargin = size });
        Assert.Throws<ArgumentOutOfRangeException>(() => new TableColumnVOptions { MinWidth = size });
    }
}
