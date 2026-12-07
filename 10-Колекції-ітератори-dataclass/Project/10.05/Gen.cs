namespace Project;

public static class Gen {
    public static IEnumerable<T[]> Chunks<T>(IEnumerable<T> seq, int n) {
        ArgumentNullException.ThrowIfNull(seq);
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        return ChunksImpl(seq, n);
    }

    private static IEnumerable<T[]> ChunksImpl<T>(IEnumerable<T> seq, int n) {
        var buf = new List<T>(n);

        foreach (var item in seq) {
            buf.Add(item);
            if (buf.Count == n) {
                yield return buf.ToArray();
                buf.Clear();
            }
        }

        if (buf.Count > 0)
            yield return buf.ToArray();
    }

    public static IEnumerable<T[]> Windows<T>(IEnumerable<T> seq, int k) {
        ArgumentNullException.ThrowIfNull(seq);
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        return WindowsImpl(seq, k);
    }

    private static IEnumerable<T[]> WindowsImpl<T>(IEnumerable<T> seq, int k) {
        var window = new Queue<T>(k);

        foreach (var item in seq) {
            if (window.Count == k) window.Dequeue();

            window.Enqueue(item);
            if (window.Count == k)
                yield return window.ToArray();
        }
    }

    public static IEnumerable<T> Take<T>(IEnumerable<T> source, int n) {
        ArgumentNullException.ThrowIfNull(source);

        return TakeImpl(source, n);
    }

    private static IEnumerable<T> TakeImpl<T>(IEnumerable<T> source, int n) {
        if (n <= 0) yield break;
        int i = 0;

        foreach (var item in source) {
            yield return item;
            if (++i >= n) yield break;
        }
    }

    public static IEnumerable<long> Primes() {
        var composites = new Dictionary<long, List<long>>();

        for (long n = 2; ; n++) {
            if (composites.Remove(n, out var factors)) {
                foreach (var p in factors) {
                    long next = n + p;
                    if (!composites.TryGetValue(next, out var list))
                        composites[next] = list = [];
                    list.Add(p);
                }
            } else {
                yield return n;
                composites[n * n] = [n];
            }
        }
    }
}