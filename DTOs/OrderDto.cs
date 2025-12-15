namespace CoffeeWebBackend.DTOs;

public record OrderDto(
    int Id,
    string CustomerName,
    string Email,
    string Address,
    string Phone,
    DateTime Date,
    string Status,
    decimal Total,
    List<OrderItemDto> CartItems,
    string UserId
);

public record OrderCreateDto;

public record OrderUpdateStatusDto(string Status);