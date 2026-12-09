namespace Project; 

public class Payroll {
    private readonly Dictionary<string, ISalaryCalculator> _salaryCalculators;
    private readonly IPayslipFormatter _payslipFormatter;
    private readonly ILogger _printer;

    public Payroll(Dictionary<string, ISalaryCalculator> salaryCalculators,
        IPayslipFormatter payslipFormatter,
        ILogger printer) {
        _salaryCalculators = salaryCalculators;
        _payslipFormatter = payslipFormatter;
        _printer = printer;
    }

    public void PrintPayslip(Employee employee) {
        decimal salary = CalculateSalary(employee);
        Payslip payslip = new(employee, salary, DateTime.Now);

        string message = _payslipFormatter.Format(payslip);
        _printer.Log(message);
    }

    private decimal CalculateSalary(Employee employee) {
        if (_salaryCalculators.TryGetValue(employee.Position, out var calculator)) {
            return calculator.CalculateSalary();
        }

        throw new ArgumentException($"No salary calculator found for position: {employee.Position}");
    }
}
