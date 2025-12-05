using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Application.Services
{
    public class UserDivisionService : IUserDivisionService
    {
        private readonly SSODbContext _context;

        public UserDivisionService(SSODbContext context)
        {
            _context = context;
        }

        // ------------------------------
        // ASSIGN USER TO DIVISION
        // ------------------------------
        public async Task<bool> AssignUserToDivision(int userId, int divisionId)
        {
            var exists = await _context.UserDivisions
                .AnyAsync(x => x.UserId == userId && x.DivisionId == divisionId);

            if (exists)
                return false;

            var entity = new UserDivision
            {
                UserId = userId,
                DivisionId = divisionId
            };

            _context.UserDivisions.Add(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // ------------------------------
        // REMOVE USER FROM DIVISION
        // ------------------------------
        public async Task<bool> RemoveUserFromDivision(int userId, int divisionId)
        {
            var record = await _context.UserDivisions
                .FirstOrDefaultAsync(x => x.UserId == userId && x.DivisionId == divisionId);

            if (record == null)
                return false;

            _context.UserDivisions.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }

        // ------------------------------
        // GET ALL USERS BY DIVISION
        // ------------------------------
        public async Task<List<UserDto>> GetUsersByDivision(int divisionId)
        {
            var users = await _context.UserDivisions
                .Where(x => x.DivisionId == divisionId)
                .Include(x => x.User)
                .Select(x => new UserDto
                {
                    UserId = x.User!.UserId,
                    Username = x.User.Username,
                    Email = x.User.Email,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName
                })
                .ToListAsync();

            return users;
        }
    }
}
