using AlcapaoSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlcapaoSystem.Infrastructure.Context
{
    public class AlcapaoSystemDbContext : DbContext
    {
        public AlcapaoSystemDbContext(DbContextOptions<AlcapaoSystemDbContext> options) : base(options)
        {
            
        }

        public AlcapaoSystemDbContext() { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<CustomerType> CustomerTypes => Set<CustomerType>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Role> Roles => Set<Role>();

        public DbSet<Game> Games => Set<Game>();
        public DbSet<GameCopy> GameCopies => Set<GameCopy>();
        public DbSet<GameReservation> GameReservations => Set<GameReservation>();
        public DbSet<GameOrder> GameOrders => Set<GameOrder>();

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();

        public DbSet<FoodOrder> FoodOrders => Set<FoodOrder>();
        public DbSet<FoodOrderItem> FoodOrderItems => Set<FoodOrderItem>();

        public DbSet<StoreSession> StoreSessions => Set<StoreSession>();
        public DbSet<SessionPlan> SessionPlans => Set<SessionPlan>();

        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Fine> Fines => Set<Fine>();

        public DbSet<Phone> Phones => Set<Phone>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<State> States => Set<State>();

        public DbSet<Notification> Notifications => Set<Notification>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlcapaoSystemDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        internal async Task RemoveAsync(Game game)
        {
            throw new NotImplementedException();
        }
    }
}
