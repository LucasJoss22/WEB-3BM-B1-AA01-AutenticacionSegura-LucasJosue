using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Data.Entities;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public bool EstaActivo { get; set; } = true;
}
