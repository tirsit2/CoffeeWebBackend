namespace CoffeeWebBackend.DTOs;

public record CartDto(
    Guid Id,
    string UserId,
    List<CartItemDto> Items,
    DateTime CreatedAt
);

public record UpdateCartDto(
    int ProductId,
    int Quantity
);