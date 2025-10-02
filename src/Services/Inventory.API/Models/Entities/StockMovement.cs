using Inventory.API.Models.Enums;

namespace Inventory.API.Models.Entities
{
    public class StockMovement
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public MovementType Type { get; set; }
        public string Reason { get; set; }
        public string Reference { get; set; }
        public DateTime CreatedAt { get; set; }

        public Product Product { get; set; }
    }
}