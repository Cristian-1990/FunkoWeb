using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace FunkoApp.Test.E2E;

/// <summary>
/// Base de las pruebas de navegador. Chromium se abre en inglés por defecto y la web traduce los textos
/// según el idioma del navegador (<c>Accept-Language</c>), así que sin esto los botones saldrían como
/// «Add to cart» y las pruebas, que buscan «Añadir al carrito», no los encontrarían.
/// Fijar el idioma a <c>es-ES</c> hace que el navegador de las pruebas se comporte como el de un usuario español.
/// </summary>
public abstract class PruebaEnEspanol : PageTest
{
    /// <summary>Opciones del contexto de navegador de cada prueba: solo cambia el idioma.</summary>
    public override BrowserNewContextOptions ContextOptions() => new() { Locale = "es-ES" };
}
