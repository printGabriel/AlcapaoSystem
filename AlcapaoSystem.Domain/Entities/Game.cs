namespace AlcapaoSystem.Domain.Entities
{
    public class Game : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int MinimumPlayers { get; set; }
        public int MaximumPlayers { get; set; }
        public int PlayingTimeMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int? BGGId { get; set; }

        public ICollection<GameCopy> GameCopies { get; set; } = new List<GameCopy>();
        public ICollection<GameReservation> GameReservations { get; set; } = new List<GameReservation>();
    }
}
