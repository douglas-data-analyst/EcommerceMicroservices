using Sales.API.Models.Entities;
using Sales.API.Models.Enums;
using Common.MessageBus;
using System;
using System.Threading.Tasks;

namespace Sales.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly IMessageBus _messageBus;

        public OrderService(IMessageBus messageBus)
        {
            _messageBus = messageBus;
        }

        public async Task ProcessOrderAsync(Order order)
        {
            // Simular processamento
            await Task.Delay(1000);

            // Publicar evento de venda concluída
            var saleEvent = new
            {
                OrderId = order.Id,
                Items = order.Items.Select(i => new { i.ProductId, i.Quantity }).ToList()
            };

            await _messageBus.PublishAsync(saleEvent, "sales.completed");

            order.Status = OrderStatus.Confirmed;
            order.UpdatedAt = DateTime.UtcNow;
        }

        public async Task<bool> ConfirmOrderAsync(Guid orderId)
        {
            // Lógica para confirmar pedido
            return await Task.FromResult(true);
        }

        public async Task<bool> CancelOrderAsync(Guid orderId)
        {
            // Lógica para cancelar pedido
            return await Task.FromResult(true);
        }
    }
}