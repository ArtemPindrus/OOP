namespace Project;

public static class Loader {
    public static int LoadPort(IDictionary<string, string> config) {
        int port;

        try {
            port = int.Parse(config["port"]);
        } catch (KeyNotFoundException e) {
            throw new ConfigException("missing 'port' setting", e);
        } catch (Exception e) when (e is FormatException or OverflowException) {
            throw new ConfigException("'port' must be an integer", e);
        }

        if (port is < 1 or > 65535)
            throw new ConfigException($"port {port} is out of range 1..65535");

        return port;
    }
}