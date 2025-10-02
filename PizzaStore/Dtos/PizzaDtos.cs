namespace PizzaStore.Dtos;

public record PizzaDto(int Id, string Name, string Description);

public record CreatePizzaDto(string Name, string Description);
