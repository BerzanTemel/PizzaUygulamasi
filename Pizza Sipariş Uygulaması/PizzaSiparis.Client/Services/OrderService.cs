using System.Net.Http.Json;

namespace PizzaSiparis.Client.Services
{
    public class OrderService
    {
        private readonly HttpClient _http;

        public OrderService(HttpClient http)
        {
            _http = http;
        }

        // Server API: POST /api/orders
        public async Task<int> CreateOrderAsync(OrderCreateRequest dto)
        {
            var resp = await _http.PostAsJsonAsync("api/orders", dto);
            resp.EnsureSuccessStatusCode();

            var result = await resp.Content.ReadFromJsonAsync<CreateOrderResponse>();
            return result?.OrderId ?? 0;
        }
    }

    // Client -> Server gönderilecek DTO (Client tarafýnda)
    public class OrderCreateRequest
    {
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public List<OrderItemCreateRequest> Items { get; set; } = new();
    }

    public class OrderItemCreateRequest
    {
        public int PizzaId { get; set; }

        public string PizzaName { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public List<string> AddedExtras { get; set; } = new();
        public List<string> RemovedIngredients { get; set; } = new();
    }

    public class CreateOrderResponse
    {
        public int OrderId { get; set; }
    }
}
