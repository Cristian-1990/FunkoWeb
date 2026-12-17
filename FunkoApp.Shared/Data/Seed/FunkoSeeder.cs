using Microsoft.EntityFrameworkCore;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
/// Semilla del catálogo. Es una clase inyectable con un <c>SeedAsync()</c> y no un método
/// estático, para poder usar el contexto y el logger y sustituirla en los tests.
/// Los años y los precios son datos de ejemplo, no los reales de cada figura.
/// Las imágenes de la semilla están en <c>wwwroot/images/funkos</c>, como recursos de la aplicación, aparte
/// de las que sube el usuario (<c>wwwroot/uploads/funkos</c>): eliminar un Funko de la semilla no las borra.
/// Los Funkos sin imagen propia usan la de por defecto.
/// </summary>
/// <param name="context">Contexto de la base de datos.</param>
/// <param name="logger">Logger para dejar constancia de lo que se siembra.</param>
public class FunkoSeeder(FunkoDbContext context, ILogger<FunkoSeeder> logger)
{
    /// <summary>Carpeta pública de las imágenes de la semilla.</summary>
    private const string Carpeta = "/images/funkos/";

    /// <summary>
    /// Siembra categorías y Funkos solo si no hay ningún Funko: recargar la app no duplica datos.
    /// </summary>
    /// <returns>Tarea asíncrona.</returns>
    public async Task SeedAsync()
    {
        if (await context.Funkos.AnyAsync())
        {
            return;
        }

        logger.LogInformation("Sembrando categorías y Funkos de ejemplo");

        var tenistas = new Category { Nombre = "Tenistas" };
        var marvel = new Category { Nombre = "Marvel" };
        var dragonBall = new Category { Nombre = "Dragon Ball" };

        context.Categories.AddRange(tenistas, marvel, dragonBall);

        context.Funkos.AddRange(
            new Funko { Nombre = "Venus Williams (equipación clásica)", Anio = 2020, PrecioReferencia = 14.95m, Imagen = Carpeta + "venus-williams-clasica.png", Categoria = tenistas },
            new Funko { Nombre = "Maria Sharapova", Anio = 2020, PrecioReferencia = 14.95m, Categoria = tenistas },
            new Funko { Nombre = "John McEnroe", Anio = 2019, PrecioReferencia = 15.50m, Imagen = Carpeta + "john-mcenroe.png", Categoria = tenistas },
            new Funko { Nombre = "Björn Borg", Anio = 2019, PrecioReferencia = 15.50m, Categoria = tenistas },
            new Funko { Nombre = "Amanda Anisimova", Anio = 2024, PrecioReferencia = 16.00m, EsNovedad = true, Categoria = tenistas },
            new Funko { Nombre = "Nick Kyrgios", Anio = 2023, PrecioReferencia = 16.00m, EsNovedad = true, Imagen = Carpeta + "nick-kyrgios.png", Categoria = tenistas },
            new Funko { Nombre = "Rafael Nadal", Anio = 2021, PrecioReferencia = 17.50m, Imagen = Carpeta + "rafael-nadal.png", Categoria = tenistas },
            new Funko { Nombre = "Roger Federer", Anio = 2021, PrecioReferencia = 17.50m, Imagen = Carpeta + "roger-federer.png", Categoria = tenistas },
            new Funko { Nombre = "Venus Williams (Pop! With Purpose)", Anio = 2022, PrecioReferencia = 18.00m, EsNovedad = true, Imagen = Carpeta + "venus-williams-pop-with-purpose.png", Categoria = tenistas },

            new Funko { Nombre = "Thor (Vengadores: La era de Ultrón)", Anio = 2015, PrecioReferencia = 12.50m, Imagen = Carpeta + "thor.png", Categoria = marvel },
            new Funko { Nombre = "Vision con Mjolnir", Anio = 2021, PrecioReferencia = 14.95m, Imagen = Carpeta + "vision-con-mjolnir.png", Categoria = marvel },
            new Funko { Nombre = "Doctor Strange (Spider-Man mash-up)", Anio = 2023, PrecioReferencia = 15.50m, EsNovedad = true, Imagen = Carpeta + "doctor-strange-spiderman.png", Categoria = marvel },
            new Funko { Nombre = "Deadpool", Anio = 2022, PrecioReferencia = 13.50m, Imagen = Carpeta + "deadpool.png", Categoria = marvel },
            new Funko { Nombre = "Wolverine (Deluxe)", Anio = 2023, PrecioReferencia = 24.95m, EsNovedad = true, Imagen = Carpeta + "wolverine-deluxe.png", Categoria = marvel },

            new Funko { Nombre = "Super Saiyan Goku (Kamehameha)", Anio = 2021, PrecioReferencia = 14.95m, Imagen = Carpeta + "goku-super-saiyan-kamehameha.png", Categoria = dragonBall },
            new Funko { Nombre = "Majin Vegeta", Anio = 2020, PrecioReferencia = 14.95m, Imagen = Carpeta + "majin-vegeta.png", Categoria = dragonBall },
            new Funko { Nombre = "Frieza", Anio = 2022, PrecioReferencia = 15.25m, Imagen = Carpeta + "frieza.png", Categoria = dragonBall },
            new Funko { Nombre = "Gohan", Anio = 2022, PrecioReferencia = 15.25m, EsNovedad = true, Imagen = Carpeta + "gohan.png", Categoria = dragonBall },
            new Funko { Nombre = "Krillin", Anio = 2022, PrecioReferencia = 15.25m, Imagen = Carpeta + "krillin.png", Categoria = dragonBall });

        await context.SaveChangesAsync();
    }
}
