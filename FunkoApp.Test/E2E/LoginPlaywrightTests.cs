using FunkoApp.Shared.Data.Seed;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Flujo de Login con Playwright (24.3.5): el robot rellena el formulario, pulsa y comprueba lo que cambia.
/// Va contra la aplicación ya arrancada en Development, donde el seeder crea la cuenta Admin.
/// </summary>
/// <remarks>
/// Sin secretos en las pruebas (24.6): el correo y la clave se leen de las constantes de
/// <see cref="IdentitySeeder"/>, no se copian aquí. Los campos se localizan por id y el botón por rol (24.3.3 y 24.7).
/// Cada prueba de <see cref="PageTest"/> trae un contexto de navegador nuevo, así que ninguna hereda la sesión de otra.
/// </remarks>
[TestFixture]
[Category("E2E")]
public class LoginPlaywrightTests : PruebaEnEspanol
{
    private const string UrlLogin = "http://localhost:5147/Account/Login";

    [Test]
    public async Task Login_ConLaCuentaAdmin_LaBarraMuestraSalir()
    {
        // Arrange
        await Page.GotoAsync(UrlLogin);

        // Act
        await Page.Locator("#Input_Email").FillAsync(IdentitySeeder.AdminEmail);
        await Page.Locator("#Input_Password").FillAsync(IdentitySeeder.AdminPassword);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar en mi cuenta" }).ClickAsync();

        // Assert
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Salir" })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Entrar", Exact = true })).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Login_ClaveIncorrecta_MuestraElAvisoYNoEntra()
    {
        // Arrange
        await Page.GotoAsync(UrlLogin);

        // Act
        await Page.Locator("#Input_Email").FillAsync(IdentitySeeder.AdminEmail);
        await Page.Locator("#Input_Password").FillAsync("clave-que-no-es-la-buena-0");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar en mi cuenta" }).ClickAsync();

        // Assert
        await Expect(Page.GetByText("El correo o la clave no son correctos")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Salir" })).ToHaveCountAsync(0);
    }
}
