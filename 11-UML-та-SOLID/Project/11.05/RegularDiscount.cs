namespace Project;

public class RegularDiscount : IDiscount {
    public string Kind => "regular";
    public decimal Apply(decimal amount) => amount;
}
