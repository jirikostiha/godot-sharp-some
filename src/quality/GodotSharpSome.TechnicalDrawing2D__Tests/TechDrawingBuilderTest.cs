namespace GodotSharpSome.TechnicalDrawing2D.Tests;

public class TechDrawingBuilderTest
{
    [Fact]
    public void Append_NoText_MeasuredValues()
    {
        var builder = new TechDrawingBuilder { Scale = 0.5f }
            .AppendLinearDimension(new(0, 0), new(30, 40))
            .AppendRadiusDimension(new(0, 0), 25, 0)
            .AppendDiameterDimension(new(0, 0), 25, 0)
            .AppendAngularDimension(new(0, 0), 50, Mathf.Pi / 2, 0);

        Assert.Equal(["25", "R12.5", "Ø25", "270°"], builder.Texts.Select(t => t.Text));
    }

    [Fact]
    public void Append_Text_InsteadOfValue()
    {
        var builder = new TechDrawingBuilder()
            .AppendLinearDimension(new(0, 0), new(30, 40), text: "a")
            .AppendLeader(new(0, 0), new(10, 10), "note");

        Assert.Equal(["a", "note"], builder.Texts.Select(t => t.Text));
    }

    [Fact]
    public void AppendLinear_AfterCenterMark_SolidLines()
    {
        var builder = new TechDrawingBuilder().AppendCenterMark(new(0, 0), 100);
        var segments = builder.Multiline.Segments;

        builder.AppendLinearDimension(new(0, 0), new(100, 0));

        Assert.True(segments > 2);
        Assert.Equal(7, builder.Multiline.Segments - segments);
    }

    [Fact]
    public void Clear_NothingLeft()
    {
        var builder = new TechDrawingBuilder().AppendLinearDimension(new(0, 0), new(30, 40)).Clear();

        Assert.Empty(builder.Texts);
        Assert.Equal(0, builder.Multiline.Segments);
    }
}
