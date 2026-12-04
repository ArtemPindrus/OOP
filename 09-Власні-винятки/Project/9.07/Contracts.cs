namespace Project;

public static class Contracts {
    public static Func<TArg, TResult> Requires<TArg, TResult>(
        Func<TArg, TResult> fn, Func<TArg, bool> pred, string msg)
        => arg => {
            if (!pred(arg))
                throw new ContractException($"Precondition failed: {msg}");

            return fn(arg);
        };

    public static Func<TArg, TResult> Ensures<TArg, TResult>(
        Func<TArg, TResult> fn, Func<TArg, TResult, bool> pred, string msg)
        => arg => {
            var result = fn(arg);
            if (!pred(arg, result))
                throw new ContractException($"Postcondition failed: {msg} (arg={arg}, result={result})");
            return result;
        };
}
