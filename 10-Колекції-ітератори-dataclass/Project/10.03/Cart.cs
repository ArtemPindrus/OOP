namespace Project;

public class Cart {
    private List<Item> items { get; } = [];

    public IEnumerable<Item> Items => items;

    public void Add(string name, decimal price, int quantity = 1) {
        items.Add(new Item(name, price, quantity));
    }

    public decimal Total() => items.Sum(i => i.Price * i.Quantity);

    public override string ToString() =>
        $"Cart [{string.Join(", ", items.Select(i => $"{i.Name} x{i.Quantity}"))}]";
}