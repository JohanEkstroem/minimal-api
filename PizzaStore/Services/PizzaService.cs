using Microsoft.EntityFrameworkCore;
using PizzaStore.Dtos;
using PizzaStore.Mapping;
using PizzaStore.Models;

namespace PizzaStore.Services;

public interface IPizzaService
{
    Task<IEnumerable<PizzaDto>> GetAllPizzasAsync();
    Task<PizzaDto?> GetPizzaAsync(int id);
    Task<PizzaDto> CreatePizzaAsync(CreatePizzaDto pizza);
    Task<bool> DeletePizzaAsync(int id);
}

public class PizzaService(PizzaDb db) : IPizzaService
{
    private readonly PizzaDb _db = db;

    public async Task<PizzaDto> CreatePizzaAsync(CreatePizzaDto dto)
    {
        var pizza = dto.ToEntity();
        await _db.Pizzas.AddAsync(pizza);
        await _db.SaveChangesAsync();
        return pizza.ToDto();
    }

    public async Task<bool> DeletePizzaAsync(int id)
    {
        var pizza = await _db.Pizzas.FindAsync(id);
        if (pizza is null) return false;

        _db.Pizzas.Remove(pizza);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<PizzaDto>> GetAllPizzasAsync()
    {
        var pizzas = await _db.Pizzas.ToListAsync();
        return pizzas.Select(p => p.ToDto());
    }

    public async Task<PizzaDto?> GetPizzaAsync(int id)
    {
        var pizza = await _db.Pizzas.FindAsync(id);
        return pizza?.ToDto();
    }
}