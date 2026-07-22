using AlcapaoSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlcapaoSystem.Domain.Entities
{
    public class StoreSession
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int SessionPlanId { get; set; }
        public DateTime Checkin { get; set; }
        public DateTime? Checkout { get; set; }
        public StoreSessionStatus Status { get; set; }
        public decimal SessionPrice { get; set; }

        public Customer Customer { get; set; } = null!;
        public SessionPlan SessionPlan { get; set; } = null!;
        public ICollection<FoodOrder> FoodOrders { get; set; } = new List<FoodOrder>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        [NotMapped]
        public TimeSpan? Duration
        {
            get
            {
                if (Checkout == null)
                    return null;

                return Checkout.Value - Checkin;
            }
        }
    }
}
