using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IAuthService _authService;

        public UsersController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var roles = await _authService.GetUserRolesAsync(userId.Value);
            return Ok(new { userId, roles });
        }

        [HttpGet("{userId:guid}/roles")]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetUserRoles(Guid userId)
        {
            var roles = await _authService.GetUserRolesAsync(userId);
            return Ok(roles);
        }

        [HttpPost("{userId:guid}/roles/{roleId:guid}")]
        public async Task<IActionResult> AssignRole(Guid userId, Guid roleId)
        {
            var result = await _authService.AssignRoleToUserAsync(new AssignRoleDto
            {
                UserId = userId,
                RoleId = roleId
            });

            if (!result)
                return BadRequest(new { message = "Failed to assign role" });

            return Ok(new { message = "Role assigned successfully" });
        }

        [HttpDelete("{userId:guid}/roles/{roleId:guid}")]
        public async Task<IActionResult> RemoveRole(Guid userId, Guid roleId)
        {
            var result = await _authService.RemoveRoleFromUserAsync(userId, roleId);
            if (!result)
                return BadRequest(new { message = "Failed to remove role" });

            return Ok(new { message = "Role removed successfully" });
        }

        [HttpGet("permissions/{permission}")]
        public async Task<IActionResult> HasPermission(string permission)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var hasPermission = await _authService.HasPermissionAsync(userId.Value, permission);
            return Ok(new { hasPermission });
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return null;
            return userId;
        }
    }
}
