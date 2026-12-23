namespace GodotSharpSome.Drawing2D.Tests;

public class TiledRectangleTest
{
    [Theory]
    [InlineData(1, 1, 4)]
    [InlineData(4, 1, 7)]
    [InlineData(4, 3, 9)]
    public void AppendTiledRectangle_EachLineOnce(int xCount, int yCount, int segments)
    {
        var multiline = new Multiline().AppendTiledRectangle(new(10, 10), new(50, 40), 30, xCount, yCount);

        Assert.Equal(segments, multiline.Segments);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, -1)]
    public void AppendTiledRectangle_NoTiles_AppendsNothing(int xCount, int yCount) =>
        Assert.Equal(0, new Multiline().AppendTiledRectangle(new(0, 0), new(1, 0), 1, xCount, yCount).Segments);

    [Theory]
    [InlineData(30)]
    [InlineData(-30)]
    public void TileVertices_CornerTiles_ReachVerticesOfRectangle(float height)
    {
        Vector2 vertex1 = new(10, 10), vertex2 = new(50, 40);
        var rectangle = new Vector2[4];
        Multiline.RectangleVertices(vertex1, vertex2, height, rectangle);
        var tile = new Vector2[4];

        Multiline.TileVertices(vertex1, vertex2, height, 4, 3, 0, 0, tile);
        Assert.True(tile[0].DistanceTo(rectangle[0]) < 0.001f);

        Multiline.TileVertices(vertex1, vertex2, height, 4, 3, 3, 2, tile);
        Assert.True(tile[2].DistanceTo(rectangle[2]) < 0.001f);
    }
}
