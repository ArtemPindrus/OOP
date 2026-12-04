namespace Project;

public static class Retry {
    /// <summary>
    /// Calls function until success. Retrying only provided exceptions.
    /// </summary>
    /// <param name="func">Function to call.</param>
    /// <param name="attempts">Max amount of attempts.</param>
    /// <param name="exceptions">Exceptions that are going to be caught on failure.</param>
    public static T Run<T>(Func<T> func, int attempts, params Type[] exceptions) {
        if (attempts < 1)
            throw new ArgumentOutOfRangeException(nameof(attempts), "must be at least 1");

        var errors = new List<Exception>();

        for (int i = 0; i < attempts; i++) {
            try {
                return func();
            } catch (Exception e) when (exceptions.Any(t => t.IsInstanceOfType(e))) {
                errors.Add(e);
            }
        }

        throw new RetryException(errors);
    }
}