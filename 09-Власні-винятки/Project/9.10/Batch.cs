namespace Project;

public static class Batch {
    public static void ProcessAll<T>(IEnumerable<T> items, Action<T> fn) {
        var errors = new List<Exception>();

        foreach (var item in items) {
            try {
                fn(item);
            } catch (Exception e) {
                errors.Add(e);
            }
        }

        if (errors.Count > 0)
            throw new AggregateException(errors);
    }
}