// Models/Cliente.cs
using System.ComponentModel.DataAnnotations;

namespace UniformesEscolares.Models
{
    public class Cliente
    {
        [Key]
        public int Id_Clte { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "El formato del celular no es válido")]
        public string Celular { get; set; }
    }
}