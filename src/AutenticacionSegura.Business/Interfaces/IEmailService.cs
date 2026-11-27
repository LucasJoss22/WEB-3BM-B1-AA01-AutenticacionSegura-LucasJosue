using AutenticacionSegura.Business.DTOs;

namespace AutenticacionSegura.Business.Interfaces;

public interface IEmailService
{
    Task<ServiceResult> SendEmailAsync(string toEmail, string subject, string htmlBody);
    Task<ServiceResult> SendPasswordResetEmailAsync(string toEmail, string nombreUsuario, string resetUrl);
}
