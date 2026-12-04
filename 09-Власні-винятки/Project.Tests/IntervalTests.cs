namespace Project.Tests;

public class IntervalTests {
    [Fact]
    public void Cant_set_Low_higher_than_High() {
        Assert.Throws<InvariantException>(() => new Interval(10, 9));
    }

    [Fact]
    public void Can_set_Low_lower_than_High() {
        Interval sut = new(9, 10);

        Assert.Equal(9, sut.Low);
        Assert.Equal(10, sut.High);
    }

    [Fact]
    public void Widen_changes_Low_and_High_correctly() {
        Interval sut = new(10, 10);

        sut.Widen(5);

        Assert.Equal(5, sut.Low);
        Assert.Equal(15, sut.High);
    }
}