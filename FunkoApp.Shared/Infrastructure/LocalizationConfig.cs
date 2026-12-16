using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace FunkoApp.Shared.Infrastructure;

public static class LocalizationConfig
{
    public static IServiceCollection AddAppLocalization (this IServiceCollection services)
    {
        services.AddLocalization();
        return services;
    }

    public static IApplicationBuilder UseAppLocalization(this IApplicationBuilder app)
    {
        var culturas = new[]
        {
            new CultureInfo("es-Es"),
            new CultureInfo("en-En")
        };

        var opciones = new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("es-Es"),
            SupportedCultures = culturas,
            SupportedUICultures = culturas,
            ApplyCurrentCultureToResponseHeaders = true
        };
        
        var proveedorQuery = new QueryStringRequestCultureProvider
        {
            QueryStringKey = "lang",
            UIQueryStringKey = "lang"
        };
        
        opciones.RequestCultureProviders = new List<IRequestCultureProvider>
        {
            proveedorQuery,
            new CookieRequestCultureProvider(),
            new AcceptLanguageHeaderRequestCultureProvider()
        };
        app.UseRequestLocalization(opciones);
        return app;
    }
}