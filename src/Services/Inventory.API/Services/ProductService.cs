using Inventory.API.Data;
using Inventory.API.Models.Entities;
using Inventory.API.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Inventory.API.Services
{
    public class ProductService : IProductService
    {
        private readonly InventoryContext _context;

        public ProductService(InventoryContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult> UpdateStockAsync(Guid productId, int quantity, string reason, string reference = null)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || !product.IsActive)
            {
                return new ServiceResult { Success = false, Message = "Produto não encontrado" };
            }

            if (quantity < 0 && product.StockQuantity + quantity < 0)
            {
                return new ServiceResult { Success = false, Message = "Estoque insuficiente" };
            }

            product.StockQuantity += quantity;
            product.UpdatedAt = DateTime.UtcNow;

            var movement = new StockMovement
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Quantity = quantity,
                Type = quantity > 0 ? MovementType.In : MovementType.Out,
                Reason = reason,
                Reference = reference,
                CreatedAt = DateTime.UtcNow
            };

            _context.StockMovements.Add(movement);
            await _context.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Estoque atualizado com sucesso" };
        }

        public async Task<bool> ReserveStockAsync(Guid productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            return product != null && product.StockQuantity >= quantity;
        }

        public async Task<bool> ReleaseStockAsync(Guid productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            return product != null;
        }
    }
}