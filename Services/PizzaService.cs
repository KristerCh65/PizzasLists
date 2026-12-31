using Microsoft.EntityFrameworkCore;
using PizzasWebApi.Data;
using PizzasWebApi.Models;

namespace PizzasWebApi.Services;

public class PizzaService : IPizzaService
{
    private readonly PizzaContext _context;

    public PizzaService(PizzaContext context)
    {
        _context = context;
    }

    public Task<List<Pizza>> GetAllAsync() =>
        _context.Pizzas.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public Task<Pizza?> GetAsync(int id) =>
        _context.Pizzas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Pizza pizza)
    {
        // El id lo asigna la base de datos
        pizza.Id = 0;
        pizza.Price = Math.Round(pizza.Price, 2);
        _context.Pizzas.Add(pizza);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Pizza pizza)
    {
        var existing = await _context.Pizzas.FindAsync(pizza.Id);
        if (existing is null)
            return false;

        existing.Name = pizza.Name;
        existing.Ingredients = pizza.Ingredients;
        existing.Price = Math.Round(pizza.Price, 2);
        existing.IsGlutenFree = pizza.IsGlutenFree;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pizza = await _context.Pizzas.FindAsync(id);
        if (pizza is null)
            return false;

        _context.Pizzas.Remove(pizza);
        await _context.SaveChangesAsync();
        return true;
    }
}
