using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int CustomerId { get; set; }
        public int? GameOrderId { get; set; }
        public int? FoodOrderId { get; set; }
        public int? StoreSessionId { get; set; }
        public int? FineId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string ExternalTransactionId { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }

        public Customer Customer { get; set; } = null!;
        public GameOrder GameOrder { get; set; } = null!;
        public StoreSession StoreSession { get; set; } = null!;
        public Fine Fine { get; set; } = null!;
        public FoodOrder FoodOrder { get; set; } = null!;
    }
}
