namespace Project;

public class ConfigException : Exception {
    public ConfigException(string message) : base(message) { }

    public ConfigException(string message, Exception cause) : base(message, cause) { }
}
