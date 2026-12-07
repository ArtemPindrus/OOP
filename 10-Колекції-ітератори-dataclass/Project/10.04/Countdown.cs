using System.Collections;

namespace Project;

public sealed class Countdown : IEnumerable<int> {
    private readonly int _n;
    public Countdown(int n) => _n = n;

    public IEnumerator<int> GetEnumerator() {
        for (int i = _n; i > 0; i--)
            yield return i;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}