using System.Text.RegularExpressions;
using FunkoApp.Shared.Data.Seed;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Flujo de Crear Funko con imagen con Playwright (24.3.5): el administrador entra, rellena el formulario,
/// sube una foto y comprueba que el Funko aparece en el catálogo con su imagen.
/// Va contra la aplicación ya arrancada en Development, donde el seeder crea la cuenta Admin y las categorías.
/// </summary>
/// <remarks>
/// El token antifalsificación (primera trampa de 24.3.5) no hace falta tocarlo: el formulario real lo trae
/// y el navegador lo envía solo. Para la foto no hay fichero en el repositorio: se sube un PNG válido de 1x1
/// construido en memoria con <see cref="FilePayload"/>.
/// Esta prueba crea datos de verdad (un Funko y su imagen en wwwroot/uploads/funkos, que el .gitignore
/// ignora), así que limpia lo que crea: al final elimina el Funko desde la propia web, y la página de Eliminar
/// borra también su imagen. El nombre lleva un identificador único para no chocar con ejecuciones anteriores.
/// </remarks>
[TestFixture]
[Category("E2E")]
public class CrearFunkoPlaywrightTests : PruebaEnEspanol
{
    private const string UrlPortada = "http://localhost:5147/";
    private const string UrlLogin = "http://localhost:5147/Account/Login";

    /// <summary>PNG válido de 1x1 píxel: la aplicación comprueba la firma del fichero, no solo la extensión.</summary>
    private static readonly byte[] PngUnPixel = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

    [Test]
    public async Task Crear_ComoAdminConImagen_ApareceEnElCatalogoConSuFoto()
    {
        // Arrange
        var nombre = $"Funko E2E {Guid.NewGuid().ToString("N")[..8]}";

        await Page.GotoAsync(UrlLogin);
        await Page.Locator("#Input_Email").FillAsync(IdentitySeeder.AdminEmail);
        await Page.Locator("#Input_Password").FillAsync(IdentitySeeder.AdminPassword);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar en mi cuenta" }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Salir" })).ToBeVisibleAsync();

        try
        {
            // Act
            await Page.GotoAsync(UrlPortada);
            await Page.GetByRole(AriaRole.Link, new() { Name = "Nuevo Funko" }).ClickAsync();

            await Page.Locator("#Formulario_Nombre").FillAsync(nombre);
            await Page.Locator("#Formulario_Anio").FillAsync("2024");
            await Page.Locator("#Formulario_PrecioReferencia").FillAsync("15,50");
            await Page.Locator("#Formulario_CategoriaId").SelectOptionAsync(new SelectOptionValue { Label = "Tenistas" });
            await Page.Locator("#Formulario_ImagenFile").SetInputFilesAsync(new FilePayload
            {
                Name = "funko-e2e.png",
                MimeType = "image/png",
                Buffer = PngUnPixel
            });
            await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar" }).ClickAsync();

            // Assert
            await Expect(Page.GetByText($"Funko «{nombre}» creado correctamente.")).ToBeVisibleAsync();

            var tarjeta = Page.Locator(".card").Filter(new() { HasText = nombre });
            await Expect(tarjeta).ToBeVisibleAsync();
            await Expect(tarjeta.GetByRole(AriaRole.Img)).ToHaveAttributeAsync("src", new Regex("/uploads/funkos/.+\\.png"));
        }
        finally
        {
            // Se limpia siempre, también si una comprobación falla antes: así no queda ni el Funko ni su foto.
            await EliminarSiExisteAsync(nombre);
        }
    }

    /// <summary>
    /// Elimina el Funko por su nombre si está en el catálogo; la página de Eliminar borra también su imagen del disco.
    /// Si no existe (porque no llegó a crearse) no hace nada.
    /// </summary>
    private async Task EliminarSiExisteAsync(string nombre)
    {
        await Page.GotoAsync(UrlPortada);

        var tarjeta = Page.Locator(".card").Filter(new() { HasText = nombre });
        if (await tarjeta.CountAsync() == 0)
        {
            return;
        }

        await tarjeta.GetByRole(AriaRole.Link, new() { Name = "Eliminar" }).ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sí, eliminar" }).ClickAsync();
        await Expect(Page.GetByText("Funko eliminado correctamente.")).ToBeVisibleAsync();
        await Expect(Page.Locator(".card").Filter(new() { HasText = nombre })).ToHaveCountAsync(0);
    }
}
