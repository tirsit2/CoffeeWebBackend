namespace CoffeeWebBackend.DTOs;

public record LoginDto(
    string Email,
    string Password
);

public record RegisterDto(
    string Name,
    string Email,
    string Password,
    string Phone,
    string Address
);