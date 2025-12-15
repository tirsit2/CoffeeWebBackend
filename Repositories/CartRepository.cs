using CoffeeWebBackend.Data;
using CoffeeWebBackend.Exceptions;
using CoffeeWebBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeWebBackend.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetCartAsync(string userId);
    Task<Cart> AddItemAsync(string userId, int productId, int quantity);
    Task<Cart> RemoveItemAsync(string userId, int productId);
    Task<Cart> ClearCartAsync(string userId);
}

public class CartRepository : ICartRepository
{
    private readonly CoffeeDbContext _context;

    public CartRepository(CoffeeDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartAsync(string userId)
    {
        return await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart> AddItemAsync(string userId, int productId, int quantity)
    {
        var cart = await GetCartAsync(userId);
        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                Items = new List<CartItem>()
            };
            _context.Carts.Add(cart);
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity
            });
        }
        
        await _context.SaveChangesAsync();
        
        return await GetCartAsync(userId) ?? throw new CartNotFoundException();
    }

    public async Task<Cart> RemoveItemAsync(string userId, int productId)
    {
        var cart = await GetCartAsync(userId) ?? throw new Exception("Cart not found");
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            cart.Items.Remove(item);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<Cart> ClearCartAsync(string userId)
    {
        var cart = await GetCartAsync(userId);
        if (cart != null)
        {
            cart.Items.Clear();
            await _context.SaveChangesAsync();
            return cart;
        }
        return new Cart { UserId = userId };
    }
}