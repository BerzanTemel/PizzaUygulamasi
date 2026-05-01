namespace PizzaSiparis.Client.Models
{
    public class Order
    {
        public string CustomerName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public List<CartItem> Items { get; set; } = new();
        public decimal Total { get; set; }
    }
}
