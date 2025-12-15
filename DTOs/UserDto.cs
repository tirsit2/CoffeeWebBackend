namespace CoffeeWebBackend.DTOs;

public record UserDto(
    int Id,
    string Email,
    string Name,
    string Phone,
    string Address,
    string Role,
    DateTime CreatedAt
);

public record UpdateUserDto(
    string Name,
    string Phone,
    string Address
);