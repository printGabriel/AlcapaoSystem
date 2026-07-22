using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class GameCopy : BaseEntity
    {
        public int GameId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public bool Condition { get; set; }
        public GameCopyStatus Status { get; set; }

        public Game Game { get; set; } = null!;
        public ICollection<GameOrder> GameOrders { get; set; } = new List<GameOrder>();
    }
}
