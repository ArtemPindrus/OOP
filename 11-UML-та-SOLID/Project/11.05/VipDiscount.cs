namespace Project;

public class VipDiscount : IDiscount {
    public string Kind => "vip";
    public decimal Apply(decimal amount) => amount * 0.80m;
}
