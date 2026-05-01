using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PizzaSiparis.Entities;

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;

    [Required]
    public int PizzaId { get; set; }
    public Pizza Pizza { get; set; } = default!;

    // 🍕 PİZZA ADI (DB'YE YAZILACAK)
    [Required, MaxLength(80)]
    public string PizzaName { get; set; } = "";


    [Required]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required, MaxLength(20)]
    public string SizeName { get; set; } = "Orta";

    public string RemovedIngredientsCsv { get; set; } = string.Empty;
    public string AddedExtrasCsv { get; set; } = string.Empty;

    public List<OrderItemExtra> Extras { get; set; } = new();
}