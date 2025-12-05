using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;

namespace SSOService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDivisionController : ControllerBase
    {
        private readonly IUserDivisionService _userDivisionService;

        public UserDivisionController(IUserDivisionService userDivisionService)
        {
            _userDivisionService = userDivisionService ??
                throw new ArgumentNullException(nameof(userDivisionService));
        }

        // ---------------------------------------------------------
        // ASSIGN USER TO DIVISION
        // ---------------------------------------------------------
        [HttpPost("assign")]
        public async Task<IActionResult> AssignUserToDivision([FromQuery] int userId, [FromQuery] int divisionId)
        {
            var result = await _userDivisionService.AssignUserToDivision(userId, divisionId);

            if (!result)
                return BadRequest(new { message = "User is already assigned to this division." });

            return Ok(new { message = "User assigned to division successfully." });
        }

        // ---------------------------------------------------------
        // REMOVE USER FROM DIVISION
        // ---------------------------------------------------------
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveUserFromDivision([FromQuery] int userId, [FromQuery] int divisionId)
        {
            var result = await _userDivisionService.RemoveUserFromDivision(userId, divisionId);

            if (!result)
                return NotFound(new { message = "User not found in this division." });

            return Ok(new { message = "User removed from division successfully." });
        }

        // ---------------------------------------------------------
        // GET USERS BY DIVISION ID
        // ---------------------------------------------------------
        [HttpGet("users/{divisionId}")]
        public async Task<IActionResult> GetUsersByDivision(int divisionId)
        {
            var users = await _userDivisionService.GetUsersByDivision(divisionId);

            if (users == null || !users.Any())
                return NotFound(new { message = "No users found for this division." });

            return Ok(users);
        }
    }
}
