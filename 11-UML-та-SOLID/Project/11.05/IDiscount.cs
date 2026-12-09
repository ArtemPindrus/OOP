namespace Project;

public interface IDiscount {
    string Kind { get; }
    decimal Apply(decimal amount);
}
