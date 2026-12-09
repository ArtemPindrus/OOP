namespace Project;

public class PriceCalculator_OldApproach {
    public decimal Price(string kind, decimal amount) {
        if (kind == "regular") return amount;
        else if (kind == "vip") return amount * 0.80m;
        else if (kind == "student") return amount * 0.90m;
        else throw new ArgumentException($"Unknown client kind: {kind}");
    }
}