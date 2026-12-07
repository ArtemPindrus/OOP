namespace Project.Tests;

public class CartTests {
    [Fact]
    public void Dont_share_lists() {
        var cart1 = new Cart();
        var cart2 = new Cart();

        Assert.NotSame(cart1.Items, cart2.Items);
    }
}
