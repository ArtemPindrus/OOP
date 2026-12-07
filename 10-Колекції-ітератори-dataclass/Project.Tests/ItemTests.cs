namespace Project.Tests;

public class ItemTests {
    [Fact]
    public void Quantity_cannot_be_less_than_1() {
        ArgumentException ae = Assert.Throws<ArgumentException>(() => new Item("Test", 1.0m, 0));

        Assert.Equal("quantity", ae.ParamName);
    }

    [Fact]
    public void Price_cannot_be_negative() {
        Assert.ThrowsArgumentException<ArgumentOutOfRangeException>(() => new Item("Test", -1.0m, 1), "price");
    }
}