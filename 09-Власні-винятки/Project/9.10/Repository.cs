using System.Collections;

namespace Project;

public class Repository<T> : IEnumerable<T> {
    private readonly Dictionary<int, T> _items;
    public Repository(Dictionary<int, T> items) => _items = items.ToDictionary(); // defensive copy

    public T Get(int id)
        => _items.TryGetValue(id, out var user) ? user : throw new NotFoundException(id);

    public IEnumerator<T> GetEnumerator() => _items.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
