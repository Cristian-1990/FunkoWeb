using FunkoApp.Shared.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.Pages;

/// <summary>
/// Página con la ficha del autor de la aplicación.
/// Es la única página que se cachea con la caché de salida: no pinta datos propios y es igual para
/// todos, salvo la cabecera, de la que se ocupa la política <see cref="OutputCacheConfig.PoliticaPublica"/>.
/// </summary>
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