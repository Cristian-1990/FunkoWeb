// ⚪ ORIGINAL
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.Pages;

public class IdiomaModel : PageModel
{
    
    public IActionResult OnGet(
        string? lang,
        string? retorno = null)
    {
        
        var cultura = lang is "en-US" or "ja-JP"
            ? lang
            : "es-ES";

        
        Response.Cookies.Append(

            CookieRequestCultureProvider.DefaultCookieName,

            CookieRequestCultureProvider.MakeCookieValue(
                new RequestCulture(cultura)),

            new CookieOptions
            {
               
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true
            }
        );

        if (!string.IsNullOrEmpty(retorno)
            && Url.IsLocalUrl(retorno))
        {
            return LocalRedirect(retorno);
        }
        return RedirectToPage("/Index");
    }
}