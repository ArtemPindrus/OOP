namespace Project.Tests;

public class EmployeeTests {
    [Fact]
    public void Cant_create_with_negative_salary() {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Employee("A", "B", -1));
    }

    [Fact]
    public void SortByDeptThenSalary_sorts_correctly() {
        var items = new List<Employee> {
            new Employee("A", "B", 100),
            new Employee("C", "A", 200),
            new Employee("D", "A", 100),
            new Employee("E", "B", 200)
        };

        var sorted = items.SortByDeptThenSalary();

        Assert.Equal(["C", "D", "E", "A"], sorted.Select(e => e.Name));
    }

    [Fact]
    public void TopN_returns_correct_items() {
        var items = new List<Employee> {
            new Employee("A", "B", 100),
            new Employee("C", "A", 400),
            new Employee("D", "A", 100),
            new Employee("E", "B", 200)
        };

        var top2 = items.TopN(2);
        Assert.Equal(["C", "E"], top2.Select(e => e.Name));
    }
}