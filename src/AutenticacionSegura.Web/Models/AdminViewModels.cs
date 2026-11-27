using System.ComponentModel.DataAnnotations;

namespace AutenticacionSegura.Web.Models;

public class AdminIndexViewModel
{
    public List<UserItemViewModel> Users { get; set; } = [];
}

public class UserItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public bool EstaActivo { get; set; }
    public bool IsLockedOut { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public List<string> Roles { get; set; } = [];
}

public class ChangeUserRoleViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string NewRole { get; set; } = string.Empty;
}

public class ToggleUserStatusViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;
}
