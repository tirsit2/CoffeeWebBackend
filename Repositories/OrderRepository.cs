using CoffeeWebBackend.Data;
using CoffeeWebBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeWebBackend.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetByUserIdAsync(string userId);
    Task<Order?> GetByIdForUserAsync(int id, string userId);
    Task<Order> CreateAsync(Order order);
    Task<bool> UpdateStatusAsync(int id, string newStatus);
    Task<bool> DeleteAsync(int id);
}

public class OrderRepository : IOrderRepository
{
    private readonly CoffeeDbContext _context;

    public OrderRepository(CoffeeDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.CartItems)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.CartItems)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Order>> GetByUserIdAsync(string userId)
    {
        return await _context.Orders
            .Include(o => o.CartItems)
            .Where(o => o.UserId == userId)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdForUserAsync(int id, string userId)
    {
        return await _context.Orders
            .Include(o => o.CartItems)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> UpdateStatusAsync(int id, string newStatus)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return false;

        order.Status = newStatus;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }
}