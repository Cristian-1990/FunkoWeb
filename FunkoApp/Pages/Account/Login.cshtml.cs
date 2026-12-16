using FunkoApp.Pages.Shared.ViewModel;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages.Account;
[AllowAnonymous]
public class LoginModel (SignInManager<AppUser> signInManager): PageModel
{
    [BindProperty] 
    public LoginInput  Input { get; set; } = new();
    
    public void OnGet (string? returnUrl = null) => 
        Input.ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, isPersistent: false,
            lockoutOnFailure: false);

        if (resultado.Succeeded)
        {
            // Solo se vuelve a una dirección de esta misma web (19.8.4): evita el "open redirect".
            return Url.IsLocalUrl(Input.ReturnUrl)
                ? Redirect(Input.ReturnUrl!)
                : RedirectToPage("/Index");
        }
        
        ModelState.AddModelError(string.Empty, "El correo o la clave no son correctos");

        return Page();
    }
}