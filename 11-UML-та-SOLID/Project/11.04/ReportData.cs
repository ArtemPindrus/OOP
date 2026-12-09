namespace Project;

public class ReportData {
    private readonly List<double> _values;

    public ReportData(IEnumerable<double> values) => _values = values.ToList();

    public double Sum => _values.Sum();
    public double Avg => _values.Count == 0 ? 0 : _values.Average();
}
