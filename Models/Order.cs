namespace CoffeeWebBackend.Models;

public class Order
{
    public int Id { get; set; }                
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "pending"; 
    public decimal Total { get; set; }
    public required string UserId { get; set; }
    public List<OrderItem> CartItems { get; set; } = new();
}