using PizzaStore.Dtos;
using PizzaStore.Models;

namespace PizzaStore.Mapping;

public static class PizzaMapping
{
    public static PizzaDto ToDto(this Pizza pizza) => new(pizza.Id, pizza.Name, pizza.Description);

    public static Pizza ToEntity(this CreatePizzaDto dto) => new() { Name = dto.Name, Description = dto.Description };
}