namespace Project;

public class PriceCalculator_New {
    private readonly Dictionary<string, IDiscount> _discounts;

    public PriceCalculator_New(IEnumerable<IDiscount> discounts) =>
        _discounts = discounts.ToDictionary(d => d.Kind, StringComparer.OrdinalIgnoreCase);

    public decimal Price(string kind, decimal amount) =>
        _discounts.TryGetValue(kind, out var discount)
            ? discount.Apply(amount)
            : throw new ArgumentException($"Unknown client kind: {kind}", nameof(kind));
}