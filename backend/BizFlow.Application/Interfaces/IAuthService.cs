using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto request);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto request);
        Task<bool> ResetPasswordAsync(ResetPasswordDto request);
        Task<bool> LogoutAsync(Guid userId);
        Task<UserDto?> GetUserByIdAsync(Guid userId);
        
        // Role Management
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(Guid id);
        Task<RoleDto> CreateRoleAsync(CreateRoleDto request);
        Task<RoleDto?> UpdateRoleAsync(Guid id, UpdateRoleDto request);
        Task<bool> DeleteRoleAsync(Guid id);
        
        // Permission Management
        Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync();
        Task<IEnumerable<PermissionDto>> GetPermissionsByRoleAsync(Guid roleId);
        
        // User Role Management
        Task<bool> AssignRoleToUserAsync(AssignRoleDto request);
        Task<bool> RemoveRoleFromUserAsync(Guid userId, Guid roleId);
        Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userId);
        Task<bool> HasPermissionAsync(Guid userId, string permission);
    }
}
