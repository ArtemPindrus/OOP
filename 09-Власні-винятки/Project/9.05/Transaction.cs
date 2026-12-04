namespace Project;

public sealed class Transaction : IDisposable {
    private readonly Database _db;
    private readonly Dictionary<string, object?> _snapshot;
    private bool _committed;

    public Transaction(Database db) {
        _db = db;
        _snapshot = new Dictionary<string, object?>(db.Data);
    }

    public void Commit() => _committed = true;

    public void Dispose() {
        if (_committed) return;

        Rollback();
    }

    public void Rollback() {
        _db.Data.Clear();
        foreach (var (k, v) in _snapshot)
            _db.Data[k] = v;
    }

    public static void Run(Database db, Action<Database> body) {
        using var tx = new Transaction(db);
        body(db);
        tx.Commit();
    }
}