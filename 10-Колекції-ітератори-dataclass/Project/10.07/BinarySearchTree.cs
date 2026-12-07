using System.Collections;

namespace Project;

public sealed class BinarySearchTree<T> : IEnumerable<T> {
    private sealed class Node {
        public T Value;
        public Node? Left, Right;
        public Node(T value) => Value = value;
    }

    private Node? _root;
    private readonly IComparer<T> _cmp;

    public int Count { get; private set; }

    public BinarySearchTree(IComparer<T>? comparer = null) => _cmp = comparer ?? Comparer<T>.Default;

    public BinarySearchTree(IEnumerable<T> source, IComparer<T>? comparer = null) : this(comparer) {
        ArgumentNullException.ThrowIfNull(source);

        foreach (var x in source) Insert(x);
    }

    public bool Insert(T value) {
        if (_root is null) {
            _root = new Node(value);
            Count = 1;
            return true;
        }

        var cur = _root;
        while (true) {
            int c = _cmp.Compare(value, cur.Value);
            if (c == 0) return false;
            if (c < 0) {
                if (cur.Left is null) { cur.Left = new Node(value); Count++; return true; }
                cur = cur.Left;
            } else {
                if (cur.Right is null) { cur.Right = new Node(value); Count++; return true; }
                cur = cur.Right;
            }
        }
    }

    public bool Contains(T value) {
        var cur = _root;

        while (cur is not null) {
            int c = _cmp.Compare(value, cur.Value);
            if (c == 0) return true;

            cur = c < 0 ? cur.Left : cur.Right;
        }
        return false;
    }

    public int Height() {
        if (_root is null) return 0;
        int h = 0;
        var level = new List<Node> { _root };

        while (level.Count > 0) {
            h++;
            var next = new List<Node>();
            foreach (var n in level) {
                if (n.Left is not null) next.Add(n.Left);
                if (n.Right is not null) next.Add(n.Right);
            }
            level = next;
        }

        return h;
    }

    public T Min() {
        if (_root is null) throw new InvalidOperationException("min() of an empty tree");

        var cur = _root;
        while (cur.Left is not null) cur = cur.Left;
        return cur.Value;
    }

    public T Max() {
        if (_root is null) throw new InvalidOperationException("max() of an empty tree");

        var cur = _root;
        while (cur.Right is not null) cur = cur.Right;
        return cur.Value;
    }

    public IEnumerator<T> GetEnumerator() => Walk(_root).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<T> Walk(Node? node) {
        if (node is null) yield break;
        foreach (var x in Walk(node.Left)) yield return x;
        yield return node.Value;
        foreach (var x in Walk(node.Right)) yield return x;
    }

    public IEnumerable<T> InOrderIterative() {
        var stack = new Stack<Node>();
        var cur = _root;
        while (cur is not null || stack.Count > 0) {
            while (cur is not null) { stack.Push(cur); cur = cur.Left; }
            cur = stack.Pop();
            yield return cur.Value;
            cur = cur.Right;
        }
    }
}