namespace Project;

public class ReportService {
    private readonly IFormatter _formatter;
    private readonly ISaver _saver;

    public ReportService(IFormatter formatter, ISaver saver) {
        _formatter = formatter;
        _saver = saver;
    }

    public void SaveReport(string name, ReportData data) {
        var content = _formatter.Format(data);
        _saver.Save(name, content);
    }
}
