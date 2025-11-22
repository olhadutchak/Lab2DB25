
namespace ShoppingSystem.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int SupermarketId { get; set; }
        public Supermarket Supermarket { get; set; }
        public DateTime OrderDate { get; set; }
        
    }
}