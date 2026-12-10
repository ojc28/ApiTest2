using System.ComponentModel.DataAnnotations;

namespace ApiTest2.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; }

        [Required,MaxLength(100)]
        public string Usuario { get; set; }

        [Required, MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, EmailAddress,MaxLength(254)]
        public string Correo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
