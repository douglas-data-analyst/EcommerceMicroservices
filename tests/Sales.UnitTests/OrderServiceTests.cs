using Sales.API.Services;
using Common.MessageBus;
using Sales.API.Models.Entities;
using Xunit;

namespace Sales.UnitTests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task ProcessOrder_ShouldChangeStatusToConfirmed()
        {
            // Arrange
            var mockMessageBus = new Mock<IMessageBus>();
            var service = new OrderService(mockMessageBus.Object);
            var order = new Order { Id = Guid.NewGuid(), Status = Models.Enums.OrderStatus.Pending };

            // Act
            await service.ProcessOrderAsync(order);

            // Assert
            Assert.Equal(Models.Enums.OrderStatus.Confirmed, order.Status);
        }
    }
}