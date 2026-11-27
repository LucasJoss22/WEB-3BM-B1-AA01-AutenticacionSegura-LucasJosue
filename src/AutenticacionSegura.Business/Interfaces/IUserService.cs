using AutenticacionSegura.Business.DTOs;

namespace AutenticacionSegura.Business.Interfaces;

public interface IUserService
{
    Task<UserProfileDto?> GetUserProfileAsync(string userId);
    Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    Task<List<UserManagementDto>> GetAllUsersAsync();
    Task<ServiceResult> ToggleUserStatusAsync(string targetUserId, string currentAdminId);
    Task<ServiceResult> ChangeUserRoleAsync(string targetUserId, string newRole, string currentAdminId);
}
