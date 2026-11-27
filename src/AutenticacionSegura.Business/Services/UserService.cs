using AutenticacionSegura.Business.DTOs;
using AutenticacionSegura.Business.Interfaces;
using AutenticacionSegura.Data.Entities;
using AutenticacionSegura.Data.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Business.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            NombreCompleto = user.NombreCompleto,
            FechaRegistro = user.FechaRegistro,
            Roles = roles.ToList()
        };
    }

    public async Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmNewPassword)
        {
            return ServiceResult.Fail("La nueva contraseña y su confirmación no coinciden.");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return ServiceResult.Fail("Usuario no encontrado.");
        }

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            return ServiceResult.Fail(result.Errors.Select(e => e.Description));
        }

        await _userManager.UpdateSecurityStampAsync(user);
        return ServiceResult.Ok("Contraseña actualizada con éxito.");
    }

    public async Task<List<UserManagementDto>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync();
        var list = new List<UserManagementDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var isLocked = await _userManager.IsLockedOutAsync(user);

            list.Add(new UserManagementDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                NombreCompleto = user.NombreCompleto,
                FechaRegistro = user.FechaRegistro,
                EstaActivo = user.EstaActivo,
                IsLockedOut = isLocked,
                LockoutEnd = user.LockoutEnd,
                Roles = roles.ToList()
            });
        }

        return list.OrderByDescending(u => u.FechaRegistro).ToList();
    }

    public async Task<ServiceResult> ToggleUserStatusAsync(string targetUserId, string currentAdminId)
    {
        var targetUser = await _userManager.FindByIdAsync(targetUserId);
        if (targetUser == null)
        {
            return ServiceResult.Fail("Usuario objetivo no encontrado.");
        }

        bool isTargetAdmin = await _userManager.IsInRoleAsync(targetUser, DbInitializer.RoleAdmin);

        // REGLA CRÍTICA: Proteger al último administrador activo
        if (isTargetAdmin && targetUser.EstaActivo)
        {
            var activeAdminsCount = await GetActiveAdminsCountAsync();
            if (activeAdminsCount <= 1)
            {
                return ServiceResult.Fail("Operación denegada: No es posible deshabilitar al único Administrador activo del sistema.");
            }
        }

        // Alternar estado
        targetUser.EstaActivo = !targetUser.EstaActivo;
        
        // Si se deshabilita, invalidar el security stamp para forzar desconexión
        if (!targetUser.EstaActivo)
        {
            await _userManager.UpdateSecurityStampAsync(targetUser);
        }

        var result = await _userManager.UpdateAsync(targetUser);
        if (!result.Succeeded)
        {
            return ServiceResult.Fail(result.Errors.Select(e => e.Description));
        }

        string action = targetUser.EstaActivo ? "habilitada" : "deshabilitada";
        return ServiceResult.Ok($"La cuenta de '{targetUser.Email}' fue {action} correctamente.");
    }

    public async Task<ServiceResult> ChangeUserRoleAsync(string targetUserId, string newRole, string currentAdminId)
    {
        if (newRole != DbInitializer.RoleAdmin && newRole != DbInitializer.RoleCliente)
        {
            return ServiceResult.Fail("El rol seleccionado no es válido en el sistema.");
        }

        var targetUser = await _userManager.FindByIdAsync(targetUserId);
        if (targetUser == null)
        {
            return ServiceResult.Fail("Usuario objetivo no encontrado.");
        }

        var currentRoles = await _userManager.GetRolesAsync(targetUser);
        if (currentRoles.Contains(newRole))
        {
            return ServiceResult.Ok("El usuario ya cuenta con ese rol.");
        }

        // REGLA CRÍTICA: Si se quita el rol Administrador, validar que no sea el último activo
        if (currentRoles.Contains(DbInitializer.RoleAdmin) && newRole != DbInitializer.RoleAdmin)
        {
            var activeAdminsCount = await GetActiveAdminsCountAsync();
            if (activeAdminsCount <= 1)
            {
                return ServiceResult.Fail("Operación denegada: No es posible retirar el rol de Administrador al único Administrador activo del sistema.");
            }
        }

        // Remover roles actuales y asignar el nuevo
        var removeResult = await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
        if (!removeResult.Succeeded)
        {
            return ServiceResult.Fail(removeResult.Errors.Select(e => e.Description));
        }

        var addResult = await _userManager.AddToRoleAsync(targetUser, newRole);
        if (!addResult.Succeeded)
        {
            return ServiceResult.Fail(addResult.Errors.Select(e => e.Description));
        }

        // Actualizar security stamp para refrescar claims del usuario en su próxima petición
        await _userManager.UpdateSecurityStampAsync(targetUser);

        return ServiceResult.Ok($"Rol de '{targetUser.Email}' cambiado exitosamente a {newRole}.");
    }

    private async Task<int> GetActiveAdminsCountAsync()
    {
        var admins = await _userManager.GetUsersInRoleAsync(DbInitializer.RoleAdmin);
        return admins.Count(u => u.EstaActivo);
    }
}
