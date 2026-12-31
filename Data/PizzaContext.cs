using Microsoft.EntityFrameworkCore;
using PizzasWebApi.Models;

namespace PizzasWebApi.Data;

public class PizzaContext : DbContext
{
    public PizzaContext(DbContextOptions<PizzaContext> options) : base(options)
    {
    }

    public DbSet<Pizza> Pizzas => Set<Pizza>();

    // Pizzas de ejemplo que se guardan al crear la base de datos
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pizza>().HasData(
            new Pizza { Id = 1, Name = "Classic Italian", Ingredients = "Salsa de tomate, mozzarella, pepperoni, albahaca", Price = 189m, IsGlutenFree = false },
            new Pizza { Id = 2, Name = "Veggie", Ingredients = "Salsa de tomate, mozzarella, chile verde, cebolla, hongos", Price = 175m, IsGlutenFree = true });
    }
}
