using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Infrastructure;

/// <summary>
/// Inicialización de la base de datos al arrancar la aplicación.
/// </summary>
public static class DatabaseInitializationExtensions
{
    /// <summary>
    /// Crea la base de datos y la siembra si hace falta.
    /// En Development borra el fichero y lo recrea con datos conocidos en cada arranque.
    /// En cualquier otro entorno solo crea el esquema si no existe y no siembra nada,
    /// salvo que la configuración tenga <c>Database:Seed</c> a <c>true</c> (en Docker, <c>Database__Seed</c>).
    /// </summary>
    /// <param name="app">Aplicación construida.</param>
    /// <param name="isDevelopment">Si el entorno actual es Development.</param>
    /// <returns>Tarea asíncrona.</returns>
    public static async Task InitializeDatabaseAsync(this WebApplication app, bool isDevelopment)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FunkoDbContext>();

        if (isDevelopment && context.Database.IsSqlite())
        {
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.EnsureCreatedAsync();
        var identitySeeder = scope.ServiceProvider
            .GetRequiredService<IdentitySeeder>();

        await identitySeeder.EnsureRolesAsync();

        if (isDevelopment)
        {
            await identitySeeder.SeedDevelopmentUsersAsync();
        }

        if (isDevelopment || app.Configuration.GetValue<bool>("Database:Seed") && !await  context.Categories.AnyAsync())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<FunkoSeeder>();
            await seeder.SeedAsync();
        }
    }
}