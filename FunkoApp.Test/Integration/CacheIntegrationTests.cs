using System.Net;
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
public class CacheIntegrationTests
{
    /// <summary>Vacía las etiquetas de las páginas cacheadas (apuntes 21.2.7): cada prueba empieza con la caché limpia.</summary>
    private static async Task VaciarLaCacheAsync(IServiceProvider servicios)
    {
        var almacen = servicios.GetRequiredService<IOutputCacheStore>();
        await almacen.EvictByTagAsync(OutputCacheConfig.EtiquetaPaginas, default);
        await almacen.EvictByTagAsync(OutputCacheConfig.EtiquetaFunkos, default);
    }


    /// <summary>
    /// Deja el catálogo de este navegador en la caché. La primera petición no lleva cookies y recibe la de
    /// antifalsificación (respuesta que no se guarda); la segunda ya las trae y es la que se guarda.
    /// </summary>
    private static async Task CalentarElCatalogoAsync(HttpClient navegador)
    {
        await navegador.GetAsync("/");
        await navegador.GetAsync("/");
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
        public async Task AcercaDe_ConCarritoLleno_NoPintaElContadorParaNadie()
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
            delConCarrito.Should().NotContain("menu-cart-count", "la página se guarda en el servidor y en el navegador");
            delVacio.Should().NotContain("menu-cart-count");
        }

        [Test]
        public async Task AcercaDe_LeDiceAlNavegadorQueLaGuardeSoloEnPrivadoYSegunLaCookie()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync("/AcercaDe");

            // Assert
            var control = respuesta.Headers.CacheControl;
            control.Should().NotBeNull();
            control!.Private.Should().BeTrue("Client y no Any: ningún proxy compartido guarda la hoja");
            control.MaxAge.Should().Be(TimeSpan.FromSeconds(60));
            respuesta.Headers.Vary.Should().Contain("Cookie");
        }

        [Test]
        public async Task Catalogo_TerceraPeticionDelMismoNavegador_SaleDeLaCache()
        {
            // Arrange
            var navegador = NuevoCliente();
            await CalentarElCatalogoAsync(navegador);

            // Act
            var respuesta = await navegador.GetAsync("/");

            // Assert
            respuesta.Headers.Contains("Age").Should().BeTrue("el catálogo guardado se sirve sin ejecutar la página");
        }

        [Test]
        public async Task Catalogo_EnLaCache_NoPintaElContadorDelCarrito()
        {
            // Arrange
            var navegador = NuevoCliente();
            await CalentarElCatalogoAsync(navegador);

            // Act
            var html = WebUtility.HtmlDecode(await navegador.GetStringAsync("/"));

            // Assert
            html.Should().NotContain("menu-cart-count", "el contador es de cada persona y la hoja guardada se sirve tal cual");
        }

        [Test]
        public async Task Catalogo_AltaDeUnFunko_VaciaLaCacheYSeVeAlInstante()
        {
            // Arrange
            var anonimo = NuevoCliente();
            await CalentarElCatalogoAsync(anonimo);
            (await anonimo.GetStringAsync("/")).Should().NotContain("Funko recien creado");
            await EntrarComoAdminAsync();

            // Act
            var alta = await EnviarFormularioAsync("/Crear", Campos("Funko recien creado"));
            var respuesta = await anonimo.GetAsync("/");
            var html = WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

            // Assert
            alta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            html.Should().Contain("Funko recien creado");
            respuesta.Headers.Contains("Age").Should().BeFalse("la caché se vació y esta respuesta se calculó de nuevo");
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

        [Test]
        public async Task Catalogo_NoLeDiceAlNavegadorQueLoGuarde()
        {
            // Arrange
            var navegador = NuevoCliente();
            await CalentarElCatalogoAsync(navegador);

            // Act
            var respuesta = await navegador.GetAsync("/");

            // Assert
            var control = respuesta.Headers.CacheControl;
            (control?.MaxAge).Should().BeNull("las tarjetas llevan formularios y el token antifalsificación impone no-store");
            (control?.NoStore).Should().BeTrue();
        }

        [Test]
        public async Task Catalogo_ConSesionIniciada_NuncaSirveLaCache()
        {
            // Arrange
            const string correo = "catalogo.cache@prueba.com";
            await CrearUsuarioAsync(correo, "User");
            var identificado = NuevoCliente();
            await EntrarAsync(identificado, correo);

            // Act
            var primera = await identificado.GetAsync("/");
            var segunda = await identificado.GetAsync("/");
            var tercera = await identificado.GetAsync("/");

            // Assert
            primera.Headers.Contains("Age").Should().BeFalse();
            segunda.Headers.Contains("Age").Should().BeFalse();
            tercera.Headers.Contains("Age").Should().BeFalse("quien ha iniciado sesión nunca recibe una hoja de la caché");
        }

        [Test]
        public async Task Catalogo_ConBusqueda_NoSirveLaHojaDeLaPortadaSinFiltrar()
        {
            // Arrange
            var navegador = NuevoCliente();
            await CalentarElCatalogoAsync(navegador);

            // Act
            var html = WebUtility.HtmlDecode(await navegador.GetStringAsync("/?busqueda=Nadal"));

            // Assert
            html.Should().Contain("Rafael Nadal");
            html.Should().NotContain("Iron Man", "la query string forma parte de la clave de la caché");
        }

        [Test]
        public async Task Catalogo_ConOtroIdioma_NoSirveLaHojaEnEspanol()
        {
            // Arrange
            var navegador = NuevoCliente();
            await CalentarElCatalogoAsync(navegador);
            var peticion = new HttpRequestMessage(HttpMethod.Get, "/");
            peticion.Headers.Add("Accept-Language", "en-US");

            // Act
            var respuesta = await navegador.SendAsync(peticion);
            var html = WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

            // Assert
            html.Should().Contain("Funko Catalog");
        }
    }
}
