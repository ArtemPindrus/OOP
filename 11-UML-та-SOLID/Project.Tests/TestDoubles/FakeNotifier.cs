namespace Project.Tests.TestDoubles; 

internal class FakeNotifier : INotifier {
    private readonly List<Order> _notifiedOrders = [];

    public IEnumerable<Order> NotifiedOrders => _notifiedOrders;

    public void Notify(Order order) {
        _notifiedOrders.Add(order);
    }
}
