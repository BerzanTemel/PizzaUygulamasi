public class CustomizedPizza
{
    public string PizzaId { get; set; } = "";
    public string SizeId { get; set; } = "";
    public List<string> RemovedIngredients { get; set; } = new();
    public List<string> AddedExtras { get; set; } = new();
    public decimal TotalPrice { get; set; }
}
