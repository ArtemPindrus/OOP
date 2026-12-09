namespace Project.Tests.TestDoubles;

internal class FakeNotificationService : INotificationService {
    private readonly List<User> _notifiedUsers = [];

    public IEnumerable<User> NotifiedUsers => _notifiedUsers;

    public void Notify(User user) {
        _notifiedUsers.Add(user);
    }
}