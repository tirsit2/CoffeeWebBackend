namespace CoffeeWebBackend.DTOs;

public record CartItemDto(
    int Id,
    string Name,
    decimal Price,
    int Quantity,
    int ProductId,
    string? ImageUrl = null
);

public record AddCartItemDto(
    int ProductId,
    int Quantity
);