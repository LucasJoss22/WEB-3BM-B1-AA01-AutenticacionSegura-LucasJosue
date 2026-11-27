using AutenticacionSegura.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AutenticacionSegura.Data.Seeding;

public static class DbInitializer
{
    public const string RoleAdmin = "Administrador";
    public const string RoleCliente = "Cliente";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Crear Roles si no existen
        string[] roles = [RoleAdmin, RoleCliente];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole(role));
            }
        }

        // 2. Crear Administrador inicial si no existe
        const string adminEmail = "admin@taller.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                NombreCompleto = "Administrador del Sistema",
                EmailConfirmed = true,
                EstaActivo = true,
                FechaRegistro = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123*!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, RoleAdmin);
            }
        }

        // 3. Crear Cliente de prueba inicial si no existe
        const string clientEmail = "cliente@taller.com";
        var clientUser = await userManager.FindByEmailAsync(clientEmail);
        if (clientUser == null)
        {
            clientUser = new ApplicationUser
            {
                UserName = clientEmail,
                Email = clientEmail,
                NombreCompleto = "Cliente de Prueba Automotriz",
                EmailConfirmed = true,
                EstaActivo = true,
                FechaRegistro = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(clientUser, "Cliente123*!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(clientUser, RoleCliente);
            }
        }

        // 4. Crear cuenta del estudiante para pruebas inmediatas de correo real
        const string personalEmail = "lucas.josue.uelch@gmail.com";
        var personalUser = await userManager.FindByEmailAsync(personalEmail);
        if (personalUser == null)
        {
            personalUser = new ApplicationUser
            {
                UserName = personalEmail,
                Email = personalEmail,
                NombreCompleto = "Josué Lucas",
                EmailConfirmed = true,
                EstaActivo = true,
                FechaRegistro = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(personalUser, "Cliente123*!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(personalUser, RoleCliente);
            }
        }
    }
}
