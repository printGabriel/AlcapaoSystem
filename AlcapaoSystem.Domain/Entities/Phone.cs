using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class Phone
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CountryCode { get; set; }
        public int AreaCode { get; set; }
        public string Number { get; set; } = string.Empty;
        public PhoneType Type { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsWhatsApp { get; set; }

        public User User { get; set; } = null!;
    }
}
