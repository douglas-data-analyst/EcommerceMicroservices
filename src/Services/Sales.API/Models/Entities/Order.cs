using Sales.API.Models.Enums;
using System.Collections.Generic;

namespace Sales.API.Models.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}