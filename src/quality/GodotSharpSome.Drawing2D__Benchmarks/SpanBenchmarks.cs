using BenchmarkDotNet.Attributes;
using Godot;

namespace GodotSharpSome.Drawing2D.Benchmarks;

[MemoryDiagnoser]
public class SpanBenchmarks
{
    private readonly Multiline _multiline = new(4000);

    private readonly Vector2[] _vectors = Enumerable.Range(0, 20).Select(i => new Vector2(i, 20 - i)).ToArray();

    private readonly float[] _angles = { 0.3f, 0.6f };

    private void Reset()
    {
        _multiline.Clear();
        for (int i = 0; i < 20; i++)
            _multiline.AppendLine(new Vector2(i, 0), new Vector2(i, 10));
    }

    [Benchmark]
    public Multiline Rotate_ParamsLiteral()
    {
        Reset();
        return _multiline.Rotate(Vector2.One, 0.3f, 0.6f);
    }

    [Benchmark]
    public Multiline Rotate_Array()
    {
        Reset();
        return _multiline.Rotate(Vector2.One, _angles);
    }

    [Benchmark]
    public Multiline AppendVectorsRelatively_Array()
    {
        _multiline.Clear();
        return _multiline.AppendVectorsRelatively(Vector2.Zero, _vectors);
    }

    [Benchmark]
    public Multiline AppendVectorsAbsolutely_Array()
    {
        _multiline.Clear();
        return _multiline.AppendVectorsAbsolutely(Vector2.Zero, _vectors);
    }

    [Benchmark]
    public Vector2[] SolidLineDots_Array() => SolidLine.Dots(_vectors);
}
