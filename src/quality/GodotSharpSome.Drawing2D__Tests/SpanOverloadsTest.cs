namespace GodotSharpSome.Drawing2D.Tests;

public class SpanOverloadsTest
{
    private static readonly Vector2[] s_positions = { new(1, 2), new(3, 4), new(5, 6) };

    [Fact]
    public void MultilineAppendDots_SpanArrayListEnumerable_SameResult()
    {
        var fromSpan = new Multiline().AppendDots(new ReadOnlySpan<Vector2>(s_positions)).Points();
        var fromArray = new Multiline().AppendDots(new List<Vector2>(s_positions).AsReadOnly()).Points();
        var fromList = new Multiline().AppendDots(new List<Vector2>(s_positions)).Points();
        var fromEnumerable = new Multiline().AppendDots(s_positions.Select(x => x)).Points();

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

        SolidLine.AppendDots(list, s_positions);
        SolidLine.AppendDots(other, s_positions);

        Assert.Equal(8, list.Count);
        Assert.Equal(list, other);
        Assert.Equal(new Vector2(3, 4) + SolidLine.s_dotOffset, list[5]);
    }

    [Fact]
    public void SolidLineAppendDots_EnumerableOfArray_SameAsSpan()
    {
        var fromSpan = new List<Vector2>();
        var fromEnumerable = new List<Vector2>();

        SolidLine.AppendDots(fromSpan, s_positions);
        SolidLine.AppendDots(fromEnumerable, new List<Vector2>(s_positions).AsReadOnly());

        Assert.Equal(fromSpan, fromEnumerable);
    }

    [Fact]
    public void AppendParallelLines_SpanArrayListCollection_SameResult()
    {
        float[] distances = { 1, 2, 3 };
        Vector2 a = Vector2.Zero, b = Vector2.Right * 10;

        var fromSpan = new Multiline().AppendParallelLines(a, b, new ReadOnlySpan<float>(distances)).Points();
        var fromArray = new Multiline().AppendParallelLines(a, b, (IList<float>)distances).Points();
        var fromList = new Multiline().AppendParallelLines(a, b, new List<float>(distances)).Points();
        var fromCollection = new Multiline().AppendParallelLines(a, b, new List<float>(distances).AsReadOnly()).Points();

        Assert.Equal(6, fromSpan.Length);
        Assert.Equal(fromSpan, fromArray);
        Assert.Equal(fromSpan, fromList);
        Assert.Equal(fromSpan, fromCollection);
    }

    [Fact]
    public void AppendParallelLinesAlong_SpanArrayListCollection_SameResult()
    {
        float[] distances = { 1, 2, 3 };
        Vector2 a = Vector2.Zero, b = Vector2.Right * 10, dir = Vector2.Down;

        var fromSpan = new Multiline().AppendParallelLinesAlong(a, b, dir, new ReadOnlySpan<float>(distances)).Points();
        var fromArray = new Multiline().AppendParallelLinesAlong(a, b, dir, (IList<float>)distances).Points();
        var fromList = new Multiline().AppendParallelLinesAlong(a, b, dir, new List<float>(distances)).Points();
        var fromCollection = new Multiline().AppendParallelLinesAlong(a, b, dir, new List<float>(distances).AsReadOnly()).Points();

        Assert.Equal(fromSpan, fromArray);
        Assert.Equal(fromSpan, fromList);
        Assert.Equal(fromSpan, fromCollection);
    }

    [Fact]
    public void Rotate_ListedAnglesArrayAndSpan_SameResult()
    {
        float[] angles = { 0.3f, 0.6f };
        Multiline New() => new Multiline().AppendLine(Vector2.Zero, Vector2.Right);

        var listed = New().Rotate(Vector2.One, 0.3f, 0.6f).Points();
        var array = New().Rotate(Vector2.One, angles).Points();
        var span = New().Rotate(Vector2.One, new ReadOnlySpan<float>(angles)).Points();
        var none = New().Rotate(Vector2.One).Points();

        Assert.Equal(6, listed.Length);
        Assert.Equal(listed, array);
        Assert.Equal(listed, span);
        Assert.Equal(2, none.Length);
    }

    [Fact]
    public void Rotate_AngleAndCount_IsStillRepetition()
    {
        var points = new Multiline().AppendLine(Vector2.Zero, Vector2.Right).Rotate(Vector2.One, 0.5f, 3).Points();

        Assert.Equal(8, points.Length);
    }

    [Fact]
    public void AppendVectors_ArrayListSpanEnumerable_SameResult()
    {
        var relative = new Multiline().AppendVectorsRelatively(Vector2.Zero, new ReadOnlySpan<Vector2>(s_positions)).Points();
        var absolute = new Multiline().AppendVectorsAbsolutely(Vector2.Zero, new ReadOnlySpan<Vector2>(s_positions)).Points();

        Assert.Equal(18, relative.Length);
        Assert.Equal(relative, new Multiline().AppendVectorsRelatively(Vector2.Zero, s_positions).Points());
        Assert.Equal(relative, new Multiline().AppendVectorsRelatively(Vector2.Zero, new List<Vector2>(s_positions)).Points());
        Assert.Equal(relative, new Multiline().AppendVectorsRelatively(Vector2.Zero, s_positions.Select(x => x)).Points());
        Assert.Equal(absolute, new Multiline().AppendVectorsAbsolutely(Vector2.Zero, s_positions).Points());
        Assert.Equal(absolute, new Multiline().AppendVectorsAbsolutely(Vector2.Zero, new List<Vector2>(s_positions)).Points());
        Assert.Equal(absolute, new Multiline().AppendVectorsAbsolutely(Vector2.Zero, s_positions.Select(x => x)).Points());
    }

    [Fact]
    public void SolidLineDots_ArrayListSpanCollection_SameResult()
    {
        var fromSpan = SolidLine.Dots(new ReadOnlySpan<Vector2>(s_positions));

        Assert.Equal(6, fromSpan.Length);
        Assert.Equal(fromSpan, SolidLine.Dots(s_positions));
        Assert.Equal(fromSpan, SolidLine.Dots(new List<Vector2>(s_positions)));
        Assert.Equal(fromSpan, SolidLine.Dots(new System.Collections.ObjectModel.Collection<Vector2>(s_positions)));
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
