using Microsoft.AspNetCore.Identity;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
/// Crea los roles Admin y User y la cuenta Admin de desarrollo.
/// </summary>
public class IdentitySeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<AppUser> userManager,
    ILogger<IdentitySeeder> logger)
{
    public const string AdminEmail = "admin@prueba.com";
    public const string AdminPassword = "1234";

    public async Task EnsureRolesAsync()
    {
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo crear el rol {role}: " +
                        string.Join(", ", result.Errors.Select(error => error.Description)));
                }
            }
        }
    }

    public async Task SeedDevelopmentUsersAsync()
    {
        var admin = await userManager.FindByEmailAsync(AdminEmail);

        if (admin is null)
        {
            admin = new AppUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(admin, AdminPassword);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "No se pudo crear el usuario Admin de desarrollo: " +
                    string.Join(", ", createResult.Errors.Select(error => error.Description)));
            }

            logger.LogInformation("Usuario Admin de desarrollo creado: {Email}", AdminEmail);
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "No se pudo asignar el rol Admin: " +
                    string.Join(", ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }
} 