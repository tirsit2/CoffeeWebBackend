namespace CoffeeWebBackend.DTOs;

public record ProductDto(
    int Id,
    string Name,
    decimal Price,
    string Image,
    string Description,
    int Stock,
    string Category
);

public record ProductCreateDto(
    string Name,
    decimal Price,
    string Image,
    string Description,
    int Stock,
    string Category);

public record ProductUpdateDto(
    string? Name,
    decimal? Price,
    string? Image,
    string? Description,
    int? Stock,
    string? Category);