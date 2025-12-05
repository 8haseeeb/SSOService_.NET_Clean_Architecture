using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;

namespace SSOService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // -------------------------
        // REGISTER USER
        // -------------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var user = await _userService.RegisterAsync(dto);
                return Ok(new
                {
                    message = "User registered successfully",
                    user = new
                    {
                        user.UserId,
                        user.Username,
                        user.Email,
                        user.FirstName,
                        user.LastName
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // -------------------------
        // LOGIN USER (returns Access + Refresh Tokens)
        // -------------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var tokens = await _userService.LoginAsync(dto);
                return Ok(new
                {
                    message = "Login successful",
                    accessToken = tokens.AccessToken,
                    refreshToken = tokens.RefreshToken,
                    expiresAtUtc = tokens.ExpiresAtUtc
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }
        // -------------------------
        // REFRESH TOKEN (Generate New Access Token)
        // -------------------------
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest dto)
        {
            if (string.IsNullOrEmpty(dto.RefreshToken))
                return BadRequest(new { error = "Refresh token is required" });

            try
            {
                var tokens = await _userService.RefreshTokenAsync(dto.RefreshToken);

                return Ok(new
                {
                    message = "Token refreshed successfully",
                    accessToken = tokens.AccessToken,
                    refreshToken = tokens.RefreshToken,
                    expiresAtUtc = tokens.ExpiresAtUtc
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { error = ex.Message });
            }
        }

        // -------------------------
        // OPTIONAL: Refresh & Revoke Endpoints
        // -------------------------
        // POST api/Auth/refresh
        // POST api/Auth/revoke
        // (can implement next if needed)
    }
}
