using CoffeeWebBackend.DTOs;

namespace CoffeeWebBackend.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public required string Image { get; set; }
    public string? Description { get; set; }
    public int Stock { get; set; }
    public required string Category { get; set; }
}