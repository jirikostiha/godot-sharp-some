using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Graphs2D.Tests;

public class LayeredNetworkLayoutTest
{
    private static readonly Rect2 s_area = new(10, 20, 200, 100);

    [Fact]
    public void NodeCenter_LargestLayerToSides_OthersInEqualParts()
    {
        var layout = Arrange(100, 2, 3);

        // three nodes with spaces of the same width in 200, two layers in 100
        Assert.Equal(100 / 3f / 2, layout.NodeRadius, 0.001f);
        Assert.Equal(10 + layout.NodeRadius, layout.NodeCenter(1, 0).X, 0.001f);
        Assert.Equal(210 - layout.NodeRadius, layout.NodeCenter(1, 2).X, 0.001f);
        Assert.Equal(60, layout.NodeCenter(0, 0).X, 0.001f);
        Assert.Equal(20 + layout.NodeRadius, layout.NodeCenter(0, 0).Y, 0.001f);
        Assert.Equal(120 - layout.NodeRadius, layout.NodeCenter(1, 0).Y, 0.001f);
    }

    [Fact]
    public void NodeCenter_OneNode_MiddleOfArea()
    {
        var layout = Arrange(5, 1);

        Assert.Equal(5, layout.NodeRadius);
        Assert.Equal(s_area.GetCenter(), layout.NodeCenter(0, 0));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4, 4)]
    [InlineData(10, 6, 5, 8)]
    public void Arrange_AnySizes_NodesInAreaAndApart(params int[] sizes)
    {
        var layout = Arrange(1000, sizes);

        var centers = sizes.SelectMany((size, layer) => Enumerable.Range(0, size).Select(node => layout.NodeCenter(layer, node))).ToArray();
        Assert.All(centers, c => Assert.True(s_area.Grow(-layout.NodeRadius + 0.01f).HasPoint(c)));
        for (int i = 1; i < centers.Length; i++)
            Assert.True(centers[i].DistanceTo(centers[i - 1]) >= 4 * layout.NodeRadius - 0.01f);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0, 3)]
    [InlineData(20, 2, 3, 3, 1, 2)]
    public void AppendConnections_EachNodeWithNextLayer(int expected, params int[] sizes) =>
        Assert.Equal(expected, Arrange(10, sizes).AppendConnections(Multiline.FourLineTypes()).Segments);

    [Fact]
    public void Arrange_OnlyChangeIsReported()
    {
        var layout = new LayeredNetworkLayout();

        Assert.True(layout.Arrange(s_area, Layers(2, 3), 10));
        Assert.False(layout.Arrange(s_area, Layers(2, 3), 10));
        Assert.True(layout.Arrange(s_area, Layers(3, 2), 10));
        Assert.True(layout.Arrange(s_area, Layers(3, 2), 11));
        Assert.True(layout.Arrange(s_area.Grow(1), Layers(3, 2), 11));
        Assert.True(layout.Arrange(s_area.Grow(1), Layers(3), 11));
    }

    private static LayeredNetworkLayout Arrange(float maxNodeRadius, params int[] sizes)
    {
        var layout = new LayeredNetworkLayout();
        layout.Arrange(s_area, Layers(sizes), maxNodeRadius);

        return layout;
    }

    private static int[][] Layers(params int[] sizes) => sizes.Select(size => new int[size]).ToArray();
}
