using System.ComponentModel.DataAnnotations;

namespace CafeteriaQr.Api.DTOs;

public class CrearClienteDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Correo { get; set; } = string.Empty;

    [StringLength(15)]
    public string? Telefono { get; set; }

    [Required, MinLength(8), StringLength(100)]
    public string Contrasena { get; set; } = string.Empty;
}

public record ClienteDto(int Id, string Nombre, string Correo, string? Telefono);

public class IniciarSesionDto
{
    [Required, EmailAddress, StringLength(100)]
    public string Correo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Contrasena { get; set; } = string.Empty;
}
