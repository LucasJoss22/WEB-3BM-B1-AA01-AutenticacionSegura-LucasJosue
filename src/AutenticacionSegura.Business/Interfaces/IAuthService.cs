using AutenticacionSegura.Business.DTOs;

namespace AutenticacionSegura.Business.Interfaces;

public interface IAuthService
{
    Task<ServiceResult> RegisterClientAsync(RegisterDto dto);
    Task<ServiceResult<bool>> LoginAsync(LoginDto dto);
    Task LogoutAsync();
    Task<ServiceResult<string>> GeneratePasswordResetTokenAsync(string email);
    Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto);
}
