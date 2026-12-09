namespace FunkoApp.Shared.Models.Cart;

public record CartLine(long FunkoId, string Nombre, decimal Precio, int Cantidad)
{
    public decimal Subtotal => Precio * Cantidad;
}