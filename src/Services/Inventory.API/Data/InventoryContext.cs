using Inventory.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Data
{
    public class InventoryContext : DbContext
    {
        public InventoryContext(DbContextOptions<InventoryContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Category).HasMaxLength(100);
                entity.Property(p => p.Sku).HasMaxLength(50);
                entity.HasIndex(p => p.Sku).IsUnique();
                entity.HasIndex(p => p.Name);
                entity.HasIndex(p => p.Category);

                entity.HasQueryFilter(p => p.IsActive);
            });

            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Reason).HasMaxLength(200);
                entity.Property(s => s.Reference).HasMaxLength(100);

                entity.HasOne(s => s.Product)
                      .WithMany()
                      .HasForeignKey(s => s.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}