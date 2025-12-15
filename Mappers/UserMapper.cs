using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Models;

namespace CoffeeWebBackend.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(User user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.Name,
            user.Phone,
            user.Address,
            user.Role,
            user.CreatedAt
        );
    }

    public static void UpdateFromDto(User user, UpdateUserDto dto)
    {
        user.Name = dto.Name;
        user.Phone = dto.Phone;
        user.Address = dto.Address;
    }
}