using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.Group;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Application.Services
{
    public class GroupService
    {
        private readonly SSODbContext _context;

        public GroupService(SSODbContext context)
        {
            _context = context;
        }

        // GET ALL GROUPS
        public async Task<List<GroupResponseDto>> GetAllGroupsAsync()
        {
            return await _context.Groups
                .Select(g => new GroupResponseDto
                {
                    GroupId = g.GroupId,
                    GroupName = g.GroupName,
                    Description = g.Description
                }).ToListAsync();
        }

        // GET GROUP BY ID
        public async Task<GroupResponseDto?> GetGroupByIdAsync(int groupId)
        {
            var group = await _context.Groups.FindAsync(groupId);
            if (group == null) return null;

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                Description = group.Description
            };
        }

        // ADD NEW GROUP
        public async Task<GroupResponseDto> AddGroupAsync(CreateGroupDto dto)
        {
            var group = new Group
            {
                GroupName = dto.GroupName,
                Description = dto.Description
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            return new GroupResponseDto
            {
                GroupId = group.GroupId,  // Auto-generated ID
                GroupName = group.GroupName,
                Description = group.Description
            };
        }
    }
}
