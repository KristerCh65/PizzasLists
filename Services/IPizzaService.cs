using PizzasWebApi.Models;

namespace PizzasWebApi.Services;

public interface IPizzaService
{
    Task<List<Pizza>> GetAllAsync();
    Task<Pizza?> GetAsync(int id);
    Task AddAsync(Pizza pizza);
    Task<bool> UpdateAsync(Pizza pizza);
    Task<bool> DeleteAsync(int id);
}
