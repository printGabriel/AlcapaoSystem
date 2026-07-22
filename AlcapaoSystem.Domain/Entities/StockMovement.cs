using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class StockMovement : BaseEntity
    {
        public int ProductId { get; set; }
        public StockMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; } = string.Empty;

        public Product Product { get; set; } = null!;
    }
}
