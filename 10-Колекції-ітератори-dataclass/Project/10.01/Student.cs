namespace Project;

public sealed record Student(string Name, string Group = "CS-21", List<int>? Grades = null) {
    public List<int> Grades { get; init; } = Grades ?? [];
}