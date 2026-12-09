using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Models.Cart;
using Microsoft.AspNetCore.Http;

namespace FunkoApp.Shared.Services.Cart;

public class CartService(IHttpContextAccessor accessor) : ICartService
{
    private const string CartKey = "Carrito";

    private ISession Session =>
        accessor.HttpContext?.Session
        ?? throw new InvalidOperationException(
            "No hay una sesión disponible para el carrito.");

    public IReadOnlyList<CartLine> GetLines()
    {
        return Session.GetJson<List<CartLine>>(CartKey) ?? [];
    }

    public CartLine Add(FunkoDto funko)
    {
        var lineas = GetLines().ToList();
        var existente = lineas.FirstOrDefault(linea => linea.FunkoId == funko.Id);

        CartLine lineaActualizada;

        if (existente is null)
        {
            lineaActualizada = new CartLine(
                funko.Id,
                funko.Nombre,
                funko.PrecioReferencia,
                1);

            lineas.Add(lineaActualizada);
        }
        else
        {
            lineaActualizada = existente with
            {
                Cantidad = existente.Cantidad + 1
            };

            lineas[lineas.IndexOf(existente)] = lineaActualizada;
        }

        Session.SetJson(CartKey, lineas);

        return lineaActualizada;
    }

    public bool Remove(long funkoId)
    {
        var lineas = GetLines().ToList();
        var quitado = lineas.RemoveAll(linea => linea.FunkoId == funkoId) > 0;

        if (quitado)
        {
            Session.SetJson(CartKey, lineas);
        }

        return quitado;
    }

    public void Clear()
    {
        Session.Remove(CartKey);
    }

    public int TotalUnits => GetLines().Sum(linea => linea.Cantidad);
}