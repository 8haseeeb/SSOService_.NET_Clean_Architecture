using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSOService.Infrastructure.Data;
using SSOService.Domain.Entities;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SSOService.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly SSODbContext _context;
        private readonly IUserGroupDivisionService _ugdService;

        // Inject DbContext + UserGroupDivisionService
        public UserController(SSODbContext context, IUserGroupDivisionService ugdService)
        {
            _context = context;
            _ugdService = ugdService;
        }

        // CREATE USER with Group & Division
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName ?? "",
                LastName = dto.LastName ?? "",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("defaultPassword") // better to hash now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Assign user to group & division
            await _ugdService.AssignUserToGroupAndDivision(user.UserId, dto.GroupId, dto.DivisionId);

            return Ok(new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            });
        }

        // GET ALL USERS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                }).ToListAsync();

            return Ok(users);
        }

        // GET USER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var dto = new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            };
            return Ok(dto);
        }

        // UPDATE USER
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.FirstName = dto.FirstName ?? "";
            user.LastName = dto.LastName ?? "";

            await _context.SaveChangesAsync();

            return Ok(new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            });
        }

        // DELETE USER
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok("User deleted");
        }
    }
}
