using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Mappers;

public static class CartMapper
{
    public static CartDto ToDto(Cart cart)
    {
        return new CartDto(
            cart.Id,
            cart.UserId,
            cart.Items.Select(i => new CartItemDto(
                i.Id,
                i.Product?.Name ?? "Unknown",
                i.Product?.Price ?? 0,
                i.Quantity,
                i.ProductId,
                i.Product?.Image ?? string.Empty
            )).ToList(),
            cart.CreatedAt
        );
    }
}