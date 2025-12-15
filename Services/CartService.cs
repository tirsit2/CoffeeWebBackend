using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Exceptions;
using CoffeeWebBackend.Mappers;
using CoffeeWebBackend.Models;
using CoffeeWebBackend.Repositories; 

namespace CoffeeWebBackend.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId);
    Task<CartDto> AddItemAsync(string userId, AddCartItemDto dto);
    Task<CartDto> RemoveItemAsync(string userId, int productId);
    Task<CartDto> ClearCartAsync(string userId);
}

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IProductRepository _productRepo;

    public CartService(ICartRepository cartRepo, IProductRepository productRepo)
    {
        _cartRepo = cartRepo;
        _productRepo = productRepo;
    }

    public async Task<CartDto> GetCartAsync(string userId)
    {
        var cart = await _cartRepo.GetCartAsync(userId) ?? new Cart { UserId = userId };

        return CartMapper.ToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(string userId, AddCartItemDto dto)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new ProductNotFoundException();

        var cart = await _cartRepo.AddItemAsync(userId, dto.ProductId, dto.Quantity);

        return CartMapper.ToDto(cart);
    }

    public async Task<CartDto> RemoveItemAsync(string userId, int productId)
    {
        var cart = await _cartRepo.RemoveItemAsync(userId, productId);

        if (cart == null)
            throw new CartNotFoundException();

        return CartMapper.ToDto(cart);
    }

    public async Task<CartDto> ClearCartAsync(string userId)
    {
        var cart = await _cartRepo.ClearCartAsync(userId);

        return CartMapper.ToDto(cart);
    }
}