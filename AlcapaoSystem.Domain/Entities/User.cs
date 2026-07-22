using AlcapaoSystem.Domain.Enums;

namespace AlcapaoSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDay { get; set; }
        public string CPF { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public bool ExpiredPassword { get; set; }
        public bool IsEmailConfirmed { get; set; }

        public ICollection<Phone> Phones { get; set; } = new List<Phone>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public Customer Customer { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
    }
}
