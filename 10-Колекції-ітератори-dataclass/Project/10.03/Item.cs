namespace Project;

public record Item {
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    public Item(string name, decimal price, int quantity) {
        if (quantity < 1)
            throw new ArgumentException($"Quantity must be >= 1, got {quantity}", nameof(quantity));
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        Name = name;
        Price = price;
        Quantity = quantity;
    }
}
