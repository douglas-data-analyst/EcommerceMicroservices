using Sales.API.Models.Entities;
using System.Threading.Tasks;

namespace Sales.API.Services
{
    public interface IOrderService
    {
        Task ProcessOrderAsync(Order order);
        Task<bool> ConfirmOrderAsync(Guid orderId);
        Task<bool> CancelOrderAsync(Guid orderId);
    }
}