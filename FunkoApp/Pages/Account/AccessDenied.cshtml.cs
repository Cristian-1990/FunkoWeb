using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages.Account;

/// <summary>
/// Página de aviso para quien llega identificado pero sin el rol que pide la página.
/// La autorización lanza un Forbid y el esquema de cookies aterriza aquí, porque su
/// ruta de acceso denegado por defecto es /Account/AccessDenied.
/// </summary>
public class AccessDeniedModel : PageModel
{
    /// <summary>
    /// Pinta el aviso. No hay nada que preparar: la página solo explica el motivo.
    /// </summary>
    public void OnGet()
    {
    }
}
