using System.ComponentModel.DataAnnotations;

namespace Mangako.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string? AvatarUrl { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool EsActivo { get; set; } = true;

        // Para autenticación futura
        public string? PasswordHash { get; set; }
    }
}