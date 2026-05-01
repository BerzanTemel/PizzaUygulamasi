using PizzaSiparis.Client.Models;

namespace PizzaSiparis.Client.Models
{
    public class CartItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Pizza Pizza { get; set; } = default!;
        public PizzaSize Size { get; set; } = default!;

        // 1 adet pizza icin (boyut + ekstra) birim fiyat
        public decimal UnitPrice { get; set; }

        // Sepetten azaltma/artirma icin miktar
        public int Quantity { get; set; } = 1;

        // Ekranlarda toplam fiyat kullanildigi icin, hesaplanan alan olarak tutulur
        public decimal TotalPrice => UnitPrice * Quantity;

        public List<string> RemovedIngredients { get; set; } = new();
        public List<string> AddedExtras { get; set; } = new();

        public string PizzaName => Pizza.Name;
        public string SizeName => Size.Name;
    }
}
