using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BizFlow.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var user = (await _unitOfWork.Repository<User>()
                .FindAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.IsActive))
                .FirstOrDefault();

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                return null;

            user.LastLoginAt = DateTime.UtcNow;
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToUserDto(user)
            };
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = (await _unitOfWork.Repository<User>()
                .FindAsync(u => u.Email.ToLower() == request.Email.ToLower()))
                .FirstOrDefault();

            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                EmailConfirmed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<User>().AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Assign default role
            var defaultRole = (await _unitOfWork.Repository<Role>()
                .FindAsync(r => r.Name == "User" && r.IsActive))
                .FirstOrDefault();

            if (defaultRole != null)
            {
                await _unitOfWork.Repository<UserRole>().AddAsync(new UserRole
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    RoleId = defaultRole.Id
                });
                await _unitOfWork.SaveChangesAsync();
            }

            return new RegisterResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                Message = "Registration successful. Please check your email to confirm your account."
            };
        }

        public async Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = GetPrincipalFromExpiredToken(request.Token);
            if (principal == null) return null;

            var userId = Guid.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var user = await _unitOfWork.Repository<User>().GetByIdAsync(userId);

            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
                return null;

            var newToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new LoginResponseDto
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2),
                User = MapToUserDto(user)
            };
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto request)
        {
            if (request.NewPassword != request.ConfirmPassword)
                return false;

            var user = await _unitOfWork.Repository<User>().GetByIdAsync(userId);
            if (user == null || !VerifyPassword(request.CurrentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = HashPassword(request.NewPassword);
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto request)
        {
            var user = (await _unitOfWork.Repository<User>()
                .FindAsync(u => u.Email.ToLower() == request.Email.ToLower()))
                .FirstOrDefault();

            if (user == null) return true; // Don't reveal if email exists

            var resetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            user.PasswordResetToken = resetToken;
            user.PasswordResetExpiry = DateTime.UtcNow.AddHours(24);
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto request)
        {
            if (request.NewPassword != request.ConfirmPassword)
                return false;

            var user = (await _unitOfWork.Repository<User>()
                .FindAsync(u => u.PasswordResetToken == request.Token && u.PasswordResetExpiry > DateTime.UtcNow))
                .FirstOrDefault();

            if (user == null) return false;

            user.PasswordHash = HashPassword(request.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetExpiry = null;
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> LogoutAsync(Guid userId)
        {
            var user = await _unitOfWork.Repository<User>().GetByIdAsync(userId);
            if (user == null) return false;

            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid userId)
        {
            var user = await _unitOfWork.Repository<User>().GetByIdAsync(userId);
            return user == null ? null : MapToUserDto(user);
        }

        // Role Management
        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Repository<Role>().GetAllAsync();
            return roles.Select(r => MapToRoleDto(r));
        }

        public async Task<RoleDto?> GetRoleByIdAsync(Guid id)
        {
            var role = await _unitOfWork.Repository<Role>().GetByIdAsync(id);
            return role == null ? null : MapToRoleDto(role);
        }

        public async Task<RoleDto> CreateRoleAsync(CreateRoleDto request)
        {
            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Role>().AddAsync(role);

            foreach (var permissionId in request.PermissionIds)
            {
                await _unitOfWork.Repository<RolePermission>().AddAsync(new RolePermission
                {
                    Id = Guid.NewGuid(),
                    RoleId = role.Id,
                    PermissionId = permissionId
                });
            }

            await _unitOfWork.SaveChangesAsync();
            return MapToRoleDto(role);
        }

        public async Task<RoleDto?> UpdateRoleAsync(Guid id, UpdateRoleDto request)
        {
            var role = await _unitOfWork.Repository<Role>().GetByIdAsync(id);
            if (role == null) return null;

            role.Name = request.Name;
            role.Description = request.Description;
            role.IsActive = request.IsActive;
            role.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Role>().UpdateAsync(role);

            // Update permissions
            var existingPermissions = await _unitOfWork.Repository<RolePermission>()
                .FindAsync(rp => rp.RoleId == id);
            await _unitOfWork.Repository<RolePermission>().DeleteRangeAsync(existingPermissions);

            foreach (var permissionId in request.PermissionIds)
            {
                await _unitOfWork.Repository<RolePermission>().AddAsync(new RolePermission
                {
                    Id = Guid.NewGuid(),
                    RoleId = role.Id,
                    PermissionId = permissionId
                });
            }

            await _unitOfWork.SaveChangesAsync();
            return MapToRoleDto(role);
        }

        public async Task<bool> DeleteRoleAsync(Guid id)
        {
            var role = await _unitOfWork.Repository<Role>().GetByIdAsync(id);
            if (role == null) return false;

            await _unitOfWork.Repository<Role>().DeleteAsync(role);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Permission Management
        public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync()
        {
            var permissions = await _unitOfWork.Repository<Permission>().GetAllAsync();
            return permissions.Select(p => MapToPermissionDto(p));
        }

        public async Task<IEnumerable<PermissionDto>> GetPermissionsByRoleAsync(Guid roleId)
        {
            var rolePermissions = await _unitOfWork.Repository<RolePermission>()
                .FindAsync(rp => rp.RoleId == roleId);
            
            var permissionIds = rolePermissions.Select(rp => rp.PermissionId);
            var permissions = await _unitOfWork.Repository<Permission>().GetAllAsync();
            
            return permissions.Where(p => permissionIds.Contains(p.Id))
                .Select(p => MapToPermissionDto(p));
        }

        // User Role Management
        public async Task<bool> AssignRoleToUserAsync(AssignRoleDto request)
        {
            var existing = (await _unitOfWork.Repository<UserRole>()
                .FindAsync(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId))
                .FirstOrDefault();

            if (existing != null) return true;

            await _unitOfWork.Repository<UserRole>().AddAsync(new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                RoleId = request.RoleId
            });
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(Guid userId, Guid roleId)
        {
            var userRole = (await _unitOfWork.Repository<UserRole>()
                .FindAsync(ur => ur.UserId == userId && ur.RoleId == roleId))
                .FirstOrDefault();

            if (userRole == null) return false;

            await _unitOfWork.Repository<UserRole>().DeleteAsync(userRole);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userId)
        {
            var userRoles = await _unitOfWork.Repository<UserRole>()
                .FindAsync(ur => ur.UserId == userId);
            
            var roleIds = userRoles.Select(ur => ur.RoleId);
            var roles = await _unitOfWork.Repository<Role>().GetAllAsync();
            
            return roles.Where(r => roleIds.Contains(r.Id))
                .Select(r => MapToRoleDto(r));
        }

        public async Task<bool> HasPermissionAsync(Guid userId, string permission)
        {
            var userRoles = await _unitOfWork.Repository<UserRole>()
                .FindAsync(ur => ur.UserId == userId);
            
            var roleIds = userRoles.Select(ur => ur.RoleId);
            
            var rolePermissions = await _unitOfWork.Repository<RolePermission>()
                .FindAsync(rp => roleIds.Contains(rp.RoleId));
            
            var permissionIds = rolePermissions.Select(rp => rp.PermissionId);
            
            var permissions = await _unitOfWork.Repository<Permission>()
                .FindAsync(p => permissionIds.Contains(p.Id) && p.Name == permission);
            
            return permissions.Any();
        }

        // Helper Methods
        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.FirstName),
                new Claim(ClaimTypes.Surname, user.LastName)
            };

            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured"),
                audience: jwtSettings["Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured"),
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured"))),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            
            if (securityToken is not JwtSecurityToken jwtSecurityToken || 
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                return null;

            return principal;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        private UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed,
                LastLoginAt = user.LastLoginAt
            };
        }

        private RoleDto MapToRoleDto(Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                IsActive = role.IsActive,
                Permissions = role.RolePermissions?.Select(rp => rp.Permission?.Name ?? "").ToList() ?? new List<string>()
            };
        }

        private PermissionDto MapToPermissionDto(Permission permission)
        {
            return new PermissionDto
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description,
                Resource = permission.Resource,
                Action = permission.Action
            };
        }
    }
}
