using System;
using System.Collections.Generic;
using System.Text;

namespace AlcapaoSystem.Domain.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string? Complement { get; set; }
        public string Neighborhood { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string Country { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }

        public User User { get; set; } = null!;
        public City City { get; set; } = null!;

    }
}
