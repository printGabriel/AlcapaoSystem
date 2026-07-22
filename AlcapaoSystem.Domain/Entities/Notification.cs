using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }

        public Customer Customer { get; set; } = null!;
    }
}
