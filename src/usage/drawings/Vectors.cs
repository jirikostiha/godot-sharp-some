using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GodotSharpSome.Drawing2D.Examples;

public partial class Vectors : ExampleNodeBase
{
    private const float DistanceInterpolationDelta = 2;

    private Multiline _multiline = new();

    private readonly List<Vector2> _vectors;
    private readonly List<Vector2> _targetVectors;

    // buffer of the vectors ordered by angle, so that drawing allocates nothing
    private readonly Vector2[] _orderedVectors;

    public Vectors()
    {
        _vectors = new List<Vector2>
        {
            new Vector2(40, 40),
            new Vector2(30, 60),
            new Vector2(60, 20),
            new Vector2(40, -40),
            new Vector2(0, 30),
            new Vector2(-30, 20),
            new Vector2(-20, -50),
        };

        _orderedVectors = new Vector2[_vectors.Count];
        _targetVectors = new List<Vector2>(_vectors.Count / 2);
        for (int i = 0; i < _vectors.Count / 2; i++)
            _targetVectors.Add(_vectors[i]);
    }

    protected override void NextState(double delta)
    {
        for (int i = 0; i < _vectors.Count; i++)
        {
            if (i < _vectors.Count / 2) // position interpolations
            {
                if (_vectors[i].DistanceTo(_targetVectors[i]) <= DistanceInterpolationDelta)
                {
                    if (_vectors[i] == _targetVectors[i])
                        _targetVectors[i] = NextVectorBetween(new Vector2(-80, -80), new Vector2(80, 80));
                    else
                        _vectors[i] = _targetVectors[i];
                }
                _vectors[i] += _vectors[i].DirectionTo(_targetVectors[i]) * DistanceInterpolationDelta;
            }
            else // rotation interpolations
            {
                _vectors[i] = _vectors[i].Rotated(NextFloat(0, i % 2 == 0 ? 0.01f : -0.02f));
            }
        }
    }

    public override void _Draw()
    {
        // I
        DrawMultiline(
            _multiline.Clear().AppendVectorsAbsolutely(new Vector2(100, 200), _vectors).AsSpan(),
            LineColor, 1, true);

        // II
        DrawVectorSummation(new Vector2(300, Size.Y / 2), CollectionsMarshal.AsSpan(_vectors));

        // III
        DrawVectorSummation(new Vector2(500, Size.Y / 2), OrderedVectors());
    }

    private void DrawVectorSummation(Vector2 center, ReadOnlySpan<Vector2> vectors)
    {
        var origin = ChainOrigin(center, vectors, out var sum);
        DrawMultiline(
            _multiline.Clear().AppendVectorsRelatively(origin, vectors).AsSpan(),
            LineColor, 1, true);

        DrawMultiline(
            _multiline.Clear().AppendArrow(origin, origin + sum).AsSpan(),
            LineColor2, 1, true);
    }

    private Vector2[] OrderedVectors()
    {
        _vectors.CopyTo(_orderedVectors);
        Array.Sort(_orderedVectors, static (a, b) => a.Angle().CompareTo(b.Angle()));

        return _orderedVectors;
    }

    /// <summary> Origin of the chain of the vectors that puts the middle of its bounds on the center, so that the chain stays inside the example. </summary>
    private static Vector2 ChainOrigin(Vector2 center, ReadOnlySpan<Vector2> vectors, out Vector2 sum)
    {
        Vector2 min = Vector2.Zero, max = Vector2.Zero;
        sum = Vector2.Zero;
        foreach (var vector in vectors)
        {
            sum += vector;
            min = min.Min(sum);
            max = max.Max(sum);
        }

        return center - (min + max) / 2;
    }
}
