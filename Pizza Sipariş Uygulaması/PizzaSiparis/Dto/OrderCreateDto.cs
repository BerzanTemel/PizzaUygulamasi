namespace PizzaSiparis.Dto;

public class OrderCreateDto
{
    public string CustomerName { get; set; } = default!;
    public string CustomerEmail { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Address { get; set; } = default!;

    public List<OrderItemCreateDto> Items { get; set; } = new();
}

public class OrderItemCreateDto
{
    public int PizzaId { get; set; }

    // pizza EKLENECEK
    public string PizzaName { get; set; } = "";

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string SizeName { get; set; } = string.Empty;

    public List<string> AddedExtras { get; set; } = new();

    public List<string> RemovedIngredients { get; set; } = new();
}

