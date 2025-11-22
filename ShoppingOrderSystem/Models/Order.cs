using System;
using System.Collections.Generic;

namespace ShoppingOrderSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int SupermarketId { get; set; }
        public Supermarket Supermarket { get; set; }

        public DateTime OrderDate { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
