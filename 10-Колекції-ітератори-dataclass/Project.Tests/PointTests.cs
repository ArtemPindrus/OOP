namespace Project.Tests;

public class PointTests {
    [Fact]
    public void Comparions_are_correct() {
        Assert.True(new Point(0, 0) == new Point(0, 0));
        Assert.True(new Point(4, 0) < new Point(5, 0));
        Assert.True(new Point(10, 0) != new Point(-10, 0));
        Assert.True(new Point(5, 6) > new Point(5, 5));
    }
}