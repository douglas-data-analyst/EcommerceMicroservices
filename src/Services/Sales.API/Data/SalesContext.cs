using Sales.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Sales.API.Data
{
    public class SalesContext : DbContext
    {
        public SalesContext(DbContextOptions<SalesContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(o => o.CustomerName).HasMaxLength(200);
                entity.Property(o => o.CustomerEmail).HasMaxLength(200);
                entity.Property(o => o.ShippingAddress).HasMaxLength(500);
                entity.Property(o => o.BillingAddress).HasMaxLength(500);

                entity.HasIndex(o => o.CustomerId);
                entity.HasIndex(o => o.Status);
                entity.HasIndex(o => o.CreatedAt);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.ProductName).HasMaxLength(200);
                entity.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");

                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.Items)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}