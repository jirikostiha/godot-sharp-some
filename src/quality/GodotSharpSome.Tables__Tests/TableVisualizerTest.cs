namespace GodotSharpSome.Tables.Tests;

public class TableVisualizerTest
{
    [Fact]
    public void VOptions_Null_Throws()
    {
        var visualizer = new TableVisualizer(null!);

        Assert.Throws<ArgumentNullException>(() => visualizer.VOptions = null!);
    }
}
