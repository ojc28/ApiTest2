using System.ComponentModel.DataAnnotations;

namespace ApiTest2.Models;

public class CrearEmpleadoRequest
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; }=string.Empty;
    
    [Required, MaxLength(100)]
    public string Usuario { get; set; }=string.Empty;
    [Required, MinLength(8),MaxLength(200)]
    public string Password { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(254)]
    public string Correo { get; set; } = string.Empty;
}
