using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;

namespace GodotSharpSome.Drawing2D;

/// <summary> Points appended to a list through a span, so that a point costs no call through the list interface. </summary>
/// <remarks>
/// Into a <see cref="List{T}"/> the points are written in place; any other list gets them from a rented buffer on completion.
/// The capacity is the most points that may be appended, not the count that will be; it must not be exceeded.
/// </remarks>
internal ref struct PointSink
{
    private readonly IList<Vector2> _points;
    private readonly List<Vector2>? _list;
    private readonly int _start;
    private readonly Vector2[]? _rented;
    private readonly Span<Vector2> _target;
    private int _count;

    public PointSink(IList<Vector2> points, int capacity)
    {
        _points = points;
        if (points is List<Vector2> list)
        {
            _list = list;
            _start = list.Count;
            CollectionsMarshal.SetCount(list, _start + capacity);
            _target = CollectionsMarshal.AsSpan(list).Slice(_start);
        }
        else
        {
            _rented = ArrayPool<Vector2>.Shared.Rent(capacity);
            _target = _rented;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(Vector2 point) => _target[_count++] = point;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddDot(Vector2 position)
    {
        _target[_count++] = position;
        _target[_count++] = position + SolidLine.s_dotOffset;
    }

    /// <summary> Leave the list with the points appended, and no more. </summary>
    public readonly void Complete()
    {
        if (_list is not null)
        {
            CollectionsMarshal.SetCount(_list, _start + _count);
            return;
        }

        for (int i = 0; i < _count; i++)
            _points.Add(_target[i]);

        ArrayPool<Vector2>.Shared.Return(_rented!);
    }
}
