using System.Collections;

namespace Project;

public sealed class SortedSequence<T> : IReadOnlyList<T> {
    private readonly List<T> _items;
    private readonly IComparer<T> _cmp;

    public int Count => _items.Count;

    public T this[int index] => _items[index];

    public SortedSequence(IComparer<T>? comparer = null) {
        _cmp = comparer ?? Comparer<T>.Default;
        _items = [];
    }

    public SortedSequence(IEnumerable<T> source, IComparer<T>? comparer = null) {
        ArgumentNullException.ThrowIfNull(source);

        _cmp = comparer ?? Comparer<T>.Default;
        _items = source.OrderBy(x => x, _cmp).ToList();
    }

    public void Add(T item) => _items.Insert(UpperBound(item), item);

    public void Remove(T item) {
        int i = LowerBound(item);

        if (i == _items.Count || _cmp.Compare(_items[i], item) != 0)
            throw new ArgumentException($"{item} not in list");

        _items.RemoveAt(i);
    }

    public bool TryRemove(T item) {
        int i = LowerBound(item);
        if (i == _items.Count || _cmp.Compare(_items[i], item) != 0) return false;
        _items.RemoveAt(i);

        return true;
    }

    public bool Contains(T item) {
        int i = LowerBound(item);

        return i < _items.Count && _cmp.Compare(_items[i], item) == 0;
    }

    public SortedSequence<T> Slice(int start, int length) {
        var part = new SortedSequence<T>(_cmp);
        part._items.AddRange(_items.GetRange(start, length));

        return part;
    }

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Return first index whose element is >= item.
    /// </summary>
    private int LowerBound(T item) {
        int lo = 0, hi = _items.Count;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (_cmp.Compare(_items[mid], item) < 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    /// <summary>
    /// Return first index whose element is > item.
    /// </summary>
    private int UpperBound(T item) {
        int lo = 0, hi = _items.Count;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (_cmp.Compare(_items[mid], item) <= 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}