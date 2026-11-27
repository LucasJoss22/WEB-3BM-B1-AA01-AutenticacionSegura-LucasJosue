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
        string subject = "Restablecimiento de contraseña - Sistema de Mantenimiento Automotriz";
        string htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; }}
        .card {{ max-width: 580px; margin: 0 auto; background: #ffffff; border-radius: 8px; box-shadow: 0 4px 12px rgba(0,0,0,0.08); overflow: hidden; }}
        .header {{ background-color: #0d6efd; color: #ffffff; padding: 24px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 22px; font-weight: 600; }}
        .body {{ padding: 30px; color: #333333; line-height: 1.6; }}
        .btn {{ display: inline-block; background-color: #0d6efd; color: #ffffff !important; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; margin: 20px 0; }}
        .footer {{ background: #f8f9fa; padding: 15px; text-align: center; font-size: 12px; color: #6c757d; border-top: 1px solid #dee2e6; }}
        .warning {{ background-color: #fff3cd; border: 1px solid #ffeeba; color: #856404; padding: 12px; border-radius: 6px; font-size: 13px; margin-top: 15px; }}
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <h1>Mantenimiento Automotriz</h1>
            <p style='margin: 5px 0 0 0; font-size: 14px;'>Módulo Integral de Seguridad e Identidad</p>
        </div>
        <div class='body'>
            <p>Hola, <strong>{System.Net.WebUtility.HtmlEncode(nombreUsuario)}</strong>:</p>
            <p>Hemos recibido una solicitud para restablecer la contraseña de su cuenta asociada a este correo electrónico.</p>
            <p style='text-align: center;'>
                <a href='{resetUrl}' class='btn'>Restablecer mi Contraseña</a>
            </p>
            <p style='font-size: 13px; color: #666;'>Si el botón no funciona, copie y pegue el siguiente enlace en su navegador:</p>
            <p style='word-break: break-all; font-size: 12px; background: #f8f9fa; padding: 8px; border-radius: 4px;'><a href='{resetUrl}'>{resetUrl}</a></p>
            <div class='warning'>
                <strong>Importante:</strong> Este enlace tiene un tiempo de caducidad y se invalidará automáticamente una vez utilizado. Si usted no solicitó este cambio, ignore este mensaje.
            </div>
        </div>
        <div class='footer'>
            &copy; {DateTime.UtcNow.Year} Taller Mecánico &amp; Concesionario Automotriz - AA01 Seguridad Web.
        </div>
    </div>
</body>
</html>";

        return await SendEmailAsync(toEmail, subject, htmlBody);
    }
}
