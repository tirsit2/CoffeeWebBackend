namespace CoffeeWebBackend.DTOs;

public record OrderItemDto(
    int ProductId,
    string Name,
    decimal Price,
    int Quantity
);

public record OrderCreateItemDto(
    int ProductId,
    int Quantity
);