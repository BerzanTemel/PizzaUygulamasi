using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaSiparis.Data;
using PizzaSiparis.Dto;
using PizzaSiparis.Entities;

namespace PizzaSiparis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly PizzaSiparisDbContext _db;

    public OrdersController(PizzaSiparisDbContext db)
    {
        _db = db;
    }

    // POST: /api/orders
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        if (dto == null)
            return BadRequest("Gönderilen istek boş.");

        if (dto.Items == null || dto.Items.Count == 0)
            return BadRequest("Sipariş boş olamaz.");

        var customerName = (dto.CustomerName ?? "").Trim();
        var customerEmail = (dto.CustomerEmail ?? "").Trim();

        if (string.IsNullOrWhiteSpace(customerName))
            return BadRequest("Müşteri adı boş olamaz.");

        if (string.IsNullOrWhiteSpace(customerEmail))
            return BadRequest("E-posta boş olamaz.");

        // ORDER
        var order = new Order
        {
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            Address = (dto.Address ?? "").Trim(),
            Phone = (dto.Phone ?? "").Trim(),
            Status = "Created",
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Orders.Add(order);

        // Tüm extra isimlerini topla (tek sefer DB sorgusu için)
        var allExtraNames = dto.Items
            .Where(i => i.AddedExtras != null)
            .SelectMany(i => i.AddedExtras!)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct()
            .ToList();

        var extraDict = new Dictionary<string, ExtraIngredient>(StringComparer.OrdinalIgnoreCase);

        if (allExtraNames.Count > 0)
        {
            var extrasFromDb = await _db.ExtraIngredients
                .Where(x => allExtraNames.Contains(x.Name))
                .ToListAsync();

            foreach (var ex in extrasFromDb)
                extraDict[ex.Name] = ex;
        }

        // ITEMS
        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
                return BadRequest("Ürün adedi 1 veya daha büyük olmalı.");

            var orderItem = new OrderItem
            {
                Order = order,
                PizzaId = item.PizzaId,
                PizzaName = item.PizzaName, // ✅ sipariş edilen pizza adı
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                SizeName = (item.SizeName ?? "Orta").Trim(),
                AddedExtrasCsv = string.Join(",", item.AddedExtras ?? new()),
                RemovedIngredientsCsv = string.Join(",", item.RemovedIngredients ?? new())
            };

            _db.OrderItems.Add(orderItem);

            // ORDER ITEM EXTRAS
            if (item.AddedExtras != null && item.AddedExtras.Count > 0)
            {
                foreach (var extraNameRaw in item.AddedExtras)
                {
                    var extraName = (extraNameRaw ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(extraName))
                        continue;

                    if (extraDict.TryGetValue(extraName, out var ex))
                    {
                        _db.OrderItemExtras.Add(new OrderItemExtra
                        {
                            OrderItem = orderItem,
                            ExtraIngredientId = ex.Id
                        });
                    }
                }
            }
        }

        await _db.SaveChangesAsync();

        return Ok(new { orderId = order.Id });
    }
}
