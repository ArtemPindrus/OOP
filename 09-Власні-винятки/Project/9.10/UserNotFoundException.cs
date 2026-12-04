namespace Project;

public class UserNotFoundException : Exception {
    public int UserId { get; }

    public UserNotFoundException(int userId, Exception cause)
        : base($"User {userId} not found", cause) => UserId = userId;
}
