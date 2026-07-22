using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class GameOrder : BaseEntity
    {
        public int CustomerId { get; set; }
        public int GameCopyId { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int RenewCount { get; set; }
        public decimal TotalPrice { get; set; }
        public GameOrderStatus Status { get; set; }

        public Customer Customer { get; set; } = null!;
        public GameCopy GameCopy { get; set; } = null!;
        public Payment? Payment { get; set; }
        public Fine? Fine { get; set; }
    }
}
