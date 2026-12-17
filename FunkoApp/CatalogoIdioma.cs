using System.Globalization;
using System.Resources;

namespace FunkoApp;

public static class CatalogoIdioma
{
    
    private static readonly ResourceManager Recursos =
        new(typeof(SharedResource));
    
    public static string AvisoCatalogo(string mensaje)
    {
        
        var es = CultureInfo.GetCultureInfo("es");

        foreach (var clave in new[]
        {
            "Borrado",
            "CompraDemo",
            "ErrorVer",
            "ErrorEditar",
            "ErrorEditarYa",
            "ErrorEliminar",
            "ErrorEliminarYa"
        })
        {
            
            if (mensaje == Recursos.GetString(clave, es))
            {
                return Recursos.GetString(clave) ?? mensaje;
            }
        }

        foreach (var clave in new[]
        {
            "Creado",
            "Actualizado"
        })
        {
            var partes = Recursos
                .GetString(clave, es)!
                .Split("{0}");

            if (mensaje.StartsWith(
                    partes[0],
                    StringComparison.Ordinal)

                && mensaje.EndsWith(
                    partes[1],
                    StringComparison.Ordinal)

                && mensaje.Length >=
                    partes[0].Length + partes[1].Length)
            {
               
                var nombre =
                    mensaje[partes[0].Length..^partes[1].Length];

               
                return string.Format(
                    Recursos.GetString(clave)!,
                    NombreCatalogo(nombre));
            }
        }

       
        return mensaje;
    }
    
    public static string NombreCatalogo(string nombre)
    {
   
        var cultura = CultureInfo.GetCultureInfo(
            CultureInfo.CurrentUICulture
                .TwoLetterISOLanguageName);

        var recursos = Recursos.GetResourceSet(
            cultura,
            createIfNotExists: true,
            tryParents: false);
        
        return recursos?.GetString("Nombre_" + nombre)
               ?? nombre;
    }

    public static string EurosCatalogo(decimal precio)
    {
        var formato = (NumberFormatInfo)
            CultureInfo.CurrentCulture.NumberFormat.Clone();

        formato.CurrencySymbol = "€";
        return precio.ToString("C2", formato);
    }
    

   
}