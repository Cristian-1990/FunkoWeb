using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Prueba de extremo a extremo de la portada (24.3.2). A diferencia de las de integración, no arranca
/// la aplicación: va contra la aplicación real ya arrancada en su puerto (24.3.3), con un Chromium de
/// verdad. Los datos son los del seeder de Desarrollo, así que hay que arrancarla en Development.
/// </summary>
[TestFixture]
public class PortadaPlaywrightTests : PageTest
{
    private const string Url = "http://localhost:5147/";

    [Test]
    public async Task Portada_Carga_MuestraUnFunkoDelCatalogo()
    {
        // Arrange

        // Act
        await Page.GotoAsync(Url);

        // Assert
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Björn Borg" })).ToBeVisibleAsync();
    }
}
