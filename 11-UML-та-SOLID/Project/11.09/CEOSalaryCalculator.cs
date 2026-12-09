namespace Project;

public class CEOSalaryCalculator : ISalaryCalculator {
    public CEOSalaryCalculator() {
    }

    public string Position => "CEO";

    public decimal CalculateSalary() {
        return 200000m;
    }
}
