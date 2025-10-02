using Microsoft.EntityFrameworkCore;
using PizzaStore.Dtos;
using PizzaStore.Models;
using PizzaStore.Services;

namespace PizzaStore.Endpoints;

public static class PizzaEndpoints
{
    public static IEndpointRouteBuilder MapPizzaEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/pizzas");
        group.MapGet("/", GetAllPizzas);
        group.MapGet("/{id}", GetPizza);
        group.MapDelete("/{id}", DeletePizza);
        group.MapPost("/", CreatePizza);
        return routes;
    }

    static async Task<IResult> GetPizza(int id, IPizzaService service)
    {
        var pizza = await service.GetPizzaAsync(id);
        return pizza is not null
            ? TypedResults.Ok(pizza)
            : TypedResults.NotFound();
    }

    static async Task<IResult> GetAllPizzas(IPizzaService service)
    {
        var pizzas = await service.GetAllPizzasAsync();
        return TypedResults.Ok(pizzas);
    }

    static async Task<IResult> DeletePizza(int id, IPizzaService service)
    {
        var deleted = await service.DeletePizzaAsync(id);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    static async Task<IResult> CreatePizza(CreatePizzaDto dto, IPizzaService service)
    {
        var pizza = await service.CreatePizzaAsync(dto);
        return TypedResults.Created($"/pizzas/{pizza.Id}", pizza);
    }
}