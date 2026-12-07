namespace Project.Tests;

public class MoneyTests {
    [Fact]
    public void Is_hashable() {
        var money1 = new Money(10, "USD");
        var money2 = new Money(10, "USD");
        var money3 = new Money(20, "USD");

        Assert.Equal(money1.GetHashCode(), money2.GetHashCode());
        Assert.NotEqual(money1.GetHashCode(), money3.GetHashCode());
    }
}