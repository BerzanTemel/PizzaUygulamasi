namespace PizzaSiparis.Client.Models
{
    public class SavedOrder
    {
        public string OrderNo { get; set; } = "";
        public List<CartItem> Items { get; set; } = new();
        public CustomerInfo Customer { get; set; } = new();
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }
}
