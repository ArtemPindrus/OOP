using System.Collections;

namespace Project;

public sealed class Fibonacci : IEnumerable<long>, IEnumerator<long> {
    private readonly int _maxIterations;
    private int _produced;
    private long _a = 0, _b = 1;

    public Fibonacci(int maxIterations) {
        if (maxIterations < 0 || maxIterations > 92) throw new ArgumentOutOfRangeException(nameof(maxIterations), "n must be [0;92");
        _maxIterations = maxIterations;
    }

    public long Current { get; private set; }
    object IEnumerator.Current => Current;

    public bool MoveNext() {
        if (_produced >= _maxIterations) return false;

        Current = _a;
        (_a, _b) = (_b, _a + _b);
        _produced++;

        return true;
    }

    public void Reset() => throw new NotSupportedException("An iterator cannot be rewound");
    public void Dispose() { }

    public IEnumerator<long> GetEnumerator() => this;
    IEnumerator IEnumerable.GetEnumerator() => this;
}
