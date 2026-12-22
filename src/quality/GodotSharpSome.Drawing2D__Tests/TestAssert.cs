namespace GodotSharpSome.Drawing2D.Tests;

internal static class TestAssert
{
    /// <summary> Assert the vectors equal to four decimal places. </summary>
    public static void Near(Vector2 expected, Vector2 actual)
    {
        Assert.Equal(expected.X, actual.X, 4);
        Assert.Equal(expected.Y, actual.Y, 4);
    }
}
