using System.Net;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pruebas del contador de visitas de la ficha de cada Funko. Reproducen lo que pide el profe en
/// el reto del tema 18: tres peticiones seguidas ven 1, 2, 3 y una ventana de incógnito empieza en 1.
/// Cada "navegador" es un cliente HTTP con sus propias cookies, y la sesión vive en la cookie.
/// </summary>
[TestFixture]
public class VisitasIntegrationTests
{
    [TestFixture]
    public class CasosPositivos : IntegracionBase
    {
        [Test]
        public async Task Detalle_TresPeticionesSeguidas_VenUnoDosTres()
        {
            // Arrange
            var id = InsertarFunko("Goku tres");

            // Act
            var primera = await HtmlDeAsync($"/Detalle/{id}");
            var segunda = await HtmlDeAsync($"/Detalle/{id}");
            var tercera = await HtmlDeAsync($"/Detalle/{id}");

            // Assert
            primera.Should().Contain("Visitas: 1");
            segunda.Should().Contain("Visitas: 2");
            tercera.Should().Contain("Visitas: 3");
        }

        [Test]
        public async Task Detalle_DosFunkosDistintos_CadaUnoLlevaSuPropiaCuenta()
        {
            // Arrange
            var goku = InsertarFunko("Goku dos");
            var vegeta = InsertarFunko("Vegeta dos");

            // Act
            await HtmlDeAsync($"/Detalle/{goku}");
            await HtmlDeAsync($"/Detalle/{goku}");
            var htmlVegeta = await HtmlDeAsync($"/Detalle/{vegeta}");
            var htmlGoku = await HtmlDeAsync($"/Detalle/{goku}");

            // Assert
            htmlVegeta.Should().Contain("Visitas: 1");
            htmlGoku.Should().Contain("Visitas: 3");
        }

        [Test]
        public async Task Detalle_OtroNavegador_EmpiezaEnUno()
        {
            // Arrange
            var id = InsertarFunko("Goku cuatro");
            await HtmlDeAsync($"/Detalle/{id}");
            await HtmlDeAsync($"/Detalle/{id}");
            using var incognito = NuevoCliente();

            // Act
            var respuesta = await incognito.GetAsync($"/Detalle/{id}");
            var html = await HtmlDeAsync(respuesta);

            // Assert
            html.Should().Contain("Visitas: 1", "sin la cookie de sesión del primer navegador el servidor no reconoce a nadie");
        }

        [Test]
        public async Task Detalle_MuestraLosDatosDelFunko()
        {
            // Arrange
            var id = InsertarFunko("Goku cinco");

            // Act
            var respuesta = await Cliente.GetAsync($"/Detalle/{id}");
            var html = await HtmlDeAsync(respuesta);

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
            html.Should().Contain("Goku").And.Contain("Marvel");
        }
    }

    [TestFixture]
    public class CasosNegativos : IntegracionBase
    {
        [Test]
        public async Task Detalle_FunkoQueNoExiste_VuelveAlCatalogoSinContar()
        {
            // Arrange

            // Act
            var respuesta = await Cliente.GetAsync("/Detalle/99999");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.OriginalString.Should().Be("/");
        }

        [Test]
        public async Task Detalle_IdQueNoEsUnNumero_Da404()
        {
            // Arrange

            // Act
            var respuesta = await Cliente.GetAsync("/Detalle/abc");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
