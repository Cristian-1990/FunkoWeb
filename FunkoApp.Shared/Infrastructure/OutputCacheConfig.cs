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

    /// <summary>Nombre de la política del catálogo público (la portada).</summary>
    public const string PoliticaCatalogo = "Catalogo";

    /// <summary>
    /// Etiqueta de las respuestas del catálogo: crear, editar o borrar un Funko la vacía con
    /// <c>IOutputCacheStore.EvictByTagAsync</c> para que el cambio se vea al instante (21.2.7).
    /// </summary>
    public const string EtiquetaFunkos = "funkos";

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

            // Política del catálogo, como la del profe (soluciones/08-ProductosOptimizacion): un minuto,
            // etiqueta y una hoja por navegador (cabecera Cookie). Accept-Language es decisión nuestra: la
            // cultura también puede venir de esa cabecera sin cookie, y sin ella un navegador en inglés
            // recibiría la hoja guardada en español. La query string (?busqueda=, ?lang=) ya forma parte de
            // la clave por defecto: lo comprueba una prueba de integración.
            // El resto de la protección (solo GET, solo 200, sin usuarios identificados y sin respuestas que
            // fijen cookies) viene de la política por defecto, que esta lleva dentro.
            opciones.AddPolicy(PoliticaCatalogo, politica => politica
                .Expire(TimeSpan.FromMinutes(1))
                .Tag(EtiquetaFunkos)
                .SetVaryByHeader("Cookie", "Accept-Language"));
        });

        return services;
    }

    public static IApplicationBuilder UseOutputCacheConfig(this IApplicationBuilder app)
    {
        app.UseOutputCache();
        return app;
    }
}
