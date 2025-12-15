using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Exceptions;
using CoffeeWebBackend.Mappers;
using CoffeeWebBackend.Repositories;

namespace CoffeeWebBackend.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();                 
    Task<List<OrderDto>> GetByUserIdAsync(string userId);  
    Task<OrderDto?> GetByIdAsync(int id);               
    Task<OrderDto?> GetByIdForUserAsync(int id, string userId); 
    Task<OrderDto> CreateAsync(string userId, string customerName, string email, string address, string phone, CartDto cart);
    Task<bool> UpdateStatusAsync(int id, string newStatus); 
    Task<bool> DeleteAsync(int id);                      
}

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IEmailService _emailService;

    public OrderService(IOrderRepository orderRepo, IEmailService emailService)
    {
        _orderRepo = orderRepo;
        _emailService = emailService;
    }

    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _orderRepo.GetAllAsync();
        return orders.Select(OrderMapper.ToDto).ToList();
    }

    public async Task<List<OrderDto>> GetByUserIdAsync(string userId)
    {
        var orders = await _orderRepo.GetByUserIdAsync(userId);
        return orders.Select(OrderMapper.ToDto).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepo.GetByIdAsync(id);
        return order is null ? null : OrderMapper.ToDto(order);
    }

    public async Task<OrderDto?> GetByIdForUserAsync(int id, string userId)
    {
        var order = await _orderRepo.GetByIdForUserAsync(id, userId);
        return order is null ? null : OrderMapper.ToDto(order);
    }

    public async Task<OrderDto> CreateAsync(string userId, string customerName, string email, string address, string phone, CartDto cart)
    {
        if (cart.Items == null || !cart.Items.Any())
            throw new AppException("Cannot create order from empty cart.");

        var order = OrderMapper.ToEntity(customerName, email, address, phone, userId, cart);

        var created = await _orderRepo.CreateAsync(order);

        string emailBody = OrderEmailBuilder.BuildOrderConfirmationEmail(created);
        await _emailService.SendEmailAsync(order.Email, "Your Coffee Shop Order Confirmation", emailBody);

        return OrderMapper.ToDto(created);
    }    
    public async Task<bool> UpdateStatusAsync(int id, string newStatus)
    {
        var order = await _orderRepo.GetByIdAsync(id);
        if (order == null)
            return false;

        order.Status = newStatus;
        var updated = await _orderRepo.UpdateStatusAsync(id, newStatus);

        if (updated)
        {
            string subject = $"Your Coffee Shop Order #{order.Id} is now {newStatus.ToUpper()}";
            string body = OrderEmailBuilder.BuildStatusUpdateEmail(order);
            await _emailService.SendEmailAsync(order.Email, subject, body);
        }

        return updated;
    }

    // Delete order (Admin only)
    public async Task<bool> DeleteAsync(int id)
    {
        return await _orderRepo.DeleteAsync(id);
    }
}