namespace Project;

public class MultiFunction : ILogger, IScanner, IFaxSender {
    public void Log(string document) => Console.WriteLine($"[MFP] print: {document}");
    public string Scan() => "scanned page";
    public void Fax(string document, string number) =>
        Console.WriteLine($"[MFP] fax to {number}: {document}");
}