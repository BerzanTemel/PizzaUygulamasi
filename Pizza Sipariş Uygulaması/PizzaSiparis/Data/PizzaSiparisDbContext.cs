using Microsoft.EntityFrameworkCore;
using PizzaSiparis.Entities;

namespace PizzaSiparis.Data;

public class PizzaSiparisDbContext : DbContext
{
    public PizzaSiparisDbContext(DbContextOptions<PizzaSiparisDbContext> options)
        : base(options)
    {
    }

    // DbSet'ler (tablolar)
    public DbSet<Pizza> Pizzas => Set<Pizza>();
    public DbSet<ExtraIngredient> ExtraIngredients => Set<ExtraIngredient>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemExtra> OrderItemExtras => Set<OrderItemExtra>();

    // Seed (baþlangýç verileri)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pizza>().HasData(
            new Pizza
            {
                Id = 1,
                Name = "Margherita",
                Description = "Mozzarella, Domates Sosu, Fesleðen",
                ImageUrl = "images/pizzas/margherita.jpg",
                BasePrice = 120m
            },
            new Pizza
            {
                Id = 2,
                Name = "Pepperoni",
                Description = "Mozzarella, Domates Sosu, Pepperoni",
                ImageUrl = "images/pizzas/pepperoni.jpg",
                BasePrice = 140m
            },
            new Pizza
            {
                Id = 3,
                Name = "Dört Peynirli",
                Description = "Mozzarella, Cheddar, Parmesan, Gorgonzola",
                ImageUrl = "images/pizzas/four-cheese.jpg",
                BasePrice = 150m
            }
        );

        modelBuilder.Entity<ExtraIngredient>().HasData(
            new ExtraIngredient { Id = 1, Name = "Ekstra Peynir", Price = 15m },
            new ExtraIngredient { Id = 2, Name = "Mantar", Price = 10m },
            new ExtraIngredient { Id = 3, Name = "Zeytin", Price = 8m },
            new ExtraIngredient { Id = 4, Name = "Sucuk", Price = 18m }
        );
    }
}
