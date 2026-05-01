namespace PizzaSiparis.Entities;

public class OrderItemExtra
{
    public int Id { get; set; }

    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = default!;

    public int ExtraIngredientId { get; set; }
    public ExtraIngredient ExtraIngredient { get; set; } = default!;
}
