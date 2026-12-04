namespace Project.Tests;

public class ResourceTests {
    [Fact]
    public void Constructor_WithValidName_OpensResourceSuccessfully() {
        var log = new List<string>();

        var resource = new Resource("data.txt", log);

        Assert.Contains("open data.txt", log);
        Assert.Single(log);
    }

    [Fact]
    public void Constructor_WithBadNamePrefix_ThrowsIOException() {
        var log = new List<string>();

        var exception = Assert.Throws<IOException>(() => new Resource("bad_file.txt", log));
        Assert.Equal("cannot open bad_file.txt", exception.Message);
        Assert.Contains("open bad_file.txt failed", log);
    }

    [Fact]
    public void Dispose_ClosesResourceAndLogsIt() {
        var log = new List<string>();
        var resource = new Resource("config.json", log);
        log.Clear();

        resource.Dispose();

        Assert.Single(log);
        Assert.Equal("close config.json", log[0]);
    }

    [Fact]
    public void Dispose_CalledMultipleTimes_IdempotentBehavior() {
        var log = new List<string>();
        var resource = new Resource("settings.xml", log);
        log.Clear();

        resource.Dispose();
        resource.Dispose();
        resource.Dispose();

        Assert.Single(log);
        Assert.Equal("close settings.xml", log[0]);
    }
}
