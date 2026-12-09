namespace Project;

public record Payslip(Employee Employee,
    decimal Salary,
    DateTime GeneratedDate);