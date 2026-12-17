using System.Text.RegularExpressions;
using FunkoApp.Shared.Data.Seed;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Flujo de Comprar Funko con Playwright (24.3.5), el de la pizarra del profe: añadir al carrito se puede
/// hacer sin entrar, pero comprar exige sesión y, si no la hay, manda al Login y vuelve a la compra.
/// Va contra la aplicación ya arrancada en Development, donde el seeder crea los Funkos y la cuenta Admin.
/// </summary>
/// <remarks>
/// Los datos de prueba salen del seeder, sin secretos copiados aquí (24.6). Cada prueba de
/// <see cref="PageTest"/> trae un navegador nuevo, así que empieza sin sesión y con el carrito vacío.
/// El Funko se localiza por su tarjeta (<c>.card</c> que contiene su nombre) y los botones por rol y nombre (24.3.3 y 24.7).
/// </remarks>
[TestFixture]
[Category("E2E")]
public class ComprarPlaywrightTests : PruebaEnEspanol
{
    private const string UrlPortada = "http://localhost:5147/";
    private const string Funko = "Björn Borg";

    /// <summary>Pulsa "Añadir al carrito" en la tarjeta del Funko y espera a que llegue el aviso en el carrito.</summary>
    private async Task AnadirAlCarritoAsync()
    {
        await Page.GotoAsync(UrlPortada);
        await Page.Locator(".card").Filter(new() { HasText = Funko })
            .GetByRole(AriaRole.Button, new() { Name = "Añadir al carrito" }).ClickAsync();

        await Expect(Page.GetByText($"{Funko} se ha añadido al carrito.")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Comprar_SinEntrar_ElCarritoSeVePeroLaCompraMandaAlLogin()
    {
        // Arrange
        await AnadirAlCarritoAsync();

        // Act
        await Page.GetByRole(AriaRole.Link, new() { Name = "Comprar", Exact = true }).ClickAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(new Regex("/Account/Login"));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Iniciar sesión" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task Comprar_EntrandoDesdeElLogin_VuelveALaCompraYLaCompletaVaciandoElCarrito()
    {
        // Arrange
        await AnadirAlCarritoAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Comprar", Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Account/Login"));

        // Act
        await Page.Locator("#Input_Email").FillAsync(IdentitySeeder.AdminEmail);
        await Page.Locator("#Input_Password").FillAsync(IdentitySeeder.AdminPassword);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar en mi cuenta" }).ClickAsync();

        // Assert: el Login devuelve a la dirección que se pidió (ReturnUrl), la compra
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Finalizar compra" })).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar compra" }).ClickAsync();

        await Expect(Page.GetByText("Compra de demostración completada.")).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Carrito" }).ClickAsync();
        await Expect(Page.GetByText("Tu carrito está vacío.")).ToBeVisibleAsync();
    }
}
