namespace Project.Tests.TestDoubles;

internal class InMemoryUserRepository : IUserRepository {
    private readonly List<User> _users = [];

    public IEnumerable<User> Users => _users;

    public void Add(User user) {
        _users.Add(user);
    }
}