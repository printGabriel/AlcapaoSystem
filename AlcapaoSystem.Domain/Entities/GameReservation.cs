using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class GameReservation : BaseEntity
    {
        public int CustomerId { get; set; }
        public int GameId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public GameReservationStatus Status { get; set; }

        public Customer Customer { get; set; } = null!;
        public Game Game { get; set; } = null!;
    }
}
