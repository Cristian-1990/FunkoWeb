using Microsoft.EntityFrameworkCore;
using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;

namespace FunkoApp.Shared.Infrastructure;

/// <summary>
/// Configuración de la base de datos. El DbContext y la semilla se registran aquí, no en Program.cs.
/// </summary>
public static class DatabaseConfig
{
    /// <summary>Cadena de conexión que se usa si la configuración no define ninguna.</summary>
    private const string DefaultConnectionString = "Data Source=funkos.db";

    /// <summary>
    /// Registra SQLite y la semilla del catálogo.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <param name="configuration">Configuración de la aplicación.</param>
    /// <returns>La misma colección, para encadenar llamadas.</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? DefaultConnectionString;

       // services.AddDbContext<FunkoDbContext>(options => options.UseSqlite(connectionString));
       
       var provider = configuration["Database:Provider"] ?? "Sqlite";

       services.AddDbContext<FunkoDbContext>(options =>
       {
           // Si el proveedor es PostgreSQL
           if (provider.Equals("Postgres",
                   StringComparison.OrdinalIgnoreCase))
           {
               options.UseNpgsql(
                   configuration.GetConnectionString("DefaultConnection")
                   ?? throw new InvalidOperationException(
                       "Falta DefaultConnection para PostgreSQL."));
           }

           // Si el proveedor es SQLite
           else if (provider.Equals("Sqlite",
                        StringComparison.OrdinalIgnoreCase))
           {
               options.UseSqlite(connectionString);
           }

           // Si el proveedor es desconocido
           else
           {
               throw new InvalidOperationException(
                   $"Proveedor desconocido: {provider}");
           }
       });

       services.AddScoped<FunkoSeeder>();
       services.AddScoped<IdentitySeeder>();

        return services;
    }
}