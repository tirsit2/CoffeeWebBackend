using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Mappers;

public class OrderMapper
{
    public static Order ToEntity(string customerName, string email, string address, string phone, string userId, CartDto cart)
    {
        return new Order
        {
            CustomerName = customerName,
            Email = email,
            Address = address,
            Phone = phone,
            Date = DateTime.UtcNow,
            Status = "pending",
            UserId = userId,
            CartItems = cart.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Name = item.Name,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList(),
            Total = cart.Items.Sum(i => i.Price * i.Quantity)
        };
    }

    public static OrderDto ToDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.CustomerName,
            order.Email,
            order.Address,
            order.Phone,
            order.Date,
            order.Status,
            order.Total,
            order.CartItems.Select(i => new OrderItemDto(
                i.ProductId,
                i.Name,
                i.Price,
                i.Quantity
            )).ToList(),
            order.UserId
        );
    }
}