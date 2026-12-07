namespace Project;

public record Employee {
    public string Name { get; }
    public string Dept { get; }
    public decimal Salary { get; }

    public Employee(string Name, string Dept, decimal Salary) {
        ArgumentOutOfRangeException.ThrowIfNegative(Salary);

        this.Name = Name;
        this.Dept = Dept;
        this.Salary = Salary;
    }
}
