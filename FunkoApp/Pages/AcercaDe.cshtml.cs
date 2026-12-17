using FunkoApp.Shared.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.Pages;

/// <summary>
/// Página con la ficha del autor de la aplicación. Es igual para todos: solo cambia la cabecera,
/// y la vista omite su contador del carrito porque la página se guarda en dos sitios.
/// <list type="bullet">
/// <item>En el servidor, con la caché de salida (<see cref="OutputCacheConfig.PoliticaPublica"/>), que vacía el servidor.</item>
/// <item>En el navegador, con <c>[ResponseCache]</c>: <c>Cache-Control: private,max-age=60</c>. <c>Client</c> y no
/// <c>Any</c>, para que ningún proxy compartido guarde una hoja con datos de una persona. La copia del navegador
/// no la puede vaciar el servidor, y <c>Vary: Cookie</c> hace que iniciar o cerrar sesión pida una hoja nueva.</item>
/// </list>
/// </summary>
[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client, VaryByHeader = "Cookie")]
[OutputCache(PolicyName = OutputCacheConfig.PoliticaPublica)]
public class AcercaDeModel : PageModel
{
    /// <summary>
    /// Atiende la petición GET. No necesita datos: la ficha es estática.
    /// </summary>
    public void OnGet()
    {
    }
}