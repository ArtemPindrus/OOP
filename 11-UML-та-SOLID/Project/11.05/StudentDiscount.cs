namespace Project;

public class StudentDiscount : IDiscount {
    public string Kind => "student";
    public decimal Apply(decimal amount) => amount * 0.90m;
}
