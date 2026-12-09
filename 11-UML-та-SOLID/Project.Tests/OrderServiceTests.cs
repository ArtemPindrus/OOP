using Moq;

namespace Project.Tests;

public class OrderServiceTests {
    [Fact]
    public void Notifies_succesful_order() {
        // Arrange
        var order = new Order(Guid.NewGuid(), "Item1", 100m);
        var mockRepository = new Mock<IOrderRepository>();
        var mockNotifier = new Mock<INotifier>();
        var orderService = new OrderService(mockRepository.Object, mockNotifier.Object);

        // Act
        orderService.PlaceOrder(order);

        // Assert
        mockNotifier.Verify(n => n.Notify(order), Times.Once);
    }
}