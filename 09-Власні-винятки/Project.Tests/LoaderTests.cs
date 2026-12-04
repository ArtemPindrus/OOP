namespace Project.Tests;

public class LoaderTests {
    [Fact]
    public void Config_with_valid_port_passes() {
        var config = new Dictionary<string, string> { ["port"] = "8080" };

        var port = Loader.LoadPort(config);

        Assert.Equal(8080, port);
    }

    [Fact]
    public void Config_with_invalid_port_throws() {
        var config = new Dictionary<string, string> { ["port"] = "invalid" };

        var ex = Assert.Throws<ConfigException>(() => Loader.LoadPort(config));
        Assert.Equal("'port' must be an integer", ex.Message);
    }

    [Fact]
    public void Config_with_missing_port_throws() {
        var config = new Dictionary<string, string>();

        var ex = Assert.Throws<ConfigException>(() => Loader.LoadPort(config));
        Assert.Equal("missing 'port' setting", ex.Message);
    }
}