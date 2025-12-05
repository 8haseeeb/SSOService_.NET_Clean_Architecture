using SSOService.Application.DTOs.User;

namespace SSOService.Application.Interfaces
{
    public interface IUserGroupDivisionService
    {
        Task<bool> AssignUserToGroupAndDivision(int userId, int groupId, int divisionId);
        Task<bool> RemoveUserFromGroupAndDivision(int userId, int groupId, int divisionId);
        Task<List<UserDto>> GetUsersByGroupAndDivision(int groupId, int divisionId);
    }
}
