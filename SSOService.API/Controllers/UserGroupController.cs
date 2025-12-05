using Microsoft.AspNetCore.Mvc;
using SSOService.Application.Interfaces;

namespace SSOService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserGroupController : ControllerBase
    {
        private readonly IUserGroupService _userGroupService;

        public UserGroupController(IUserGroupService userGroupService)
        {
            _userGroupService = userGroupService;
        }

        // -----------------------------------------------------
        // Assign User → Group
        // -----------------------------------------------------
        [HttpPost("assign")]
        public async Task<IActionResult> Assign(int userId, int groupId)
        {
            var result = await _userGroupService.AssignUserToGroup(userId, groupId);

            if (!result)
                return BadRequest("User is already assigned to this group.");

            return Ok("Assigned");
        }

        // -----------------------------------------------------
        // Remove User → Group
        // -----------------------------------------------------
        [HttpDelete("remove")]
        public async Task<IActionResult> Remove(int userId, int groupId)
        {
            var result = await _userGroupService.RemoveUserFromGroup(userId, groupId);

            if (!result)
                return NotFound("Record not found.");

            return Ok("Removed");
        }

        // -----------------------------------------------------
        
        // GET ALL USERS IN A GROUP
        // -----------------------------------------------------
        [HttpGet("users/{groupId}")]
        public async Task<IActionResult> GetUsersByGroup(int groupId)
        {
            var users = await _userGroupService.GetUsersByGroupAsync(groupId);
            return Ok(users);
        }
    }
}
