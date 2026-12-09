using FunkoApp.Shared.Models.Cart;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages.Carrito;

public class IndexModel(
    ICartService cart,
    IFunkoService funkoService) : PageModel
{
    public IReadOnlyList<CartLine> Lineas { get; private set; } = [];

    public void OnGet()
    {
        Lineas = cart.GetLines();
    }

    public async Task<IActionResult> OnPostAnadirAsync(long id)
    {
        var funko = await funkoService.GetByIdAsync(id);

        if (funko is null)
        {
            TempData["Error"] = "Ese Funko ya no existe.";
            return RedirectToPage("/Index");
        }

        var linea = cart.Add(funko);
        TempData["Exito"] = $"{linea.Nombre} se ha añadido al carrito.";

        return RedirectToPage();
    }

    public IActionResult OnPostQuitar(long id)
    {
        var quitado = cart.Remove(id);

        TempData[quitado ? "Exito" : "Error"] = quitado
            ? "Funko retirado del carrito."
            : "Ese Funko no estaba en el carrito.";

        return RedirectToPage();
    }

    public IActionResult OnPostVaciar()
    {
        cart.Clear();
        TempData["Exito"] = "Carrito vaciado.";

        return RedirectToPage();
    }
}