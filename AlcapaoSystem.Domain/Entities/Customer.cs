namespace AlcapaoSystem.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public int UserId { get; set; }
        public int CustomerTypeId { get; set; }

        public CustomerType CustomerType { get; set; } = null!;
        public User User { get; set; } = null!;
        public ICollection<StoreSession> StoreSessions { get; set; } = new List<StoreSession>();
        public ICollection<GameOrder> GameOrders { get; set; } = new List<GameOrder>();
        public ICollection<FoodOrder> FoodOrders { get; set; } = new List<FoodOrder>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<GameReservation> GameReservations { get; set; } = new List<GameReservation>();
    }
}
