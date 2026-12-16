using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace FunkoApp.Pages;

public class IdiomaModel(IOptions<RequestLocalizationOptions> opciones): PageModel
{
    public IActionResult OnGet(string? lang)
    {
        var culturas = opciones.Value.SupportedCultures ?? [];
        CultureInfo? cultura = null;

        if (!string.IsNullOrWhiteSpace(lang))
        {
            try
            {
                
                cultura = new CultureInfo(lang);
            }catch(CultureNotFoundException)
            {
                cultura = null;
            }
        }

        if (cultura is null || !culturas.Any(c => c.Name == cultura.NativeName))
        {
            cultura = new CultureInfo("es-ES");
        }
        
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultura)),
            new CookieOptions {Expires = DateTimeOffset.UtcNow.AddYears(1)}
            );
        return Redirect("/");
    }
}