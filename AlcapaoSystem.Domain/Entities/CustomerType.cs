namespace AlcapaoSystem.Domain.Entities
{
    public class CustomerType : BaseEntity
    {
        public string Name  { get; set; } = string.Empty;
        public decimal DiscountPercentage { get; set; }
        public bool CanReserveGames { get; set; }
        public bool CanPlayVIPTables { get; set; }
        public decimal MonthlyPrice { get; set; }

        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
