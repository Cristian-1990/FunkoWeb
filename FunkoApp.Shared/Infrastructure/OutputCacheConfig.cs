using System.Globalization;
using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.Shared.Infrastructure;

/// <summary>
/// Caché de salida: guarda la respuesta HTML entera y la sirve sin ejecutar la página.
/// <c>UseOutputCache</c> solo la habilita: no cachea nada hasta que una página declara su política
/// con <c>[OutputCache(PolicyName = ...)]</c> (apuntes 21.2.4 y 21.4.1).
/// </summary>
public static class OutputCacheConfig
{
    /// <summary>Nombre de la política para las páginas públicas que no dependen de la persona.</summary>
    public const string PoliticaPublica = "PaginaPublica";

    /// <summary>Etiqueta de las páginas cacheadas; <c>EvictByTagAsync</c> las vacía todas de golpe (21.2.7).</summary>
    public const string EtiquetaPaginas = "paginas";

    /// <summary>
    /// Registra la caché de salida y la política <see cref="PoliticaPublica"/>.
    /// La caché guarda una sola respuesta y se la sirve a cualquiera (21.2.4), y la cabecera de la web
    /// enseña datos de la persona, así que la política impone tres reglas:
    /// solo cachea a quien no ha iniciado sesión (21.6: zona privada, ninguna caché compartida),
    /// distingue la respuesta por las unidades del carrito y por la cultura, y caduca al minuto.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>La misma colección, para encadenar.</returns>
    public static IServiceCollection AddOutputCacheConfig(this IServiceCollection services)
    {
        services.AddOutputCache(opciones =>
        {
            opciones.AddPolicy(PoliticaPublica, politica => politica
                .With(contexto => contexto.HttpContext.User.Identity?.IsAuthenticated != true)
                .Expire(TimeSpan.FromMinutes(1))
                .Tag(EtiquetaPaginas)
                .VaryByValue(contexto =>
                {
                    var unidades = contexto.RequestServices.GetRequiredService<ICartService>().TotalUnits;
                    return new KeyValuePair<string, string>(
                        "estado", $"carrito={unidades};cultura={CultureInfo.CurrentUICulture.Name}");
                }));
        });

        return services;
    }

    public static IApplicationBuilder UseOutputCacheConfig(this IApplicationBuilder app)
    {
        app.UseOutputCache();
        return app;
    }
}
