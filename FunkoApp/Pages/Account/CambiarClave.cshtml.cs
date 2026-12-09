using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages.Account;

[Authorize]
public class CambiarClaveModel(
    UserManager<AppUser> userManager) : PageModel
{
    [BindProperty]
    [Required]
    [DataType(DataType.Password)]
    public string PasswordActual { get; set; } = "";

    [BindProperty]
    [Required]
    [MinLength(4)]
    [DataType(DataType.Password)]
    public string NuevaPassword { get; set; } = "";

    [BindProperty]
    [Required]
    [Compare(nameof(NuevaPassword), ErrorMessage = "Las contraseñas nuevas no coinciden.")]
    [DataType(DataType.Password)]
    public string ConfirmarNuevaPassword { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var usuario = await userManager.GetUserAsync(User);

        if (usuario is null)
        {
            return RedirectToPage("/Account/Login");
        }

        var resultado = await userManager.ChangePasswordAsync(
            usuario,
            PasswordActual,
            NuevaPassword);

        if (resultado.Succeeded)
        {
            TempData["Exito"] = "La contraseña se ha cambiado correctamente.";
            return RedirectToPage();
        }

        foreach (var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}