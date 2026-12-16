using System.Net;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pruebas de integración de los permisos (apartado 19.3.4): crear, editar y eliminar son solo para Admin.
/// Cada petición a una de esas páginas acaba en uno de tres finales: sin identificar va al login,
/// identificado pero sin el rol va a AccessDenied, y con el rol entra.
/// Cada prueba usa su propio cliente HTTP (su propio "navegador") para que las cookies no se mezclen.
/// </summary>
[TestFixture]
public class PermisosIntegrationTests
{
    [TestFixture]
    public class CasosPositivos : IntegracionBase
    {
        [OneTimeSetUp]
        public async Task CrearLasCuentas()
        {
            await CrearUsuarioAsync(CorreoAdmin, "Admin");
        }

        [TestCase("/Crear")]
        [TestCase("/Editar/{id}")]
        [TestCase("/Eliminar/{id}")]
        public async Task Admin_PideUnaPaginaDeGestion_Entra(string url)
        {
            // Arrange
            var admin = NuevoCliente();
            await EntrarAsync(admin, CorreoAdmin);
            var id = Consultar(c => c.Funkos.First().Id);

            // Act
            var respuesta = await admin.GetAsync(url.Replace("{id}", id.ToString()));

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Test]
        public async Task Admin_EnLaPortada_VeElBotonNuevoFunko()
        {
            // Arrange
            var admin = NuevoCliente();
            await EntrarAsync(admin, CorreoAdmin);

            // Act
            var html = await HtmlDeAsync(await admin.GetAsync("/"));

            // Assert
            html.Should().Contain("Nuevo Funko");
        }

        [Test]
        public async Task Login_ConReturnUrlLocal_VuelveALaPaginaPedida()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await EntrarAsync(navegador, CorreoAdmin, returnUrl: "/Crear");

            // Assert
            respuesta.Headers.Location!.OriginalString.Should().Be("/Crear");
        }

        [Test]
        public async Task Login_SinReturnUrl_VaALaPortada()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await EntrarAsync(navegador, CorreoAdmin);

            // Assert
            respuesta.Headers.Location!.OriginalString.Should().Be("/");
        }

        [Test]
        public async Task AccessDenied_SeVeAunqueNoHayaSesion()
        {
            // Arrange

            // Act
            var respuesta = await Cliente.GetAsync("/Account/AccessDenied");
            var html = await HtmlDeAsync(respuesta);

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
            html.Should().Contain("No tienes permiso");
        }
    }

    [TestFixture]
    public class CasosNegativos : IntegracionBase
    {
        [OneTimeSetUp]
        public async Task CrearLasCuentas()
        {
            await CrearUsuarioAsync(CorreoUsuario, "User");
        }

        [TestCase("/Crear")]
        [TestCase("/Editar/1")]
        [TestCase("/Eliminar/1")]
        public async Task SinIdentificar_PideUnaPaginaDeGestion_VaAlLoginConReturnUrl(string url)
        {
            // Arrange

            // Act
            var respuesta = await Cliente.GetAsync(url);

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.AbsolutePath.Should().Be("/Account/Login");
            respuesta.Headers.Location.Query.Should().Contain("ReturnUrl=");
        }

        [TestCase("/Crear")]
        [TestCase("/Editar/1")]
        [TestCase("/Eliminar/1")]
        public async Task UsuarioNormal_PideUnaPaginaDeGestion_VaAAccessDenied(string url)
        {
            // Arrange
            var usuario = NuevoCliente();
            await EntrarAsync(usuario, CorreoUsuario);

            // Act
            var respuesta = await usuario.GetAsync(url);

            // Assert
            respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
            respuesta.Headers.Location!.AbsolutePath.Should().Be("/Account/AccessDenied");
        }

        [Test]
        public async Task UsuarioNormal_MandaElFormularioDeCrearAMano_NoCreaNada()
        {
            // Arrange: un token válido sacado de la portada, para que el rechazo sea por rol y no por token.
            var usuario = NuevoCliente();
            await EntrarAsync(usuario, CorreoUsuario);
            var token = await TokenDeAsync(usuario, "/");
            var campos = Campos("Funko colado por un usuario");
            campos["__RequestVerificationToken"] = token;

            // Act
            var respuesta = await usuario.PostAsync("/Crear", new FormUrlEncodedContent(campos));

            // Assert
            respuesta.Headers.Location!.AbsolutePath.Should().Be("/Account/AccessDenied");
            Consultar(c => c.Funkos.Any(f => f.Nombre == "Funko colado por un usuario")).Should().BeFalse();
        }

        [Test]
        public async Task UsuarioNormal_EnLaPortada_NoVeElBotonNuevoFunko()
        {
            // Arrange
            var usuario = NuevoCliente();
            await EntrarAsync(usuario, CorreoUsuario);

            // Act
            var html = await HtmlDeAsync(await usuario.GetAsync("/"));

            // Assert
            html.Should().NotContain("Nuevo Funko");
        }

        [Test]
        public async Task Login_ConReturnUrlExterno_NoSaleDeLaWeb()
        {
            // Arrange
            var navegador = NuevoCliente();

            // Act
            var respuesta = await EntrarAsync(navegador, CorreoUsuario, returnUrl: "https://malo.example/robo");

            // Assert
            respuesta.Headers.Location!.OriginalString.Should().Be("/");
        }
    }
}
