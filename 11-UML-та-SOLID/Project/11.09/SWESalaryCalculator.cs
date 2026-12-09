namespace Project;

public class SWESalaryCalculator : ISalaryCalculator {
    public string Position => "Software Engineer";

    public decimal CalculateSalary() {
        return 100000m;
    }
}
