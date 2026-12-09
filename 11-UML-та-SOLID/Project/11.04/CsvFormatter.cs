using System.Globalization;

namespace Project;

public class CsvFormatter : IFormatter {
    public string Format(ReportData d) =>
        string.Create(CultureInfo.InvariantCulture,
            $"metric,value\nsum,{d.Sum:F2}\navg,{d.Avg:F2}");
}
