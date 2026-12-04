namespace Project;

public class RetryException : Exception {
    public IReadOnlyList<Exception> Errors { get; }

    public RetryException(IReadOnlyList<Exception> errors)
        : base($"All {errors.Count} attempts failed") {
        Errors = errors;
    }
}
