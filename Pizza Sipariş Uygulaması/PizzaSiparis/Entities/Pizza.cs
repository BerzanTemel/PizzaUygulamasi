using System.ComponentModel.DataAnnotations;

namespace PizzaSiparis.Entities;

public class Pizza
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = default!;

    [MaxLength(200)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public decimal BasePrice { get; set; }
}
