namespace Project.Tests.TestDoubles;

internal class InMemoryRepository : IOrderRepository {
    private readonly List<Order> _orders = [];

    public IEnumerable<Order> Orders => _orders;

    public void Save(Order order) {
        _orders.Add(order);
    }
}

