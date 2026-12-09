using Moq;
using Project.Tests.TestDoubles;

namespace Project.Tests;

public class ReportServiceTests {
    [Fact]
    public void Stores_formatted_report() {
        var formatterMock = new Mock<IFormatter>();
        var saverMock = new MemorySaver();
        var reportService = new ReportService(formatterMock.Object, saverMock);
        var reportData = new ReportData([1, 2, 3]);
        var formattedContent = "Formatted Report";
        formatterMock.Setup(f => f.Format(reportData)).Returns(formattedContent);

        reportService.SaveReport("Report1", reportData);

        Assert.Single(saverMock.Files);
        Assert.Contains(new KeyValuePair<string, string>("Report1", formattedContent), saverMock.Files);
    }
}