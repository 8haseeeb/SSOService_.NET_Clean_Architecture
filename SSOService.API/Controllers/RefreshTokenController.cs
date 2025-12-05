using Microsoft.AspNetCore.Mvc;
using SSOService.Infrastructure.Data;     // SSODbContext
using SSOService.Domain.Entities;         // UserToken
using SSOService.Application.Interfaces;  // IUserService
using System;
using System.Linq;

namespace SSOService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshTokenController : ControllerBase
    {
        private readonly SSODbContext _dbContext;
        private readonly IUserService _userService;

        public RefreshTokenController(SSODbContext dbContext, IUserService userService)
        {
            _dbContext = dbContext;
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest(new { message = "Refresh token is required" });

            // Call UserService ka RefreshToken function
            try
            {
                var result = await _userService.RefreshTokenAsync(request.RefreshToken);

                return Ok(new
                {
                    accessToken = result.AccessToken,
                    refreshToken = result.RefreshToken,
                    expiresAtUtc = result.ExpiresAtUtc
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }

    public class RefreshTokenRequest
    {
        public string? RefreshToken { get; set; }
    }
}
