namespace Project;

public static class SafeFuncs {
    public static Result<double> SafeDiv(double a, double b)
        => b == 0
            ? Result<double>.Err(new DivideByZeroException())
            : Result<double>.Ok(a / b);

    public static Result<int> ParseInt(string? s)
        => int.TryParse(s, out var n)
            ? Result<int>.Ok(n)
            : Result<int>.Err(new FormatException($"invalid integer: '{s}'"));
}