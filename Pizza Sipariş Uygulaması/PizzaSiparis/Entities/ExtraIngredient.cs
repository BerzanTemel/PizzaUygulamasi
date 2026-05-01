using System.ComponentModel.DataAnnotations;

namespace PizzaSiparis.Entities;

public class ExtraIngredient
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = default!;

    public decimal Price { get; set; }
}
