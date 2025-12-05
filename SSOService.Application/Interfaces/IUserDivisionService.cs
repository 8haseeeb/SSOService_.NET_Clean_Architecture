using SSOService.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.User;

namespace SSOService.Application.Interfaces
{
    public interface IUserDivisionService
    {
        Task<bool> AssignUserToDivision(int userId, int divisionId);
        Task<bool> RemoveUserFromDivision(int userId, int divisionId);
        Task<List<UserDto>> GetUsersByDivision(int divisionId);
    }
}
