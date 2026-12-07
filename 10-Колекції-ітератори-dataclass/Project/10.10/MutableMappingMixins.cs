namespace Project;

public static class MutableMappingMixins {
    /// <summary>
    /// Get value at a key and remove the kv-pair.
    /// </summary>
    /// <typeparam name="TK">Key type.</typeparam>
    /// <typeparam name="TV">Value type.</typeparam>
    /// <returns>Value at key.</returns>
    /// <exception cref="KeyNotFoundException"></exception>
    public static TV Pop<TK, TV>(this IDictionary<TK, TV> dict, TK key) {
        if (!dict.TryGetValue(key, out var value))
            throw new KeyNotFoundException($"{key}");

        dict.Remove(key);

        return value;
    }

    /// <summary>
    /// Try to get value at key, otherwise return default for TV. Then remove the kv-pair.
    /// </summary>
    public static TV? PopOrDefault<TK, TV>(this IDictionary<TK, TV> dict, TK key) {
        if (!dict.TryGetValue(key, out var value)) return default;

        dict.Remove(key);

        return value;
    }

    public static TV? GetOrDefault<TK, TV>(this IDictionary<TK, TV> d, TK key) =>
        d.TryGetValue(key, out var value) ? value : default;

    public static TV SetDefault<TK, TV>(this IDictionary<TK, TV> d, TK key, TV defaultValue) {
        if (d.TryGetValue(key, out var value)) return value;
        d[key] = defaultValue;          // goes through the validating indexer
        return defaultValue;
    }

    public static void Update<TK, TV>(this IDictionary<TK, TV> dict, IEnumerable<KeyValuePair<TK, TV>> other) {
        foreach (var (key, value) in other.ToList())
            dict[key] = value;
    }
}
