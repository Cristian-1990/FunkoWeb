using System.ComponentModel.DataAnnotations;

namespace FunkoApp.Shared.ViewModels;

public class RegistroInput
{
    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene formato valido")]
    public string Email {get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "La clave debe tener al menos 4 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Repite clave")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "La password no coinciden")]
    public string ConfirmPassword {get; set; } = string.Empty;
}