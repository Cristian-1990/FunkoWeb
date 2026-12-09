using System.ComponentModel.DataAnnotations;

namespace FunkoApp.Pages.Shared.ViewModel;

public class LoginInput
{
    [Required(ErrorMessage = "El correo es obrigatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene formato obligatorio")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obrigatoria")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Recordarme")] public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}