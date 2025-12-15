using CoffeeWebBackend.DTOs;
using CoffeeWebBackend.Mappers;
using CoffeeWebBackend.Models;
using CoffeeWebBackend.Repositories;

namespace CoffeeWebBackend.Services;

public interface IUserService
{
    Task<User?> RegisterAsync(RegisterDto dto);
    Task<string?> AuthenticateAsync(string email, string password);
    Task<UserDto?> GetUserProfileAsync(int userId);
    Task<UserDto?> UpdateUserProfileAsync(int userId, UpdateUserDto dto);
}

public class UserService : IUserService
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepo;

    public UserService(IAuthService authService, IUserRepository userRepo)
    {
        _authService = authService;
        _userRepo = userRepo;
    }

    public async Task<User?> RegisterAsync(RegisterDto dto)
    {
        var user = new User
        {
            Email = dto.Email,
            Name = dto.Name,
            Phone = dto.Phone,
            Address = dto.Address,
            Role = "user"
        };

        var createdUser = await _authService.RegisterAsync(user, dto.Password);
        return createdUser;
    }

    public async Task<string?> AuthenticateAsync(string email, string password)
    {
        return await _authService.LoginAsync(email, password);
    }

    public async Task<UserDto?> GetUserProfileAsync(int userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        return user != null ? UserMapper.ToDto(user) : null;
    }

    public async Task<UserDto?> UpdateUserProfileAsync(int userId, UpdateUserDto dto)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) return null;

        UserMapper.UpdateFromDto(user, dto);
        await _userRepo.UpdateAsync(user);
        return UserMapper.ToDto(user);
    }
}