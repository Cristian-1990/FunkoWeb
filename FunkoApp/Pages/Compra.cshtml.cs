using FunkoApp.Shared.Models.Cart;
using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages;

[Authorize]
public class CompraModel(ICartService cart) : PageModel
{
    public IReadOnlyList<CartLine> Lineas { get; private set; } = [];

    public IActionResult OnGet()
    {
        Lineas = cart.GetLines();

        if (Lineas.Count == 0)
        {
            return RedirectToPage("/Carrito/Index");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        if (cart.GetLines().Count == 0)
        {
            return RedirectToPage("/Carrito/Index");
        }

        cart.Clear();
        TempData["Exito"] = "Compra de demostración completada.";

        return RedirectToPage("/Index");
    }
}