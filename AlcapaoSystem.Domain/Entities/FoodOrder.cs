namespace AlcapaoSystem.Domain.Entities
{
    public class FoodOrder : BaseEntity
    {
        public int CustomerId { get; set; }
        public int StoreSessionId { get; set; }
        public decimal TotalPrice { get; set; }

        public Customer Customer { get; set; } = null!;
        public StoreSession StoreSession { get; set; } = null!;
        public ICollection<FoodOrderItem> FoodOrderItems { get; set; } = new List<FoodOrderItem>();
        public Payment Payment { get; set; } = null!;
    }
}
