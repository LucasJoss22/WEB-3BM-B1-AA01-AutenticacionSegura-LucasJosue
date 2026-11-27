using AutenticacionSegura.Business.Configurations;
using AutenticacionSegura.Business.DTOs;
using AutenticacionSegura.Business.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AutenticacionSegura.Business.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task<ServiceResult> SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.SenderEmail) || string.IsNullOrWhiteSpace(_emailSettings.Password))
            {
                _logger.LogWarning("Email settings no configurados completamente. Revise los User Secrets.");
                return ServiceResult.Fail("El servicio de correo no está configurado en el servidor (faltan credenciales SMTP).");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            
            // Aceptar certificados para desarrollo / servidores con certificados autofirmados
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            SecureSocketOptions socketOption = _emailSettings.SmtpPort switch
            {
                465 => SecureSocketOptions.SslOnConnect,
                587 => SecureSocketOptions.StartTls,
                _ => _emailSettings.EnableSsl ? SecureSocketOptions.Auto : SecureSocketOptions.None
            };

            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, socketOption);
            await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("Correo enviado exitosamente a {ToEmail}", toEmail);
            return ServiceResult.Ok("Correo enviado exitosamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar correo a {ToEmail}", toEmail);
            return ServiceResult.Fail($"Error al enviar el correo electrónico: {ex.Message}");
        }
    }

    public async Task<ServiceResult> SendPasswordResetEmailAsync(string toEmail, string nombreUsuario, string resetUrl)
    {
        string subject = "Restablecer contraseña - AutoServicio Cordillera";
        string htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f4f5f7; margin: 0; padding: 20px; }}
        .card {{ max-width: 520px; margin: 0 auto; background: #ffffff; border-radius: 6px; border: 1px solid #e1e4e8; overflow: hidden; }}
        .header {{ background-color: #1e3a5f; color: #ffffff; padding: 20px; text-align: center; }}
        .header h2 {{ margin: 0; font-size: 20px; }}
        .body {{ padding: 25px; color: #333333; line-height: 1.5; font-size: 14px; }}
        .btn {{ display: inline-block; background-color: #1e3a5f; color: #ffffff !important; padding: 10px 20px; text-decoration: none; border-radius: 4px; font-weight: bold; margin: 15px 0; }}
        .footer {{ background: #fafbfc; padding: 15px; text-align: center; font-size: 11px; color: #6a737d; border-top: 1px solid #e1e4e8; }}
        .note {{ font-size: 12px; color: #6a737d; margin-top: 15px; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h2>AutoServicio Cordillera</h2>
        </div>
        <div class='body'>
            <p>Hola <strong>{System.Net.WebUtility.HtmlEncode(nombreUsuario)}</strong>,</p>
            <p>Hemos recibido una solicitud para restablecer la contraseña de tu cuenta en el sistema de taller.</p>
            <p style='text-align: center;'>
                <a href='{resetUrl}' class='btn'>Cambiar mi contraseña</a>
            </p>
            <p class='note'>Si no solicitaste este cambio, puedes ignorar este correo de forma segura. El enlace caducará automáticamente.</p>
            <p class='note' style='word-break: break-all;'>Enlace directo: <br><a href='{resetUrl}'>{resetUrl}</a></p>
        </div>
        <div class='footer'>
            &copy; {DateTime.UtcNow.Year} AutoServicio Cordillera &bull; Taller Automotriz
        </div>
    </div>
</body>
</html>";

        return await SendEmailAsync(toEmail, subject, htmlBody);
    }
}
