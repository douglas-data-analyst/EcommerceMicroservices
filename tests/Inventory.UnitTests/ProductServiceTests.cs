using Inventory.API.Services;
using Inventory.API.Data;
using Inventory.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Inventory.UnitTests
{
    public class ProductServiceTests
    {
        private InventoryContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<InventoryContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new InventoryContext(options);
        }

        [Fact]
        public async Task UpdateStock_WithValidQuantity_ShouldUpdateStock()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Test Product",
                StockQuantity = 10
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            // Act
            var result = await service.UpdateStockAsync(product.Id, 5, "Test adjustment");

            // Assert
            Assert.True(result.Success);
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal(15, updatedProduct.StockQuantity);
        }

        [Fact]
        public async Task UpdateStock_WithInsufficientStock_ShouldFail()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Test Product",
                StockQuantity = 5
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            // Act
            var result = await service.UpdateStockAsync(product.Id, -10, "Test sale");

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Estoque insuficiente", result.Message);
        }
    }
}