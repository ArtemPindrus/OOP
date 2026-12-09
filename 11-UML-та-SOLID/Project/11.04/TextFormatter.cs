using System.Globalization;

namespace Project;

public class TextFormatter : IFormatter {
    public string Format(ReportData d) =>
        string.Create(CultureInfo.InvariantCulture,
            $"Sum: {d.Sum:F2}\nAvg: {d.Avg:F2}");
}
