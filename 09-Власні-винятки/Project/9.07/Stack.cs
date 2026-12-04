namespace Project;

public class Stack<T> {
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Push(T item) => _items.Add(item);

    private static readonly Func<Stack<T>, T> _popContract =
        Contracts.Requires<Stack<T>, T>(s => s.PopCore(), s => s.Count > 0, "stack must not be empty");

    public T Pop() => _popContract(this);

    private T PopCore() {
        var item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
}
