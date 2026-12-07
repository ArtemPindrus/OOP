namespace Project.Tests;

public class InventoryTests {
    [Fact]
    public void Cant_add_negative_quantity() {
        var sut = new Inventory();

        Assert.ThrowsArgumentException<ArgumentOutOfRangeException>(() => sut.Add("sku", -1), "quantity");
    }

    [Fact]
    public void Value_equality_is_correct() {
        var a = new Inventory { ["sku1"] = 1, ["sku2"] = 2 };
        var b = new Inventory { ["sku1"] = 1, ["sku2"] = 2 };
        var c = new Inventory { ["sku1"] = 1, ["sku2"] = 3 };

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void Total_is_correct() {
        var sut = new Inventory { ["sku1"] = 1, ["sku2"] = 2, ["sku3"] = 3 };

        long actual = sut.Total();

        Assert.Equal(6, actual);
    }
}