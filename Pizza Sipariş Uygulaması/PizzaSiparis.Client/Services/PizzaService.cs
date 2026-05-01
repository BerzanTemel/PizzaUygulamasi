using System.Net.Http.Json;
using PizzaSiparis.Client.Models;

namespace PizzaSiparis.Client.Services;

public class PizzaService
{
    private readonly HttpClient _http;

    public PizzaService(HttpClient http)
    {
        _http = http;
    }

    // API size göndermediği için client'ta varsayılan boyutları üretiyoruz
    private static List<PizzaSize> CreateDefaultSizes() => new()
    {
        new PizzaSize { Id = "S", Name = "Küçük", Multiplier = 1.00m },
        new PizzaSize { Id = "M", Name = "Orta",   Multiplier = 1.20m },
        new PizzaSize { Id = "L", Name = "Büyük",  Multiplier = 1.40m }
    };

    // Pizzaları DB → API üzerinden alır
    public async Task<List<Pizza>> GetPizzasAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Pizza>>("api/pizzas");
        var pizzas = result ?? new List<Pizza>();

        foreach (var p in pizzas)
            p.Sizes = CreateDefaultSizes();

        return pizzas;
    }

    // Tek pizza
    public async Task<Pizza?> GetPizzaAsync(int id)
    {
        var pizza = await _http.GetFromJsonAsync<Pizza>($"api/pizzas/{id}");
        if (pizza is null)
            return null;

        pizza.Sizes = CreateDefaultSizes();
        return pizza;
    }
}
