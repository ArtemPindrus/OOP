namespace Project;

public sealed class Resource : IDisposable {
    private readonly string _name;
    private readonly List<string> _log;
    private bool _closed;

    public Resource(string name, List<string> log) {
        _name = name;
        _log = log;

        if (name.StartsWith("bad")) {
            log.Add($"open {name} failed");
            throw new IOException($"cannot open {name}");
        }

        log.Add($"open {name}");
    }

    public void Dispose()
    {
        if (_closed) return;

        _closed = true;
        _log.Add($"close {_name}");
    }
}
