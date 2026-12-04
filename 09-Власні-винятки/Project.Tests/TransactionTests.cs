namespace Project.Tests;

public class TransactionTests {
    [Fact]
    public void Rollback_restores_original_state() {
        var db = new Database();
        db.Data["key"] = "value";

        using (var tx = new Transaction(db)) {
            db.Data["key"] = "modified";
            tx.Rollback();
        }

        Assert.Single(db.Data);
        Assert.Equal("value", db.Data["key"]);
    }

    [Fact]
    public void Commit_preserves_changes() {
        var db = new Database();
        db.Data["key"] = "value";

        using (var tx = new Transaction(db)) {
            db.Data["key"] = "modified";
            tx.Commit();
        }

        Assert.Single(db.Data);
        Assert.Equal("modified", db.Data["key"]);
    }
}