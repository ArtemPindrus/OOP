namespace Project;

public static class EmployeeExtensions {
    public static List<Employee> SortByDeptThenSalary(this IEnumerable<Employee> items) =>
        items.OrderBy(e => e.Dept, StringComparer.Ordinal)
             .ThenByDescending(e => e.Salary)
             .ToList();

    public static IEnumerable<T> TopN<T, TKey>(this IEnumerable<T> items, int n, Func<T, TKey> key) {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        return items.OrderByDescending(key).Take(n);
    }

    public static IEnumerable<Employee> TopN(this IEnumerable<Employee> items, int n) =>
        TopN(items, n, e => e.Salary);

    /// <summary>
    /// Get mapping between departments and their total salary.
    /// </summary>
    public static Dictionary<string, decimal> DeptTotals(this IEnumerable<Employee> items) => items.GroupBy(e => e.Dept)
                    .ToDictionary(g => g.Key, g => g.Sum(e => e.Salary));
}