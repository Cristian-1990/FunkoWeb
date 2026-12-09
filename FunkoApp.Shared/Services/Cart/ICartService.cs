using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models.Cart;

namespace FunkoApp.Shared.Services.Cart;

public interface ICartService
{
    IReadOnlyList<CartLine> GetLines();

    CartLine Add(FunkoDto funko);

    bool Remove(long funkoId);

    void Clear();

    int TotalUnits { get; }
}