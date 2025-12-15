namespace CoffeeWebBackend.Models;

public class Cart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string UserId { get; set; }
    public List<CartItem> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}