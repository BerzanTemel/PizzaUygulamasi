using System.ComponentModel.DataAnnotations;

namespace PizzaSiparis.Entities;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string CustomerName { get; set; } = default!;

    [Required, MaxLength(120)]
    public string CustomerEmail { get; set; } = default!;

    // Checkout.razor'da aldýðýn bilgiler (DB'ye yazacaðýz)
    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    // Ýptal / güncelleme iþlemlerini DB üzerinde göstermek için
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Created"; // Created / Cancelled / Updated

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();
}
