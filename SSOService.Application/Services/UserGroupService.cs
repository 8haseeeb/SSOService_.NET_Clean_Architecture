using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Application.Services
{
    public class UserGroupService : IUserGroupService
    {
        private readonly SSODbContext _context;

        public UserGroupService(SSODbContext context)
        {
            _context = context;
        }

        // -----------------------------------------------------
        // Assign User to Group
        // -----------------------------------------------------
        public async Task<bool> AssignUserToGroup(int userId, int groupId)
        {
            var exists = await _context.UserGroups
                .AnyAsync(x => x.UserId == userId && x.GroupId == groupId);

            if (exists) return false;

            var record = new UserGroup
            {
                UserId = userId,
                GroupId = groupId
            };

            _context.UserGroups.Add(record);
            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------
        // Remove User from Group
        // -----------------------------------------------------
        public async Task<bool> RemoveUserFromGroup(int userId, int groupId)
        {
            var record = await _context.UserGroups
                .FirstOrDefaultAsync(x => x.UserId == userId && x.GroupId == groupId);

            if (record == null) return false;

            _context.UserGroups.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }

     
        // Get ALL USERS by GroupId  (SIR KA REQUIREMENT)
       
        public async Task<List<UserDto>> GetUsersByGroupAsync(int groupId)
        {
            var users = await _context.UserGroups
                .Where(ug => ug.GroupId == groupId)
                .Select(ug => ug.User)
                .ToListAsync();

            return users.Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
              
            }).ToList();
        }
    }
}
