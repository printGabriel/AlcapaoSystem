namespace AlcapaoSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime? ResignationDate { get; set; }
        public int DepartmentId { get; set; }
        public decimal Salary { get; set; }
        public int? ManagerId { get; set; }
        public string PIS { get; set; } = string.Empty;

        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;
        public Employee Manager { get; set; } = null!;
        public Department Department { get; set; } = null!;
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
