namespace Project.Tests;

public class ValidatorTests {
    [Fact]
    public void ValidateUser_valid_user_passses() {
        var user = new User("Alice", 30, "alice@example.com");

        Validator.ValidateUser(user);
    }

    [Fact]
    public void ValidateUser_empty_username_throws() {
        var user = new User("", 10, "bob@example.com");

        var ex = Assert.Throws<ValidationException>(() => Validator.ValidateUser(user));

        Assert.Equal("must be non-empty", ex.Message);
    }

    [Fact]
    public void ValidateUser_negative_age_throws() {
        var user = new User("Bob", -1, "bob@example.com");

        var ex = Assert.Throws<ValidationException>(() => Validator.ValidateUser(user));

        Assert.Equal("must be between 0 and 150", ex.Message);
    }

    [Fact]
    public void ValidateUser_email_with_no_at_symbol_throws() {
        var user = new User("Bob", 30, "bobexample.com");

        var ex = Assert.Throws<ValidationException>(() => Validator.ValidateUser(user));

        Assert.Equal("must contain '@'", ex.Message);
    }
}