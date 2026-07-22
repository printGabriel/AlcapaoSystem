namespace AlcapaoSystem.Domain.Entities
{
    public class City
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public string Name { get; set; } = string.Empty;
        public State State { get; set; } = null!;
    }
}
