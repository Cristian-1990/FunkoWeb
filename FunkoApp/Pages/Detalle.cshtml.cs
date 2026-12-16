using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages;

/// <summary>
/// Ficha de un Funko con su contador de visitas. El contador vive en la sesión (apartado 18.2,
/// práctica 03 punto 10): es de cada navegador, empieza en 1 en una ventana de incógnito y
/// vuelve a empezar cuando la sesión caduca. El identificador llega en la ruta (<c>/Detalle/3</c>).
/// </summary>
/// <remarks>
/// El profe muestra una sola cuenta general (<c>"Visitas"</c>). Para que sea por Funko guardamos
/// en esa misma clave un diccionario <c>id → visitas</c> con SetJson/GetJson, igual que la cesta (18.2.5).
/// Es una ampliación nuestra, el material no trae una ficha de Funko.
/// </remarks>
/// <param name="service">Servicio del catálogo.</param>
public class DetalleModel(IFunkoService service) : PageModel
{
    private const string VisitasKey = "Visitas";

    /// <summary>Funko que se está viendo.</summary>
    public FunkoDto Funko { get; private set; } = null!;

    /// <summary>Veces que este navegador ha abierto la ficha de este Funko, contando la actual.</summary>
    public int Visitas { get; private set; }

    /// <summary>
    /// Enseña la ficha y suma una visita. Si el Funko no existe no se cuenta nada: vuelve al catálogo con un aviso.
    /// </summary>
    /// <param name="id">Identificador del Funko, tomado de la ruta.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <returns>La propia página, o una redirección si el Funko no existe.</returns>
    public async Task<IActionResult> OnGetAsync(long id, CancellationToken cancellationToken)
    {
        var funko = await service.GetByIdAsync(id, cancellationToken);

        if (funko is null)
        {
            TempData["Error"] = "El Funko que intentabas ver no existe.";
            return RedirectToPage("/Index");
        }

        // En un PageModel no hay propiedad Session: se pide a HttpContext (18.2.6).
        var visitas = HttpContext.Session.GetJson<Dictionary<long, int>>(VisitasKey) ?? [];
        visitas[id] = visitas.GetValueOrDefault(id) + 1;
        HttpContext.Session.SetJson(VisitasKey, visitas);

        Funko = funko;
        Visitas = visitas[id];
        return Page();
    }
}
