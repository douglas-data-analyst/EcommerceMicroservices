using System;
using System.Threading.Tasks;

namespace Inventory.API.Services
{
    public interface IProductService
    {
        Task<ServiceResult> UpdateStockAsync(Guid productId, int quantity, string reason, string reference = null);
        Task<bool> ReserveStockAsync(Guid productId, int quantity);
        Task<bool> ReleaseStockAsync(Guid productId, int quantity);
    }

    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}