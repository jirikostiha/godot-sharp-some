namespace GodotSharpSome.Drawing2D.Tests;

public class SpanOverloadsTest
{
    private static readonly Vector2[] Positions = { new(1, 2), new(3, 4), new(5, 6) };

    [Fact]
    public void MultilineAppendDots_SpanArrayListEnumerable_SameResult()
    {
        var fromSpan = new Multiline().AppendDots(new ReadOnlySpan<Vector2>(Positions)).Points();
        var fromArray = new Multiline().AppendDots(new List<Vector2>(Positions).AsReadOnly()).Points();
        var fromList = new Multiline().AppendDots(new List<Vector2>(Positions)).Points();
        var fromEnumerable = new Multiline().AppendDots(Positions.Select(x => x)).Points();

        Assert.Equal(6, fromSpan.Length);
        Assert.Equal(fromSpan, fromArray);
        Assert.Equal(fromSpan, fromList);
        Assert.Equal(fromSpan, fromEnumerable);
    }

    [Fact]
    public void SolidLineAppendDots_SpanIntoListAndArrayBackedCollection_SameResult()
    {
        var list = new List<Vector2> { Vector2.Zero, Vector2.One };
        var other = new System.Collections.ObjectModel.Collection<Vector2> { Vector2.Zero, Vector2.One };

        SolidLine.AppendDots(list, Positions);
        SolidLine.AppendDots(other, Positions);

        Assert.Equal(8, list.Count);
        Assert.Equal(list, other);
        Assert.Equal(new Vector2(3, 4) + SolidLine.DotOffset, list[5]);
    }

    [Fact]
    public void SolidLineAppendDots_EnumerableOfArray_SameAsSpan()
    {
        var fromSpan = new List<Vector2>();
        var fromEnumerable = new List<Vector2>();

        SolidLine.AppendDots(fromSpan, Positions);
        SolidLine.AppendDots(fromEnumerable, new List<Vector2>(Positions).AsReadOnly());

        Assert.Equal(fromSpan, fromEnumerable);
    }

    [Fact]
    public void AppendParallelLines_SpanArrayList_SameResult()
    {
        float[] distances = { 1, 2, 3 };
        Vector2 a = Vector2.Zero, b = Vector2.Right * 10;

        var fromSpan = new Multiline().AppendParallelLines(a, b, new ReadOnlySpan<float>(distances)).Points();
        var fromArray = new Multiline().AppendParallelLines(a, b, (IList<float>)distances).Points();
        var fromList = new Multiline().AppendParallelLines(a, b, new List<float>(distances)).Points();

        Assert.Equal(6, fromSpan.Length);
        Assert.Equal(fromSpan, fromArray);
        Assert.Equal(fromSpan, fromList);
    }

    [Fact]
    public void AppendParallelLinesAlong_SpanArrayList_SameResult()
    {
        float[] distances = { 1, 2, 3 };
        Vector2 a = Vector2.Zero, b = Vector2.Right * 10, dir = Vector2.Down;

        var fromSpan = new Multiline().AppendParallelLinesAlong(a, b, dir, new ReadOnlySpan<float>(distances)).Points();
        var fromArray = new Multiline().AppendParallelLinesAlong(a, b, dir, (IList<float>)distances).Points();
        var fromList = new Multiline().AppendParallelLinesAlong(a, b, dir, new List<float>(distances)).Points();

        Assert.Equal(fromSpan, fromArray);
        Assert.Equal(fromSpan, fromList);
    }

    [Fact]
    public void Append_ListIntoList_CopiesOtherAndStaysSelfSafe()
    {
        var a = new Multiline().AppendLine(Vector2.Zero, Vector2.Right);
        var b = new Multiline().AppendLine(Vector2.Up, Vector2.One);

        Assert.Equal(4, a.Append(b).Points().Length);
        Assert.Equal(8, a.Append(a).Points().Length);
    }

    [Fact]
    public void Append_OtherNotAList_StillAppends()
    {
        var a = new Multiline(new List<Vector2> { Vector2.Zero, Vector2.Right });
        var b = new Multiline(new System.Collections.ObjectModel.Collection<Vector2> { Vector2.Up, Vector2.One });

        Assert.Equal(4, a.Append(b).Points().Length);
    }
}
