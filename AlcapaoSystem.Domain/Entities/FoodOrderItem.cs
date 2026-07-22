using System;
using System.Collections.Generic;
using System.Text;

namespace AlcapaoSystem.Domain.Entities
{
    public class FoodOrderItem
    {
        public int Id { get; set; }
        public int FoodOrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public FoodOrder FoodOrder { get; set; } = new FoodOrder();
        public Product Product { get; set; } = new Product();
    }
}
