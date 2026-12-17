using System.Net;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pruebas del selector de idioma (<c>/Idioma</c>) y de los enlaces del menú que lo usan.
/// Siguen el apunte 22.5.2 del profesor (el selector escribe la cookie de cultura y redirige) y su regla de
/// seguridad 22.6 (la cultura se acota a la lista soportada). La comprobación de que el <c>retorno</c> sea
/// una ruta local no está en los apuntes: evita que un enlace mande al visitante a otra web tras elegir idioma.
/// </summary>
[TestFixture]
public class IdiomaIntegrationTests
{
    /// <summary>Nombre de la cookie donde el selector guarda la cultura elegida.</summary>
    private const string NombreCookie = ".AspNetCore.Culture";

    /// <summary>Título del catálogo en japonés, tal como está en el recurso <c>SharedResource.ja.resx</c>.</summary>
    private const string CatalogoEnJapones = "ファンコ カタログ";

    /// <summary>
    /// Saca el valor de la cookie de cultura de una respuesta, ya sin la codificación de URL
    /// (llega como <c>c%3Dja-JP%7Cuic%3Dja-JP</c> y se lee <c>c=ja-JP|uic=ja-JP</c>).
    /// </summary>
    private static string? CulturaDeLaCookie(HttpResponseMessage respuesta)
    {
        if (!respuesta.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            return null;
        }

        var cookie = cookies.FirstOrDefault(c => c.StartsWith(NombreCookie + "=", StringComparison.Ordinal));
        if (cookie is null)
        {
            return null;
        }

        var valor = cookie[(NombreCookie.Length + 1)..].Split(';')[0];
        return Uri.UnescapeDataString(valor);
    }

    [TestFixture]
    public class CasosPositivos : IntegracionBase
    {
        [TestCase("en-US")]
        [TestCase("ja-JP")]
        [TestCase("es-ES")]
        public async Task Idioma_ConUnaCulturaSoportada_EscribeLaCookieYVuelveALaPortada(string cultura)
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync($"/Idioma?lang={cultura}");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.OriginalString.Should().Be("/");
            CulturaDeLaCookie(respuesta).Should().Be($"c={cultura}|uic={cultura}");
        }

        [Test]
        public async Task Idioma_ConRetornoLocal_VuelveALaMismaPagina()
        {
            // Arrange
            var navegador = NuevoCliente();
            var retorno = $"/Categoria/{TenistasId}";

            // Act
            var respuesta = await navegador.GetAsync($"/Idioma?lang=en-US&retorno={Uri.EscapeDataString(retorno)}");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.OriginalString.Should().Be(retorno);
        }

        [Test]
        public async Task Idioma_ConRetornoQueLlevaBusqueda_ConservaLaBusqueda()
        {
            // Arrange
            var navegador = NuevoCliente();
            var retorno = "/?busqueda=Rafael Nadal";

            // Act
            var respuesta = await navegador.GetAsync($"/Idioma?lang=ja-JP&retorno={Uri.EscapeDataString(retorno)}");

            // Assert
            respuesta.Headers.Location!.OriginalString.Should().Be(retorno);
        }

        [Test]
        public async Task Portada_TrasElegirJapones_LaSiguientePeticionSinPistasSaleEnJapones()
        {
            // Arrange
            var navegador = NuevoCliente();
            await navegador.GetAsync("/Idioma?lang=ja-JP");

            // Act
            var respuesta = await navegador.GetAsync("/");
            var html = await HtmlDeAsync(respuesta);

            // Assert
            respuesta.Content.Headers.ContentLanguage.Should().Contain("ja-JP");
            html.Should().Contain(CatalogoEnJapones);
        }

        [Test]
        public async Task Menu_OfreceLosTresIdiomas()
        {
            // Arrange

            // Act
            var html = await HtmlDeAsync("/");

            // Assert
            html.Should().Contain("/Idioma?lang=es-ES")
                .And.Contain("/Idioma?lang=en-US")
                .And.Contain("/Idioma?lang=ja-JP");
        }

        [Test]
        public async Task Menu_CadaEnlaceDeIdiomaLlevaLaPaginaActualComoRetorno()
        {
            // Arrange
            var url = $"/Categoria/{TenistasId}";

            // Act
            var html = await HtmlDeAsync(url);

            // Assert
            html.Should().Contain($"/Idioma?lang=es-ES&retorno=%2FCategoria%2F{TenistasId}")
                .And.Contain($"/Idioma?lang=en-US&retorno=%2FCategoria%2F{TenistasId}")
                .And.Contain($"/Idioma?lang=ja-JP&retorno=%2FCategoria%2F{TenistasId}");
        }

        [Test]
        public async Task Menu_LaPortadaEnCacheNoPrestaSuRetornoAOtraBusqueda()
        {
            // Arrange
            var navegador = NuevoCliente();
            await navegador.GetStringAsync("/");
            await navegador.GetStringAsync("/");

            // Act
            var conBusqueda = WebUtility.HtmlDecode(await navegador.GetStringAsync("/?busqueda=Rafael"));

            // Assert
            conBusqueda.Should().Contain("/Idioma?lang=ja-JP&retorno=%2F%3Fbusqueda%3DRafael")
                .And.NotContain("/Idioma?lang=ja-JP&retorno=%2F\"");
        }

        [TestCase("es-ES", "Catálogo", "Entrar", "Crear Cuenta", "Mi zona", "Carrito", "Acerca de")]
        [TestCase("en-US", "Catalog", "Sign in", "Create account", "My account", "Cart", "About")]
        [TestCase("ja-JP", "カタログ", "ログイン", "新規登録", "マイページ", "カート", "このサイトについて")]
        public async Task Menu_EnCadaIdioma_PintaSusTextosFijos(
            string cultura, string catalogo, string entrar, string cuenta, string zona, string carrito, string acerca)
        {
            // Arrange

            // Act
            var html = await HtmlDeAsync($"/?lang={cultura}");

            // Assert
            html.Should().Contain($">{catalogo}</a>")
                .And.Contain($">{entrar}</a>")
                .And.Contain($">{cuenta}</a>")
                .And.Contain(zona)
                .And.Contain(carrito)
                .And.Contain($">{acerca}</a>");
        }
    }

    [TestFixture]
    public class CasosNegativos : IntegracionBase
    {
        [TestCase("fr-FR")]
        [TestCase("xx")]
        [TestCase("")]
        public async Task Idioma_ConUnaCulturaNoSoportada_CaeEnEspanol(string cultura)
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync($"/Idioma?lang={cultura}");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            CulturaDeLaCookie(respuesta).Should().Be("c=es-ES|uic=es-ES");
        }

        [Test]
        public async Task Idioma_SinElParametroLang_CaeEnEspanol()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync("/Idioma");

            // Assert
            CulturaDeLaCookie(respuesta).Should().Be("c=es-ES|uic=es-ES");
        }

        [TestCase("https://example.org/")]
        [TestCase("//example.org/")]
        [TestCase("http://example.org/Categoria/1")]
        public async Task Idioma_ConRetornoQueSaleDeLaWeb_LoIgnoraYVaALaPortada(string retorno)
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync($"/Idioma?lang=ja-JP&retorno={Uri.EscapeDataString(retorno)}");

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.OriginalString.Should().Be("/");
        }

        [Test]
        public async Task Portada_ConCulturaNoSoportadaEnLaConsulta_SigueEnEspanol()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await navegador.GetAsync("/?lang=fr-FR");
            var html = await HtmlDeAsync(respuesta);

            // Assert
            respuesta.Content.Headers.ContentLanguage.Should().Contain("es-ES");
            html.Should().Contain("Catálogo de Funkos");
        }

        [TestCase("es-ES")]
        [TestCase("en-US")]
        [TestCase("ja-JP")]
        public async Task Catalogo_EnCualquierIdioma_PintaLosNombresDeLaBaseDeDatosSinTraducir(string cultura)
        {
            // Arrange
            var traducidos = new[] { "Tennis players", "テニス選手", "マーベル", "ラファエル・ナダル" };

            // Act
            var html = WebUtility.HtmlDecode(await HtmlDeAsync($"/?lang={cultura}"));

            // Assert
            html.Should().Contain("Rafael Nadal</h5>")
                .And.Contain("Tenistas ·");
            foreach (var texto in traducidos)
            {
                html.Should().NotContain(texto);
            }
        }

        [TestCase("en-US")]
        [TestCase("ja-JP")]
        public async Task Menu_EnInglesYJapones_NoDejaTextosFijosEnEspanol(string cultura)
        {
            // Arrange

            // Act
            var html = await HtmlDeAsync($"/Categoria/{TenistasId}?lang={cultura}");

            // Assert
            html.Should().NotContain(">Crear Cuenta<")
                .And.NotContain(">Entrar<")
                .And.NotContain(">Acerca de<")
                .And.NotContain("Mostrar u ocultar el menú");
        }
    }
}
