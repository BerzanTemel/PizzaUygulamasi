using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaSiparis.Data;
using PizzaSiparis.Dto;

namespace PizzaSiparis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzasController : ControllerBase
{
    private readonly PizzaSiparisDbContext _db;

    public PizzasController(PizzaSiparisDbContext db)
    {
        _db = db;
    }

    // GET: api/pizzas
    [HttpGet]
    public async Task<ActionResult<List<PizzaDto>>> GetAll()
    {
        // 1️⃣ Önce DB'den ham veriyi çekiyoruz
        var rows = await _db.Pizzas
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.BasePrice,
                p.ImageUrl,
                p.Description
            })
            .ToListAsync();

        // 2️⃣ Split / Trim işlemlerini bellekte yapıyoruz
        var pizzas = rows.Select(p => new PizzaDto
        {
            Id = p.Id,
            Name = p.Name,
            BasePrice = p.BasePrice,
            ImageUrl = p.ImageUrl,
            Ingredients = (p.Description ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList()
        }).ToList();

        return Ok(pizzas);
    }

    // GET: api/pizzas/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PizzaDto>> GetById(int id)
    {
        var p = await _db.Pizzas
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.BasePrice,
                x.ImageUrl,
                x.Description
            })
            .FirstOrDefaultAsync();

        if (p is null)
            return NotFound();

        var dto = new PizzaDto
        {
            Id = p.Id,
            Name = p.Name,
            BasePrice = p.BasePrice,
            ImageUrl = p.ImageUrl,
            Ingredients = (p.Description ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList()
        };

        return Ok(dto);
    }
}
