namespace Project;

public static class Validator {
    public static void ValidateUser(User user) {
        var first = Check(user).FirstOrDefault();
        if (first is not null) throw first;
    }

    public static List<ValidationException> CollectErrors(User user)
        => Check(user).ToList();

    private static IEnumerable<ValidationException> Check(User user) {
        if (string.IsNullOrWhiteSpace(user.Name))
            yield return new ValidationException(nameof(user.Name), "must be non-empty");

        if (user.Age is null or < 0 or > 150)
            yield return new ValidationException(nameof(user.Age), "must be between 0 and 150");

        if (user.Email is null || !user.Email.Contains('@'))
            yield return new ValidationException(nameof(user.Email), "must contain '@'");
    }
}