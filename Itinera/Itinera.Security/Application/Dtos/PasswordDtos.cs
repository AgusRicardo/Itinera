using System.ComponentModel.DataAnnotations;

namespace Itinera.Security.Application.Dtos;

public sealed class CambiarPasswordRequest
{
    [Required]
    public string PasswordActual { get; set; } = string.Empty;

    [Required]
    [MinLength(RestablecerPasswordRequest.LargoMinimo, ErrorMessage = RestablecerPasswordRequest.MensajeLargo)]
    [MaxLength(100, ErrorMessage = "La contraseña admite hasta {1} caracteres.")]
    public string PasswordNueva { get; set; } = string.Empty;
}

public sealed class RestablecerPasswordRequest
{
    public const int LargoMinimo = 8;
    public const string MensajeLargo = "La contraseña debe tener al menos 8 caracteres.";

    [Required]
    [MinLength(LargoMinimo, ErrorMessage = MensajeLargo)]
    [MaxLength(100, ErrorMessage = "La contraseña admite hasta {1} caracteres.")]
    public string PasswordNueva { get; set; } = string.Empty;
}
