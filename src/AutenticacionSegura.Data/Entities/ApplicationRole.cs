using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Data.Entities;

public class ApplicationRole : IdentityRole
{
    public ApplicationRole() : base() { }
    public ApplicationRole(string roleName) : base(roleName) { }
}
