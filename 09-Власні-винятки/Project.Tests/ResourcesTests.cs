namespace Project.Tests;

public class ResourcesTests {
    [Fact]
    public void Opened_ReturnsDisposable() {
        var log = new List<string>();

        var closable = Resources.Opened("resource1", log);

        Assert.NotNull(closable);
        Assert.IsAssignableFrom<IDisposable>(closable);
    }

    [Fact]
    public void Opened_LogsOpenAndCloseOnDispose() {
        var log = new List<string>();

        var closable = Resources.Opened("database", log);
        closable.Dispose();

        Assert.Equal(2, log.Count);
        Assert.Equal("open database", log[0]);
        Assert.Equal("close database", log[1]);
    }

    [Fact]
    public void Opened_MultipleResources_LogsCorrectSequence() {
        var log = new List<string>();

        using (var res1 = Resources.Opened("file1", log)) {
            using (var res2 = Resources.Opened("file2", log)) {
            } 
        }

        Assert.Equal(4, log.Count);
        Assert.Equal("open file1", log[0]);
        Assert.Equal("open file2", log[1]);
        Assert.Equal("close file2", log[2]);
        Assert.Equal("close file1", log[3]);
    }
}