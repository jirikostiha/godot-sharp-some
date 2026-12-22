using BenchmarkDotNet.Attributes;
using Godot;
using GodotSharpSome.Drawing2D;

namespace GodotSharpSome.Grids2D.Benchmarks;

[JsonExporterAttribute.FullCompressed]
[MemoryDiagnoser]
public class GridLayoutBenchmarks
{
    private readonly Rect2 _area = new(0, 0, 1000, 1000);
    private readonly GridLayout _layout = new();
    private readonly Multiline _multiline = Multiline.FourLineTypes();
    private float[] _weights = [];

    [Params(10, 100)]
    public int Lines { get; set; }

    [GlobalSetup]
    public void Setup() => _weights = Enumerable.Range(1, Lines).Select(i => (float)i).ToArray();

    [Benchmark]
    public GridLayout SetUniform() => _layout.SetUniform(_area, Lines, Lines);

    [Benchmark]
    public GridLayout SetWeighted() => _layout.SetWeighted(_area, _weights, _weights);

    [Benchmark]
    public Multiline SetUniform_AppendLines()
    {
        _layout.SetUniform(_area, Lines, Lines);
        _layout.AppendHorizontalLines(_multiline.Clear());

        return _layout.AppendVerticalLines(_multiline);
    }

    [Benchmark]
    public bool TryGetCell() => _layout.SetUniform(_area, Lines, Lines).TryGetCell(new Vector2(333, 777), out _);
}
