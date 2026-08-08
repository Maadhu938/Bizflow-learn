using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);
            if (response == null)
                return Unauthorized(new { message = "Invalid email or password" });
            return Ok(response);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            var response = await _authService.RefreshTokenAsync(request);
            if (response == null)
                return Unauthorized(new { message = "Invalid token" });
            return Ok(response);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            await _authService.LogoutAsync(userId.Value);
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId.Value, request);
            if (!result)
                return BadRequest(new { message = "Failed to change password" });

            return Ok(new { message = "Password changed successfully" });
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request)
        {
            await _authService.ForgotPasswordAsync(request);
            return Ok(new { message = "If the email exists, a password reset link has been sent" });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            if (!result)
                return BadRequest(new { message = "Invalid or expired token" });

            return Ok(new { message = "Password reset successfully" });
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var user = await _authService.GetUserByIdAsync(userId.Value);
            if (user == null)
                return NotFound(new { message = "User not found" });

            var roles = await _authService.GetUserRolesAsync(userId.Value);
            return Ok(new { user, roles });
        }

        // Role Management
        [HttpGet("roles")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAllRoles()
        {
            var roles = await _authService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("roles/{id:guid}")]
        [Authorize]
        public async Task<ActionResult<RoleDto>> GetRoleById(Guid id)
        {
            var role = await _authService.GetRoleByIdAsync(id);
            if (role == null)
                return NotFound();
            return Ok(role);
        }

        [HttpPost("roles")]
        [Authorize]
        public async Task<ActionResult<RoleDto>> CreateRole([FromBody] CreateRoleDto request)
        {
            var role = await _authService.CreateRoleAsync(request);
            return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, role);
        }

        [HttpPut("roles/{id:guid}")]
        [Authorize]
        public async Task<ActionResult<RoleDto>> UpdateRole(Guid id, [FromBody] UpdateRoleDto request)
        {
            var role = await _authService.UpdateRoleAsync(id, request);
            if (role == null)
                return NotFound();
            return Ok(role);
        }

        [HttpDelete("roles/{id:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var result = await _authService.DeleteRoleAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // Permission Management
        [HttpGet("permissions")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetAllPermissions()
        {
            var permissions = await _authService.GetAllPermissionsAsync();
            return Ok(permissions);
        }

        [HttpGet("roles/{roleId:guid}/permissions")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetPermissionsByRole(Guid roleId)
        {
            var permissions = await _authService.GetPermissionsByRoleAsync(roleId);
            return Ok(permissions);
        }

        // User Role Management
        [HttpPost("users/assign-role")]
        [Authorize]
        public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleDto request)
        {
            var result = await _authService.AssignRoleToUserAsync(request);
            if (!result)
                return BadRequest(new { message = "Failed to assign role" });
            return Ok(new { message = "Role assigned successfully" });
        }

        [HttpPost("users/{userId:guid}/remove-role/{roleId:guid}")]
        [Authorize]
        public async Task<IActionResult> RemoveRoleFromUser(Guid userId, Guid roleId)
        {
            var result = await _authService.RemoveRoleFromUserAsync(userId, roleId);
            if (!result)
                return BadRequest(new { message = "Failed to remove role" });
            return Ok(new { message = "Role removed successfully" });
        }

        [HttpGet("users/{userId:guid}/roles")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetUserRoles(Guid userId)
        {
            var roles = await _authService.GetUserRolesAsync(userId);
            return Ok(roles);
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
