using System.Net;
using System.Text.RegularExpressions;
using FluentAssertions;
using FunkoApp.Shared.Infrastructure;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pruebas de la caché de salida de "Acerca de" (apuntes 21.2.4 y 21.6). Se comprueban dos cosas:
/// que la respuesta se guarda y se sirve (la cabecera <c>Age</c> solo aparece cuando sale de la caché)
/// y que la cabecera de la web, que es de cada persona, no se mezcla entre navegadores.
/// Cada "navegador" es un cliente HTTP con sus propias cookies.
/// </summary>
[TestFixture]
public partial class CacheIntegrationTests
{
    [GeneratedRegex(@"menu-cart-count"">(\d+)<")]
    private static partial Regex UnidadesRegex();

    private static int UnidadesEnLaCabecera(string html) =>
        int.Parse(UnidadesRegex().Match(html).Groups[1].Value);

    /// <summary>Vacía la etiqueta de las páginas cacheadas (apuntes 21.2.7): cada prueba empieza con la caché limpia.</summary>
    private static async Task VaciarLaCacheAsync(IServiceProvider servicios)
    {
        var almacen = servicios.GetRequiredService<IOutputCacheStore>();
        await almacen.EvictByTagAsync(OutputCacheConfig.EtiquetaPaginas, default);
    }

    [TestFixture]
    public class CasosPositivos : IntegracionBase
    {
        [SetUp]
        public async Task SetUp() => await VaciarLaCacheAsync(Fabrica.Services);

        [Test]
        public async Task AcercaDe_SegundaPeticionDelMismoNavegador_SaleDeLaCache()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var primera = await navegador.GetAsync("/AcercaDe");
            var segunda = await navegador.GetAsync("/AcercaDe");

            // Assert
            primera.StatusCode.Should().Be(HttpStatusCode.OK);
            primera.Headers.Contains("Age").Should().BeFalse("la primera respuesta la calcula la página");
            segunda.Headers.Contains("Age").Should().BeTrue("la segunda sale de la caché");
        }

        [Test]
        public async Task AcercaDe_DosNavegadoresAnonimosConCarritoVacio_ComparteLaRespuesta()
        {
            // Arrange
            var uno = NuevoCliente();
            var otro = NuevoCliente();
            await uno.GetAsync("/AcercaDe");

            // Act
            var respuesta = await otro.GetAsync("/AcercaDe");

            // Assert
            respuesta.Headers.Contains("Age").Should().BeTrue("misma cultura y mismo carrito: misma hoja");
        }

        [Test]
        public async Task AcercaDe_CarritoDeUnoNoSeLeEnsenaAOtro()
        {
            // Arrange
            var id = InsertarFunko("Funko para cache");
            var conCarrito = NuevoCliente();
            var vacio = NuevoCliente();
            var token = await TokenDeAsync(conCarrito, "/");
            await conCarrito.PostAsync($"/Carrito?id={id}&handler=Anadir", new FormUrlEncodedContent(
                new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));
            await conCarrito.GetAsync("/AcercaDe");

            // Act
            var delConCarrito = WebUtility.HtmlDecode(await conCarrito.GetStringAsync("/AcercaDe"));
            var delVacio = WebUtility.HtmlDecode(await vacio.GetStringAsync("/AcercaDe"));

            // Assert
            UnidadesEnLaCabecera(delConCarrito).Should().Be(1);
            UnidadesEnLaCabecera(delVacio).Should().Be(0);
        }
    }

    [TestFixture]
    public class CasosNegativos : IntegracionBase
    {
        [SetUp]
        public async Task SetUp() => await VaciarLaCacheAsync(Fabrica.Services);

        [Test]
        public async Task AcercaDe_ConSesionIniciada_NuncaSirveLaCache()
        {
            // Arrange
            await CrearUsuarioAsync(CorreoUsuario, "User");
            var anonimo = NuevoCliente();
            await anonimo.GetAsync("/AcercaDe");
            await anonimo.GetAsync("/AcercaDe");
            var identificado = NuevoCliente();
            await EntrarAsync(identificado, CorreoUsuario);

            // Act
            var primera = await identificado.GetAsync("/AcercaDe");
            var segunda = await identificado.GetAsync("/AcercaDe");
            var html = WebUtility.HtmlDecode(await segunda.Content.ReadAsStringAsync());

            // Assert
            primera.Headers.Contains("Age").Should().BeFalse();
            segunda.Headers.Contains("Age").Should().BeFalse("quien ha iniciado sesión nunca recibe la hoja de la caché");
            html.Should().Contain("Salir");
        }

        [Test]
        public async Task AcercaDe_AnonimoDespuesDeUnaSesionIniciada_NoVeElSalir()
        {
            // Arrange
            await CrearUsuarioAsync(CorreoAdmin, "Admin");
            var identificado = NuevoCliente();
            await EntrarAsync(identificado, CorreoAdmin);
            await identificado.GetAsync("/AcercaDe");
            var anonimo = NuevoCliente();

            // Act
            var html = WebUtility.HtmlDecode(await anonimo.GetStringAsync("/AcercaDe"));

            // Assert
            html.Should().NotContain("Salir");
            html.Should().Contain("Entrar");
        }
    }
}
