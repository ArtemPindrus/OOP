namespace Project;

public class OldPrinter : ILogger {
    public void Log(string document) => Console.WriteLine($"[OldPrinter] {document}");
}
