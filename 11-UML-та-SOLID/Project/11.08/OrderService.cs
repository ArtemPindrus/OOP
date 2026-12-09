namespace Project;

public class OrderService {
    private readonly IOrderRepository _repository;
    private readonly INotifier _notifier;

    public OrderService(IOrderRepository repository, INotifier notifier) {
        _repository = repository;
        _notifier = notifier;
    }

    public void PlaceOrder(Order order) {
        _repository.Save(order);
        _notifier.Notify(order);
    }
}
