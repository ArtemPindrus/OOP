namespace Project.Tests;

public class RegularDiscountTests {
    [Fact]
    public void Apply_ReturnsSameAmount() {
        var discount = new RegularDiscount();
        var amount = 100m;

        var result = discount.Apply(amount);

        Assert.Equal(amount, result);
    }
}
