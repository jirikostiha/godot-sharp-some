using BenchmarkDotNet.Attributes;
using Godot;

namespace GodotSharpSome.Drawing2D.Benchmarks;

[MemoryDiagnoser]
public class TransformBenchmarks
{
    private const int LineCount = 100;

    private readonly Multiline _multiline = new(LineCount * 2 * 8);

    private void Reset()
    {
        _multiline.Clear();
        for (int i = 0; i < LineCount; i++)
            _multiline.AppendLine(new Vector2(i, 0), new Vector2(i, 10));
    }

    [Benchmark]
    public Multiline Rotate()
    {
        Reset();
        return _multiline.Rotate(Vector2.One, 0.3f);
    }

    [Benchmark]
    public Multiline RotateRepeated()
    {
        Reset();
        return _multiline.Rotate(Vector2.One, 0.3f, 6);
    }

    [Benchmark]
    public Multiline MirrorByPoints()
    {
        Reset();
        return _multiline.MirrorByPoints(Vector2.Zero, new Vector2(3, 7));
    }

    [Benchmark]
    public Multiline AppendRegularConvexPolygon()
    {
        _multiline.Clear();
        return _multiline.AppendRegularConvexPolygon(Vector2.Zero, 50, 64, 0.1f);
    }

    [Benchmark]
    public Vector2[] Points()
    {
        Reset();
        return _multiline.Points();
    }

    private readonly Vector2[] _positions = Enumerable.Range(0, 200).Select(i => new Vector2(i, i)).ToArray();

    private readonly List<Vector2> _target = new(400);

    [Benchmark]
    public IList<Vector2> AppendDots_Enumerable()
    {
        _target.Clear();
        return SolidLine.AppendDots(_target, _positions.Select(x => x));
    }

    [Benchmark]
    public IList<Vector2> AppendDots_Array()
    {
        _target.Clear();
        return SolidLine.AppendDots(_target, (IEnumerable<Vector2>)_positions);
    }

    [Benchmark]
    public IList<Vector2> AppendDots_Span()
    {
        _target.Clear();
        return SolidLine.AppendDots(_target, new ReadOnlySpan<Vector2>(_positions));
    }

    private readonly Multiline _other = new Multiline(2000).AppendDots(new ReadOnlySpan<Vector2>(
        Enumerable.Range(0, 1000).Select(i => new Vector2(i, 0)).ToArray()));

    [Benchmark]
    public Multiline Append()
    {
        _multiline.Clear();
        return _multiline.Append(_other);
    }

    [Benchmark]
    public int AsSpan()
    {
        Reset();
        return _multiline.AsSpan().Length;
    }
}
