using Microsoft.AspNetCore.Identity;

namespace FunkoApp.Data;

public class UsuarioAplicacion: IdentityUser
{
    public string? Nombre {get; set;}
    public DateTime AltaEn { get; set; } = DateTime.UtcNow;
}