namespace Project;

public sealed class Result<T> {
    private readonly T? _value;
    private readonly Exception? _error;

    private Result(T? value, Exception? error) {
        _value = value;
        _error = error;
    }

    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Err(Exception error) => new(default, error);

    public bool IsOk() => _error is null;

    /// Applies fn to the value if Ok; an Err is passed along untouched (fn is not called).
    public Result<U> Map<U>(Func<T, U> fn)
        => IsOk() ? Result<U>.Ok(fn(_value!)) : Result<U>.Err(_error!);

    /// <summary>
    /// Return value if OK. Otherwise throw exception.
    /// </summary>
    public T Unwrap() => IsOk() ? _value! : throw _error!;

    /// <summary>
    /// Return value if OK. Otherwise return default value.
    /// </summary>
    public T? UnwrapOrDefault() => IsOk() ? _value! : default;

    public override string ToString()
        => IsOk() ? $"Ok({_value})" : $"Err({_error!.GetType().Name}: {_error.Message})";
}