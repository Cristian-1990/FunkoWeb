using System.Globalization;
using System.Net;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pruebas del formato del precio según la cultura. Siguen el apunte 22.5.1 del profesor: el dinero se pide
/// siempre a la cultura activa (<c>ToString("C")</c>), de modo que el mismo importe sale <c>12,10 €</c> en
/// español y <c>$12.10</c> en inglés. Lo que se vigila aquí es que TODAS las páginas lo hagan igual: el catálogo,
/// la ficha, el carrito y Eliminar. Para no depender del ordenador donde corra la prueba (el espacio que
/// ICU pone antes del símbolo cambia), el texto esperado se calcula con la cultura fijada a mano.
/// </summary>
[TestFixture]
public class PreciosIntegrationTests
{
    /// <summary>Precio con el que <see cref="IntegracionBase.InsertarFunko"/> crea los Funkos de prueba.</summary>
    private const decimal PrecioDePrueba = 10m;

    /// <summary>El mismo precio con el 21 % de IVA, que es el que pintan las tarjetas del catálogo.</summary>
    private const decimal PrecioConIva = 12.10m;

    private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es-ES");
    private static readonly CultureInfo Ingles = CultureInfo.GetCultureInfo("en-US");

    [TestFixture]
    public class CasosPositivos : IntegracionBase
    {
        [Test]
        public async Task Portada_EnEspanol_PintaElPrecioConIvaEnLaMonedaDeLaCultura()
        {
            // Arrange
            InsertarFunko("Precio tarjeta es");

            // Act
            var html = await HtmlDeAsync("/?busqueda=Precio tarjeta es&lang=es-ES");

            // Assert
            html.Should().Contain(PrecioConIva.ToString("C", Espanol));
        }

        [Test]
        public async Task Portada_EnIngles_PintaElPrecioConIvaEnLaMonedaDeLaCultura()
        {
            // Arrange
            InsertarFunko("Precio tarjeta en");

            // Act
            var html = await HtmlDeAsync("/?busqueda=Precio tarjeta en&lang=en-US");

            // Assert
            html.Should().Contain(PrecioConIva.ToString("C", Ingles));
        }

        [Test]
        public async Task Detalle_EnEspanol_PintaElPrecioEnLaMonedaDeLaCultura()
        {
            // Arrange
            var id = InsertarFunko("Precio ficha es");

            // Act
            var html = await HtmlDeAsync($"/Detalle/{id}?lang=es-ES");

            // Assert
            html.Should().Contain(PrecioDePrueba.ToString("C", Espanol));
        }

        [Test]
        public async Task Detalle_EnIngles_PintaElPrecioEnLaMonedaDeLaCultura()
        {
            // Arrange
            var id = InsertarFunko("Precio ficha en");

            // Act
            var html = await HtmlDeAsync($"/Detalle/{id}?lang=en-US");

            // Assert
            html.Should().Contain(PrecioDePrueba.ToString("C", Ingles));
        }

        [Test]
        public async Task Carrito_EnIngles_PintaElPrecioIgualQueLaFicha()
        {
            // Arrange
            var id = InsertarFunko("Precio carrito en");
            var navegador = NuevoCliente();
            var token = await TokenDeAsync(navegador, "/");
            await navegador.PostAsync($"/Carrito?id={id}&handler=Anadir", new FormUrlEncodedContent(
                new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));

            // Act
            var ficha = WebUtility.HtmlDecode(await navegador.GetStringAsync($"/Detalle/{id}?lang=en-US"));
            var carrito = WebUtility.HtmlDecode(await navegador.GetStringAsync("/Carrito?lang=en-US"));

            // Assert
            var esperado = PrecioDePrueba.ToString("C", Ingles);
            ficha.Should().Contain(esperado);
            carrito.Should().Contain(esperado);
        }

        [Test]
        public async Task Eliminar_EnIngles_PintaElPrecioIgualQueLaFicha()
        {
            // Arrange
            var id = InsertarFunko("Precio eliminar en");
            await EntrarComoAdminAsync();

            // Act
            var ficha = await HtmlDeAsync($"/Detalle/{id}?lang=en-US");
            var eliminar = await HtmlDeAsync($"/Eliminar/{id}?lang=en-US");

            // Assert
            var esperado = PrecioDePrueba.ToString("C", Ingles);
            ficha.Should().Contain(esperado);
            eliminar.Should().Contain(esperado);
        }
    }

    [TestFixture]
    public class CasosNegativos : IntegracionBase
    {
        [Test]
        public async Task Detalle_EnIngles_NoPintaElPrecioEnEuros()
        {
            // Arrange
            var id = InsertarFunko("Sin euro ficha en");

            // Act
            var html = await HtmlDeAsync($"/Detalle/{id}?lang=en-US");

            // Assert
            html.Should().NotContain("€");
        }

        [Test]
        public async Task Portada_EnIngles_NoPintaElPrecioEnEuros()
        {
            // Arrange
            InsertarFunko("Sin euro tarjeta en");

            // Act
            var html = await HtmlDeAsync("/?busqueda=Sin euro tarjeta en&lang=en-US");

            // Assert
            html.Should().NotContain("€");
        }
    }
}
