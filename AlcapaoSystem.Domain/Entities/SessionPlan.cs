namespace AlcapaoSystem.Domain.Entities
{
    public class SessionPlan : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public decimal Price { get; set; }
    }
}
