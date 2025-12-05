using SSOService.Application.DTOs.User;

namespace SSOService.Application.Interfaces
{
    public interface IUserGroupService
    {
        Task<bool> AssignUserToGroup(int userId, int groupId);
        Task<bool> RemoveUserFromGroup(int userId, int groupId);
        Task<List<UserDto>> GetUsersByGroupAsync(int groupId);
    }
}
