namespace Project.Tests;

public class PriceCalculator_NewTests {
    [Fact]
    public void Price_returns_discounted_price_for_known_client_kind() {
        var discounts = new List<IDiscount> { new StudentDiscount(), new VipDiscount() };
        var calculator = new PriceCalculator_New(discounts);
        var studentPrice = calculator.Price("student", 100m);

        var vipPrice = calculator.Price("vip", 100m);

        Assert.Equal(90m, studentPrice);
        Assert.Equal(80m, vipPrice);
    }

    [Fact]
    public void Price_throws_argument_exception_for_unknown_client_kind() {
        var discounts = new List<IDiscount> { new StudentDiscount(), new VipDiscount() };
        var calculator = new PriceCalculator_New(discounts);

        Assert.Throws<ArgumentException>(() => calculator.Price("unknown", 100m));
    }
}