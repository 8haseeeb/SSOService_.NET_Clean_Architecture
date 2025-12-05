using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SSOService.Application.Services
{
    public class UserService : IUserService
    {
        private readonly SSODbContext _context;
        private readonly IConfiguration _config;

        private readonly string _jwtSecret;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;
        private readonly int _jwtExpiryMinutes;

        public UserService(SSODbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;

            _jwtSecret = _config["JwtSettings:Secret"]!;
            _jwtIssuer = _config["JwtSettings:Issuer"]!;
            _jwtAudience = _config["JwtSettings:Audience"]!;
            _jwtExpiryMinutes = int.Parse(_config["JwtSettings:ExpiryMinutes"] ?? "60");
        }

        // ==================== GET ALL USERS ====================
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Username = u.Username!,
                    Email = u.Email!,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                }).ToListAsync();
        }

        // ==================== GET USER BY ID ====================
        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        // ==================== ADD USER ====================
        public async Task<UserDto> AddUserAsync(User user)
        {
            if (!string.IsNullOrEmpty(user.PasswordHash))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        // ==================== REGISTER USER ====================
        public async Task<UserDto> RegisterAsync(UserRegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email))
                throw new Exception("Username or Email already exists.");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        // ==================== LOGIN ====================
        public async Task<LoginResponseDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username || u.Email == dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash!))
                throw new Exception("Invalid credentials");

            var refreshDays = int.Parse(_config["JwtSettings:RefreshTokenExpiryDays"] ?? "7");

            // Generate Access Token
            var accessToken = GenerateJwtToken(user);

            // Generate Refresh Token
            var refreshToken = GenerateRefreshToken();

            var userToken = new UserToken
            {
                UserId = user.UserId,
                RefreshToken = refreshToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            };

            _context.UserTokens.Add(userToken);
            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtExpiryMinutes)
            };
        }

        // ==================== REFRESH TOKEN ====================
        public async Task<LoginResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var tokenRecord = await _context.UserTokens
                .FirstOrDefaultAsync(t => t.RefreshToken == refreshToken && t.ExpiresAt > DateTime.UtcNow);

            if (tokenRecord == null)
                throw new Exception("Invalid or expired refresh token");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == tokenRecord.UserId);
            if (user == null) throw new Exception("User not found");

            var newAccessToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            tokenRecord.RefreshToken = newRefreshToken;
            tokenRecord.CreatedAt = DateTime.UtcNow;
            tokenRecord.ExpiresAt = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtExpiryMinutes)
            };
        }

        // ==================== HELPER: GENERATE JWT ====================
        private string GenerateJwtToken(User user)
        {
            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSecret);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("UserId", user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddMinutes(_jwtExpiryMinutes),
                Issuer = _jwtIssuer,
                Audience = _jwtAudience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = handler.CreateToken(descriptor);
            return handler.WriteToken(token);
        }

        // ==================== HELPER: GENERATE REFRESH TOKEN ====================
        private string GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }

        // ==================== UPDATE USER ====================
        public async Task<UserDto> UpdateUserAsync(int id, User updated)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) throw new Exception("User not found");

            user.Username = updated.Username;
            user.Email = updated.Email;
            user.FirstName = updated.FirstName;
            user.LastName = updated.LastName;

            if (!string.IsNullOrEmpty(updated.PasswordHash))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updated.PasswordHash);

            await _context.SaveChangesAsync();

            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
        }

        // ==================== DELETE USER ====================
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
