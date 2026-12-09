namespace Project;

public interface ISalaryCalculator {
    public string Position { get; }
    decimal CalculateSalary();
}
