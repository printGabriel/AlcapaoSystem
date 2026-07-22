namespace AlcapaoSystem.Domain.Entities
{
    public class Fine : BaseEntity
    {
        public int GameOrderId { get; set; }
        public int DaysLate { get; set; }
        public decimal Amount { get; set; }

        public GameOrder GameOrder { get; set; } = null!;
        public Payment Payment { get; set; } = null!;
    }
}
