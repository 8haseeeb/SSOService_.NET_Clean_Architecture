using Microsoft.AspNetCore.Mvc;
using SSOService.Application.Interfaces;

namespace SSOService.API.Controllers
{
    [ApiController]
    [Route("api/user-group-division")]
    public class UserGroupDivisionController : ControllerBase
    {
        private readonly IUserGroupDivisionService _service;

        public UserGroupDivisionController(IUserGroupDivisionService service)
        {
            _service = service;
        }

        [HttpPost("assign-user")]
        public async Task<IActionResult> Assign(int userId, int groupId, int divisionId)
        {
            var result = await _service.AssignUserToGroupAndDivision(userId, groupId, divisionId);

            if (!result)
                return BadRequest(new { message = "User already assigned." });

            return Ok(new { message = "Assigned successfully." });
        }

        [HttpDelete("remove-user")]
        public async Task<IActionResult> Remove(int userId, int groupId, int divisionId)
        {
            var result = await _service.RemoveUserFromGroupAndDivision(userId, groupId, divisionId);

            if (!result)
                return NotFound(new { message = "Record not found." });

            return Ok(new { message = "Removed successfully." });
        }

        [HttpGet("users/{divisionId}/{groupId}")]
        public async Task<IActionResult> GetUsers(int divisionId, int groupId)
        {
            var users = await _service.GetUsersByGroupAndDivision(groupId, divisionId);
            return Ok(users);
        }
    }
}
