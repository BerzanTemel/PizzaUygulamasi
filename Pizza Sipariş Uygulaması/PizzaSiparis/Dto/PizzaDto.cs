namespace PizzaSiparis.Dto;

public class PizzaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Ingredients { get; set; } = new();
}
