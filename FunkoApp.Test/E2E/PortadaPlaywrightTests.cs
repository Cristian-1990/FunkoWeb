using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Prueba de extremo a extremo de la portada (24.3.2). A diferencia de las de integración, no arranca
/// la aplicación: va contra la aplicación real ya arrancada en su puerto (24.3.3), con un Chromium de
/// verdad. Los datos son los del seeder de Desarrollo, así que hay que arrancarla en Development.
/// </summary>
/// <remarks>
/// La categoría <c>E2E</c> separa estas pruebas de las demás, que no necesitan la aplicación arrancada.
/// Sale de la chuleta de comandos del profe (00-comandos.md, sección 7 "E2E con Playwright (punto 24)",
/// línea 302): <c>dotnet test --filter "TestCategory=E2E"</c>. Excluirlas con <c>TestCategory!=E2E</c> es
/// la misma orden al revés (decisión nuestra).
/// </remarks>
[TestFixture]
[Category("E2E")]
public class PortadaPlaywrightTests : PruebaEnEspanol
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
