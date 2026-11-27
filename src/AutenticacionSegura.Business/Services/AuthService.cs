using AutenticacionSegura.Business.DTOs;
using AutenticacionSegura.Business.Interfaces;
using AutenticacionSegura.Data.Entities;
using AutenticacionSegura.Data.Seeding;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Business.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<ServiceResult> RegisterClientAsync(RegisterDto dto)
    {
        if (dto.Password != dto.ConfirmPassword)
        {
            return ServiceResult.Fail("Las contraseñas no coinciden.");
        }

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return ServiceResult.Fail("El correo electrónico ya se encuentra registrado.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            NombreCompleto = dto.NombreCompleto.Trim(),
            FechaRegistro = DateTime.UtcNow,
            EstaActivo = true,
            EmailConfirmed = true // Para facilitar el flujo de login tras registro
        };

        // PasswordHasher de Identity aplica PBKDF2 automáticamente
        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            return ServiceResult.Fail(createResult.Errors.Select(e => e.Description));
        }

        // Asignación estricta de Rol Cliente por defecto (Regla de negocio: nunca dar Administrador por registro)
        if (!await _roleManager.RoleExistsAsync(DbInitializer.RoleCliente))
        {
            await _roleManager.CreateAsync(new ApplicationRole(DbInitializer.RoleCliente));
        }
        await _userManager.AddToRoleAsync(user, DbInitializer.RoleCliente);

        return ServiceResult.Ok("Usuario registrado con éxito.");
    }

    public async Task<ServiceResult<bool>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            // Mensaje genérico de seguridad para no revelar existencia de usuarios
            return ServiceResult<bool>.Fail("Credenciales incorrectas o cuenta no disponible.");
        }

        // Verificar si la cuenta ha sido deshabilitada por el administrador
        if (!user.EstaActivo)
        {
            return ServiceResult<bool>.Fail("Su cuenta ha sido deshabilitada. Comuníquese con el administrador.");
        }

        // Verificar si la cuenta está bloqueada por intentos fallidos
        if (await _userManager.IsLockedOutAsync(user))
        {
            var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
            var remaining = lockoutEnd.HasValue ? (int)(lockoutEnd.Value - DateTimeOffset.UtcNow).TotalMinutes : 5;
            if (remaining < 1) remaining = 1;
            return ServiceResult<bool>.Fail($"La cuenta está temporalmente bloqueada por múltiples intentos fallidos. Intente nuevamente en {remaining} minuto(s).");
        }

        // PasswordSignInAsync maneja automáticamente el conteo de fallos y el bloqueo
        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            dto.Password,
            isPersistent: dto.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Resetear conteo de accesos fallidos
            await _userManager.ResetAccessFailedCountAsync(user);
            return ServiceResult<bool>.Ok(true, "Inicio de sesión exitoso.");
        }

        if (result.IsLockedOut)
        {
            return ServiceResult<bool>.Fail("Su cuenta ha sido bloqueada temporalmente debido a demasiados intentos fallidos.");
        }

        // Mensaje genérico para no revelar detalles
        return ServiceResult<bool>.Fail("Credenciales incorrectas o cuenta no disponible.");
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<ServiceResult<string>> GeneratePasswordResetTokenAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !user.EstaActivo)
        {
            // Por seguridad, retornamos Ok para evitar enumeración de correos
            return ServiceResult<string>.Ok(string.Empty, "Si el correo está registrado, se enviará un enlace de recuperación.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return ServiceResult<string>.Ok(token, user.NombreCompleto);
    }

    public async Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmNewPassword)
        {
            return ServiceResult.Fail("Las contraseñas no coinciden.");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ServiceResult.Fail("No fue posible restablecer la contraseña. Solicitud inválida.");
        }

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!result.Succeeded)
        {
            return ServiceResult.Fail(result.Errors.Select(e => e.Description));
        }

        // Tras cambiar la clave, se actualiza el SecurityStamp para invalidar sesiones antiguas
        await _userManager.UpdateSecurityStampAsync(user);
        return ServiceResult.Ok("Contraseña restablecida exitosamente.");
    }
}
