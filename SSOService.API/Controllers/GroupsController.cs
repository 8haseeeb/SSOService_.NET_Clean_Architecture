using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.Group;
using SSOService.Application.DTOs.User;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly SSODbContext _context;

        public GroupController(SSODbContext context)
        {
            _context = context;
        }

        // -----------------------------
        // CREATE GROUP
        // -----------------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGroupDto dto)
        {
            var group = new Group
            {
                GroupName = dto.GroupName,
                Description = dto.Description
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            // Response DTO with auto-generated ID
            var response = new GroupResponseDto
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                Description = group.Description
            };

            return Ok(response);
        }

        // -----------------------------
        // GET ALL GROUPS
        // -----------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var groups = await _context.Groups
                .Select(g => new GroupResponseDto
                {
                    GroupId = g.GroupId,
                    GroupName = g.GroupName,
                    Description = g.Description
                })
                .ToListAsync();

            return Ok(groups);
        }

        // -----------------------------
        // GET GROUP BY ID
        // -----------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            var dto = new GroupResponseDto
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                Description = group.Description
            };

            return Ok(dto);
        }

        // -----------------------------
        // UPDATE GROUP
        // -----------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateGroupDto dto)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            group.GroupName = dto.GroupName;
            group.Description = dto.Description;

            await _context.SaveChangesAsync();

            // Response DTO with ID
            var response = new GroupResponseDto
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                Description = group.Description
            };

            return Ok(response);
        }

        // -----------------------------
        // DELETE GROUP
        // -----------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Group with ID {id} deleted successfully." });
        }
    }
}
