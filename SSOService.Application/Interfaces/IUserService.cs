using SSOService.Application.DTOs.User;
using SSOService.Domain.Entities;

namespace SSOService.Application.Interfaces
{
    public interface IUserService
    {
        // -------------------------
        // CRUD operations
        // -------------------------
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<UserDto> AddUserAsync(User user);
        Task<UserDto> UpdateUserAsync(int userId, User user);
        Task<bool> DeleteUserAsync(int userId);

        Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);

        // -------------------------
        // Auth operations
        // -------------------------
        Task<UserDto> RegisterAsync(UserRegisterDto registerDto);

        // Now returns both access + refresh tokens
        Task<LoginResponseDto> LoginAsync(UserLoginDto loginDto);
    }
}
