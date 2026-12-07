using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Project;

public sealed class Inventory : IDictionary<string, int>, IReadOnlyDictionary<string, int> {
    private readonly Dictionary<string, int> _data = [];

    public int this[string sku] {
        get => _data[sku];
        set { Check(sku, value); _data[sku] = value; }
    }

    public int Count => _data.Count;

    public bool IsReadOnly => false;

    public ICollection<string> Keys => _data.Keys;
    public ICollection<int> Values => _data.Values;
    IEnumerable<string> IReadOnlyDictionary<string, int>.Keys => _data.Keys;
    IEnumerable<int> IReadOnlyDictionary<string, int>.Values => _data.Values;

    public Inventory() { }
    public Inventory(IEnumerable<KeyValuePair<string, int>> items) => this.Update(items);

    public bool Remove(string sku) => _data.Remove(sku);
    public IEnumerator<KeyValuePair<string, int>> GetEnumerator() => _data.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(string sku, int quantity) {
        Check(sku, quantity);
        _data.Add(sku, quantity);
    }

    public void Add(KeyValuePair<string, int> item) => Add(item.Key, item.Value);
    public void Clear() => _data.Clear();
    public bool ContainsKey(string sku) => _data.ContainsKey(sku);
    public bool Contains(KeyValuePair<string, int> item) =>
        ((ICollection<KeyValuePair<string, int>>)_data).Contains(item);
    public void CopyTo(KeyValuePair<string, int>[] array, int arrayIndex) =>
        ((ICollection<KeyValuePair<string, int>>)_data).CopyTo(array, arrayIndex);
    public bool Remove(KeyValuePair<string, int> item) =>
        ((ICollection<KeyValuePair<string, int>>)_data).Remove(item);
    public bool TryGetValue(string sku, [MaybeNullWhen(false)] out int quantity) =>
        _data.TryGetValue(sku, out quantity);
    

    public long Total() => _data.Values.Sum(q => (long)q);

    public override bool Equals(object? obj) =>
        obj is IDictionary<string, int> other
        && Count == other.Count
        && _data.All(kv => other.TryGetValue(kv.Key, out var v) && v == kv.Value);

    public override int GetHashCode() =>
        throw new NotSupportedException("Inventory is mutable and unhashable");

    private static void Check(string sku, int quantity) {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU must not be empty", nameof(sku));

        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 0);
    }
}