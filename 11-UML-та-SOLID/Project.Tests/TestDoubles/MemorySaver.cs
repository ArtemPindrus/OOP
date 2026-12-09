namespace Project.Tests.TestDoubles;

public class MemorySaver : ISaver {
    public Dictionary<string, string> Files { get; } = new();
    public void Save(string name, string content) => Files[name] = content;
}