using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Application.Services
{
    public class UserGroupDivisionService : IUserGroupDivisionService
    {
        private readonly SSODbContext _context;

        public UserGroupDivisionService(SSODbContext context)
        {
            _context = context;
        }

        // Assign user to group + division (also update DB table)
        public async Task<bool> AssignUserToGroupAndDivision(int userId, int groupId, int divisionId)
        {
            // Check if already exists in UserGroupDivision table
            var exists = await _context.UserGroupDivisions
                .AnyAsync(x => x.UserId == userId && x.GroupId == groupId && x.DivisionId == divisionId);

            if (exists) return false;

            // Insert into table
            var entity = new UserGroupDivision
            {
                UserId = userId,
                GroupId = groupId,
                DivisionId = divisionId
            };

            _context.UserGroupDivisions.Add(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // Remove user from group + division (also update DB table)
        public async Task<bool> RemoveUserFromGroupAndDivision(int userId, int groupId, int divisionId)
        {
            var record = await _context.UserGroupDivisions
                .FirstOrDefaultAsync(x => x.UserId == userId && x.GroupId == groupId && x.DivisionId == divisionId);

            if (record == null) return false;

            _context.UserGroupDivisions.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get users by group AND division (dynamic + DB intersection)
        public async Task<List<UserDto>> GetUsersByGroupAndDivision(int groupId, int divisionId)
        {
            // Step 1: Users in the group
            var groupUsers = await _context.UserGroups
                .Where(g => g.GroupId == groupId)
                .Select(g => g.UserId)
                .ToListAsync();

            // Step 2: Users in the division
            var divisionUsers = await _context.UserDivisions
                .Where(d => d.DivisionId == divisionId)
                .Select(d => d.UserId)
                .ToListAsync();

            // Step 3: Intersection
            var userIds = groupUsers.Intersect(divisionUsers).ToList();

            // Step 4: Insert missing entries in UserGroupDivision table
            var existingRecords = await _context.UserGroupDivisions
                .Where(x => x.GroupId == groupId && x.DivisionId == divisionId)
                .Select(x => x.UserId)
                .ToListAsync();

            var missingIds = userIds.Except(existingRecords).ToList();

            foreach (var uid in missingIds)
            {
                _context.UserGroupDivisions.Add(new UserGroupDivision
                {
                    UserId = uid,
                    GroupId = groupId,
                    DivisionId = divisionId
                });
            }

            if (missingIds.Any())
                await _context.SaveChangesAsync();

            // Step 5: Return users
            return await _context.Users
                .Where(u => userIds.Contains(u.UserId))
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                }).ToListAsync();
        }
    }
}
