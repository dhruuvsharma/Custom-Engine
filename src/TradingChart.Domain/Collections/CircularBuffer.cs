using System.Collections;

namespace TradingChart.Domain.Collections;

/// <summary>
/// Fixed-capacity ring buffer with O(1) append and O(1) indexed access.
/// Not thread-safe — callers must synchronise concurrent access.
/// </summary>
/// <typeparam name="T">Element type.</typeparam>
public sealed class CircularBuffer<T> : IReadOnlyList<T>
{
    private readonly T[] _buffer;
    private int _head;  // next write position
    private int _count;

    /// <summary>Initialises a new <see cref="CircularBuffer{T}"/> with the given capacity.</summary>
    public CircularBuffer(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _buffer = new T[capacity];
    }

    /// <inheritdoc/>
    public int Count => _count;

    /// <summary>Maximum number of elements before oldest are overwritten.</summary>
    public int Capacity => _buffer.Length;

    /// <summary>True when the buffer has reached its capacity.</summary>
    public bool IsFull => _count == _buffer.Length;

    /// <summary>Appends an item, overwriting the oldest if full.</summary>
    public void Add(T item)
    {
        _buffer[_head] = item;
        _head = (_head + 1) % _buffer.Length;
        if (_count < _buffer.Length) _count++;
    }

    /// <summary>Gets the element at <paramref name="index"/>, where 0 is the oldest item.</summary>
    public T this[int index]
    {
        get
        {
            if ((uint)index >= (uint)_count)
                throw new ArgumentOutOfRangeException(nameof(index));
            int start = IsFull ? _head : 0;
            return _buffer[(start + index) % _buffer.Length];
        }
    }

    /// <inheritdoc/>
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
